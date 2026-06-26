using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCCarAI : MonoBehaviour
{
    [Header("Waypoints")]
    public WaypointNode startWaypoint;
    private WaypointNode currentWaypoint;
    private WaypointNode targetWaypoint;

    [Header("Movement")]
    public float maxSpeed = 8f;
    public float acceleration = 4f;
    public float brakeForce = 12f;
    public float steerSpeed = 4f;
    public float waypointReachDist = 1.2f;
    private float currentSpeed = 0f;

    [Header("Obstacle Detection")]
    public float detectionDistance = 6f;
    public LayerMask obstacleLayer;

    [Header("Wheel Visuals")]
    public Transform[] frontWheelMeshes; 
    public Transform[] rearWheelMeshes;  
    public float maxSteerAngle = 30f;    
    private float wheelRotSpeed = 150f;

    [Header("Hit Reaction Settings")]
    [SerializeField] private float hitRecoveryTime = 3f; // Seconds before returning to path
    [SerializeField] private float playerPushForceMultiplier = 1.5f; 
    private Rigidbody npcRB;
    private bool isHitState = false; // Is the car currently spinning out?

    private bool isBraking = false;
    private TrafficLight currentTrafficLight = null;

    private void Start()
    {
        npcRB = GetComponent<Rigidbody>();
        if (npcRB != null)
        {
            npcRB.isKinematic = true; // Ensure baseline starts kinematic
        }

        startWaypoint = FindNearestWaypoint();
        
        if (startWaypoint != null)
        {
            currentWaypoint = startWaypoint;
            SetNextWaypoint();
        }
        else
        {
            Debug.LogError("No WaypointNode found in scene!");
        }
    }

    private WaypointNode FindNearestWaypoint()
    {
        WaypointNode[] allWaypoints = FindObjectsOfType<WaypointNode>();
        if (allWaypoints.Length == 0) return null;

        WaypointNode nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var wp in allWaypoints)
        {
            float dist = Vector3.Distance(transform.position, wp.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = wp;
            }
        }
        return nearest;
    }

    private void Update()
    {
        // Skip AI actions entirely if the car has been smashed off course
        if (isHitState) return;

        if (targetWaypoint == null) return;

        DetectObstacles();
        Move();
        RotateWheels();
        CheckWaypointReached();
    }

    private void DetectObstacles()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        bool detected = false;
        float[] angles = { 0f, -15f, 15f };

        foreach (float angle in angles)
        {
            Vector3 dir = Quaternion.Euler(0, angle, 0) * transform.forward;
            if (Physics.Raycast(origin, dir, detectionDistance, obstacleLayer))
            {
                detected = true;
                break;
            }
        }
        isBraking = detected;
    }

    private void Move()
    {
        bool shouldStop = isBraking || (currentTrafficLight != null && currentTrafficLight.ShouldStop());
        float targetSpeed = shouldStop ? 0f : maxSpeed;

        if (currentSpeed < targetSpeed)
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        else
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, brakeForce * Time.deltaTime);

        Vector3 dir = targetWaypoint.transform.position - transform.position;
        dir.y = 0f;

        if (dir.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, steerSpeed * Time.deltaTime);
        }

        transform.position += transform.forward * currentSpeed * Time.deltaTime;
    }

    private void RotateWheels()
    {
        float wheelRadius = 0.35f;           
        float wheelCircumference = 2f * Mathf.PI * wheelRadius;
        float degreesPerSecond = (currentSpeed / wheelCircumference) * 360f;
        float rotAmount = degreesPerSecond * Time.deltaTime;

        foreach (var wheel in frontWheelMeshes)
            if (wheel != null) wheel.Rotate(Vector3.forward, rotAmount, Space.Self);

        foreach (var wheel in rearWheelMeshes)
            if (wheel != null) wheel.Rotate(Vector3.forward, rotAmount, Space.Self);

        if (targetWaypoint != null)
        {
            Vector3 localTarget = transform.InverseTransformPoint(targetWaypoint.transform.position);
            float targetAngle = Mathf.Atan2(localTarget.x, localTarget.z) * Mathf.Rad2Deg;
            float steerAngle = Mathf.Clamp(targetAngle, -maxSteerAngle, maxSteerAngle);

            foreach (var wheel in frontWheelMeshes)
            {
                if (wheel != null)
                {
                    Vector3 e = wheel.localEulerAngles;
                    wheel.localRotation = Quaternion.Euler(e.x, steerAngle, e.z);
                }
            }
        }
    }

    private void CheckWaypointReached()
    {
        Vector3 flatPos   = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 flatTarget = new Vector3(targetWaypoint.transform.position.x, 0, targetWaypoint.transform.position.z);

        if (Vector3.Distance(flatPos, flatTarget) <= waypointReachDist)
        {
            currentWaypoint = targetWaypoint;
            SetNextWaypoint();
        }
    }

    private void SetNextWaypoint()
    {
        if (currentWaypoint.nextWaypoints.Count == 0) return;
        int idx = Random.Range(0, currentWaypoint.nextWaypoints.Count);
        targetWaypoint = currentWaypoint.nextWaypoints[idx];
    }

    public void SetTrafficLight(TrafficLight light)
    {
        currentTrafficLight = light;
    }

    // --- NEW: COLLISION HANDLING FOR RAGDOLL PHYSICS ---
