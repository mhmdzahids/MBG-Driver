using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody carRB;
    [SerializeField] private Transform[] rayPoints;
    [SerializeField] private LayerMask drivable;
    [SerializeField] private Transform accelerationPoint;
    [SerializeField] private GameObject[] tires = new GameObject[4];
    [SerializeField] private GameObject[] frontTireParents = new GameObject[2];

    [Header("Suspension Settings")]
    [SerializeField] private float springStiffness = 30000f;
    [SerializeField] private float damperStiffness = 4000f;
    [SerializeField] private float restLength = 0.3f;
    [SerializeField] private float springTravel = 0.2f;
    [SerializeField] private float wheelRadius = 0.3f;

    private int[] wheelIsGrounded = new int[4];
    private bool isGrounded = false;

    private bool canDrive = false;
    public void SetDrivable(bool value) { canDrive = value; }

    [Header("Input")]
    private float moveInput = 0;
    private float steerInput = 0;
    private bool isBraking = false;

    [Header("Car Settings")]
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float maxSpeed = 30f;
    [SerializeField] private float brakeForce = 25f;
    [SerializeField] private float rollingResistance = 5f;
    [SerializeField] private float steerStrength = 20f;
    [SerializeField] private AnimationCurve turningCurve;
    [SerializeField] private float dragCoefficient = 15f;

    [Header("Speedometer")]
    [SerializeField] private float currentSpeedKMH = 0f;

    private Vector3 currentCarLocalVelocity = Vector3.zero;
    private float carVelocityRatio = 0;

    [Header("Visuals")]
    [SerializeField] private float maxSteeringAngle = 30f;

    private void Start()
    {
        carRB = GetComponent<Rigidbody>();
        carRB.centerOfMass = new Vector3(0, -0.2f, 0.1f);
        StartCoroutine(InitSettle());
    }

    private IEnumerator InitSettle()
    {
        carRB.isKinematic = true;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        carRB.isKinematic = false;
    }

    private void FixedUpdate()
    {
        Suspension();
        GroundCheck();
        CalculateCarVelocity();
        Movement();
        Visuals();
    }

    private void Update()
    {
        GetPlayerInput();
    }

    #region Input

    private void GetPlayerInput()
    {
        if (!canDrive)
        {
            moveInput = 0;
            steerInput = 0;
            isBraking = false;
            return;
        }

        if (FuelSystem.Instance != null && FuelSystem.Instance.currentFuel <= 0)
        {
            moveInput = 0;
            steerInput = 0;
            isBraking = true;  // pakai rem untuk berhenti saat bensin habis
            return;
        }

        moveInput  = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
        isBraking  = Input.GetKey(KeyCode.Space);

        if (FuelSystem.Instance != null)
            FuelSystem.Instance.SetDriving(Mathf.Abs(moveInput) > 0.1f);
    }

    #endregion

    #region Movement

    private void Movement()
    {
        if (isGrounded)
        {
            Acceleration();
            Braking();
            Turn();
            SidewaysDrag();
            ClampSpeed();
        }
    }

    private void Acceleration()
    {
        if (isBraking || moveInput == 0) return;

        // Kurangi acceleration saat mendekati maxSpeed
        float speedFactor = Mathf.Clamp01(1f - 
            Mathf.Abs(currentCarLocalVelocity.z) / maxSpeed);

        // AddForce di worldCenterOfMass — tidak ada torque pitch
        carRB.AddForceAtPosition(
            acceleration * moveInput * speedFactor * transform.forward,
            carRB.worldCenterOfMass,  // ← kunci: pakai CoM bukan accelerationPoint
            ForceMode.Acceleration);
    }

    private void Braking()
    {
        float resistance = isBraking ? brakeForce : 
                          (moveInput == 0 ? rollingResistance : 0f);

        if (resistance == 0f) return;

        carRB.AddForceAtPosition(
            resistance * -currentCarLocalVelocity.z * transform.forward,
            carRB.worldCenterOfMass,  // ← kunci: pakai CoM
            ForceMode.Acceleration);

        // Stop micro-sliding saat hampir diam
        if (Mathf.Abs(currentCarLocalVelocity.z) < 0.15f && !isBraking)
            carRB.velocity = Vector3.Lerp(carRB.velocity, Vector3.zero, 0.2f);
    }

    private void ClampSpeed()
    {
        if (Mathf.Abs(currentCarLocalVelocity.z) > maxSpeed)
        {
            carRB.velocity = Vector3.ClampMagnitude(carRB.velocity, maxSpeed);
        }
    }

    private void Turn()
    {
        float steerDir = carVelocityRatio >= 0 ? steerInput : -steerInput;
        carRB.AddTorque(
            steerStrength * steerDir
            * turningCurve.Evaluate(Mathf.Abs(carVelocityRatio))
            * transform.up,
            ForceMode.Acceleration);
    }

    private void SidewaysDrag()
    {
        carRB.AddForceAtPosition(
            transform.right * -currentCarLocalVelocity.x * dragCoefficient,
            carRB.worldCenterOfMass,
            ForceMode.Acceleration);
    }

    #endregion

    #region Status

    private void GroundCheck()
    {
        int grounded = 0;
        foreach (int w in wheelIsGrounded) grounded += w;
        isGrounded = grounded > 1;
    }

    private void CalculateCarVelocity()
    {
        currentCarLocalVelocity = transform.InverseTransformDirection(carRB.velocity);
        carVelocityRatio  = currentCarLocalVelocity.z / maxSpeed;
        currentSpeedKMH   = currentCarLocalVelocity.z * 3.6f;
    }

    #endregion

    #region Visuals

    private void Visuals()
    {
        float wheelCircumference = 2f * Mathf.PI * wheelRadius;
        float rotAmount = (currentCarLocalVelocity.z / wheelCircumference)
                        * 360f * Time.deltaTime;

        for (int i = 0; i < tires.Length; i++)
            tires[i].transform.Rotate(Vector3.forward, rotAmount, Space.Self);

        float steeringAngle = maxSteeringAngle * steerInput;
        for (int i = 0; i < frontTireParents.Length; i++)
            frontTireParents[i].transform.localEulerAngles =
                new Vector3(0, steeringAngle, 0);
    }

    private void SetTirePosition(GameObject tire, Vector3 pos)
    {
        tire.transform.position = pos;
    }

    #endregion

    #region Suspension

    private void Suspension()
    {
        for (int i = 0; i < rayPoints.Length; i++)
        {
            RaycastHit hit;
            float maxLength = restLength + springTravel;

            if (Physics.Raycast(rayPoints[i].position, -rayPoints[i].up,
                out hit, maxLength + wheelRadius, drivable))
            {
                wheelIsGrounded[i] = 1;

                float currentSpringLength = hit.distance - wheelRadius;
                float springCompression =
                    Mathf.Clamp((restLength - currentSpringLength) / springTravel,
                    -1f, 1f);  // clamp compression

                float springVelocity = Vector3.Dot(
                    carRB.GetPointVelocity(rayPoints[i].position), rayPoints[i].up);

                float netForce = (springStiffness * springCompression)
                               - (damperStiffness * springVelocity);

                // Clamp max force
                netForce = Mathf.Clamp(netForce, -40000f, 40000f);

                carRB.AddForceAtPosition(
                    netForce * rayPoints[i].up, rayPoints[i].position);

                SetTirePosition(tires[i],
                    hit.point + rayPoints[i].up * wheelRadius);

                Debug.DrawLine(rayPoints[i].position, hit.point, Color.red);
            }
            else
            {
                wheelIsGrounded[i] = 0;
                SetTirePosition(tires[i],
                    rayPoints[i].position - rayPoints[i].up * maxLength);
                Debug.DrawLine(rayPoints[i].position,
                    rayPoints[i].position +
                    (wheelRadius + maxLength) * -rayPoints[i].up, Color.green);
            }
        }
    }

    #endregion
}