private void OnCollisionEnter(Collision collision)
    {
        // Pastikan yang menabrak adalah layer Car (Player) dan NPC tidak sedang dalam status berputar
        if (collision.gameObject.layer == LayerMask.NameToLayer("Car") && !isHitState)
        {
            Rigidbody playerRB = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRB != null)
            {
                float playerSpeed = playerRB.velocity.magnitude;

                // Batas minimal menyenggol (kalau terlalu pelan, abaikan)
                if (playerSpeed < 2f) return; 

                float clampedSpeed = Mathf.Clamp(playerSpeed, 0f, 25f);

                // HITUNG ARAH MANDARAT (Hanya di sumbu X dan Z, Y dikunci 0 agar tidak terbang)
                Vector3 pushDirection = (transform.position - collision.transform.position);
                pushDirection.y = 0f; // <-- KUNCI UTAMA: Paksa efek dorongan tetap di tanah (tidak ke atas)
                pushDirection = pushDirection.normalized;

                // Hitung total force horizontal
                Vector3 impactForce = pushDirection * clampedSpeed * playerPushForceMultiplier;
                
                StartCoroutine(HandleHitReaction(impactForce, collision.contacts[0].point));
            }
        }
    }

    private IEnumerator HandleHitReaction(Vector3 force, Vector3 hitPoint)
    {
        isHitState = true;
        currentSpeed = 0f; 

        if (npcRB != null)
        {
            npcRB.isKinematic = false; 
            
            // Berikan gaya dorong horizontal dan efek berputar di tempat (Spin Out)
            npcRB.AddForceAtPosition(force, hitPoint, ForceMode.Impulse);
            npcRB.AddTorque(Vector3.up * Random.Range(-300f, 300f), ForceMode.Impulse);
        }

        // TUNGGU BEBERAPA DETIK (Beri waktu mobil untuk terseret dan spin out secara alami)
        // Kamu bisa sesuaikan durasi waktu ini di Inspector 'hitRecoveryTime' (misal: 2 atau 3 detik)
        yield return new WaitForSeconds(hitRecoveryTime);

        // Setelah waktu habis, matikan paksa sisa gaya physics agar mobil langsung diam tegak
        if (npcRB != null)
        {
            npcRB.velocity = Vector3.zero;
            npcRB.angularVelocity = Vector3.zero;
            
            // Kunci kembali rotasi X dan Z agar mobil kembali berdiri tegak lurus di atas jalanan
            Vector3 currentEuler = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0f, currentEuler.y, 0f);

            npcRB.isKinematic = true; // Kembalikan ke mode script AI
            Debug.Log("[NPC] Efek tabrakan selesai, kembali ke mode AI.");
        }

        // Cari jalan terdekat dari lokasi berhentinya yang baru
        startWaypoint = FindNearestWaypoint();
        if (startWaypoint != null)
        {
            currentWaypoint = startWaypoint;
            SetNextWaypoint();
            Debug.Log($"[NPC] Menemukan jalan baru ke: {targetWaypoint.name}. Lanjut jalan!");
        }

        isHitState = false; 
    }
}