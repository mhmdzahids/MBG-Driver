using UnityEngine;
using UnityEngine.AI;
using Cinemachine;
using System.Collections;

public class EnterCarSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CarController carController;
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private Transform doorPosition;    // Posisi player berdiri saat buka pintu
    [SerializeField] private Transform sitPosition;     // Posisi tempat duduk player di dalam mobil
    [SerializeField] private Transform exitPosition;    // Posisi player saat keluar

    [Header("Camera")]
    [SerializeField] private CinemachineFreeLook playerVCam;
    [SerializeField] private CinemachineFreeLook carVCam;

    [Header("Settings")]
    [SerializeField] private float enterDistance = 5f;      
    [SerializeField] private float doorOpenWaitTime = 0.8f; 
    [SerializeField] private float enteringAnimationDuration = 1.8f; // Durasi animasi masuk Mixamo
    [SerializeField] private float exitingAnimationDuration = 1.2f;  // Durasi animasi keluar Mixamo

    [Header("UI")]
    [SerializeField] private GameObject enterPromptUI;
    [SerializeField] private GameObject exitPromptUI;

    private Transform playerTransform;
    private PlayerMovement playerMovement;
    private NavMeshAgent navAgent;
    private Rigidbody carRB;
    private Animator playerAnimator;
    private CharacterController playerCharacterController;

    private bool isInsideCar = false;
    private bool isEntering = false;
    private bool playerInRange = false;
    private bool canCancelEntry = false; // <-- FIX: Boolean untuk mengunci kapan WASD bisa membatalkan jalan otomatis

    private Coroutine enterCarCoroutine; 

    private void Start()
    {
        carRB = GetComponent<Rigidbody>();

        GameObject player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;
        playerMovement = player.GetComponent<PlayerMovement>();
        navAgent = player.GetComponent<NavMeshAgent>();
        playerAnimator = player.GetComponent<Animator>();
        playerCharacterController = player.GetComponent<CharacterController>();
    }

    private void Update()
    {
        CheckPlayerDistance();

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isInsideCar && playerInRange && !isEntering)
            {
                enterCarCoroutine = StartCoroutine(EnterCarSequence());
            }
            else if (isInsideCar && IsCarStopped())
            {
                ExitCar();
            }
        }

        // FIX: Hanya batalkan jika 'canCancelEntry' bernilai true (saat fase jalan kaki otomatis)
        if (isEntering && canCancelEntry && HasMovementInput())
        {
            CancelEnteringCar();
        }

        if (isInsideCar)
            exitPromptUI.SetActive(IsCarStopped());
    }

    private void CheckPlayerDistance()
    {
        if (isInsideCar || isEntering) return;

        float dist = Vector3.Distance(playerTransform.position, doorPosition.position);
        playerInRange = dist <= enterDistance;
        enterPromptUI.SetActive(playerInRange);
    }

    public bool IsInsideCar()
    {
        return isInsideCar;
    }

    private bool IsCarStopped()
    {
        return carRB.velocity.magnitude < 0.1f;
    }

    private bool HasMovementInput()
    {
        return Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
    }

    private void CancelEnteringCar()
    {
        if (enterCarCoroutine != null)
        {
            StopCoroutine(enterCarCoroutine);
        }

        isEntering = false;
        canCancelEntry = false; // Reset status pembatalan
        
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsMoving", false);
            playerAnimator.SetFloat("Input Magnitude", 0f);
            playerAnimator.SetBool("IsDriving", false);
        }

        if (navAgent != null) 
        {
            navAgent.updateRotation = true; 
            navAgent.enabled = false;
        }
        if (playerMovement != null) playerMovement.enabled = true;
        if (playerCharacterController != null) playerCharacterController.enabled = true;

        Debug.Log("Masuk mobil dibatalkan oleh pergerakan player");
    }

    private IEnumerator EnterCarSequence()
    {
        isEntering = true;
        canCancelEntry = true; // Nyalakan akses pembatalan (fase jalan otomatis menuju mobil dimulai)
        enterPromptUI.SetActive(false);

        // Matikan kontrol manual dan CharacterController agar tidak mengunci koordinat
        playerMovement.enabled = false;
        playerCharacterController.enabled = false;

        // Hidupkan NavMeshAgent untuk berjalan otomatis ke arah luar pintu mobil
        navAgent.enabled = true;
        navAgent.updateRotation = false; 
        navAgent.SetDestination(doorPosition.position);

        playerAnimator.SetBool("IsMoving", true);

        // Jalankan pergerakan otomatis ke arah pintu
        while (navAgent.pathPending || navAgent.remainingDistance > navAgent.stoppingDistance + 0.1f)
        {
            float speedFactor = navAgent.velocity.magnitude / navAgent.speed;
            if (navAgent.velocity.magnitude > 0.1f && speedFactor < 0.5f) speedFactor = 0.5f; 

            playerAnimator.SetFloat("Input Magnitude", speedFactor, 0.05f, Time.deltaTime);
            playerAnimator.SetBool("IsMoving", navAgent.velocity.magnitude > 0.1f);

            if (navAgent.desiredVelocity != Vector3.zero)
            {
                Vector3 lookDirection = new Vector3(navAgent.desiredVelocity.x, 0f, navAgent.desiredVelocity.z);
                if (lookDirection != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                    playerTransform.rotation = Quaternion.RotateTowards(playerTransform.rotation, targetRotation, 400f * Time.deltaTime);
                }
            }
            yield return null;
        }

        // --- KUNCI ANIMASI ---
        // Player sudah sampai di depan pintu mobil! Matikan akses pembatalan agar WASD tidak merusak animasi memanjat
        canCancelEntry = false; 

        // Matikan navAgent
        playerAnimator.SetBool("IsMoving", false);
        playerAnimator.SetFloat("Input Magnitude", 0f);
        navAgent.updateRotation = true;
        navAgent.enabled = false;

        // Sinkronisasi posisi awal agar pas dengan titik mulai klip masuk
        playerTransform.position = doorPosition.position;
        playerTransform.rotation = doorPosition.rotation;

        // Picu animasi memanjat masuk dan buka pintu mobil luar secara visual
        playerAnimator.SetTrigger("IsEnteringCar");
        doorAnimator.SetBool("isOpen", true);
        playerAnimator.SetBool("IsDriving", true);

        // Proses penerapan deltaPosition root motion secara manual per frame saat memanjat masuk
        float timer = 0f;
        while (timer < enteringAnimationDuration)
        {
            Vector3 animationDelta = playerAnimator.deltaPosition;
            Quaternion animationRotation = playerAnimator.deltaRotation;

            playerTransform.position += animationDelta;
            playerTransform.rotation *= animationRotation;

            timer += Time.deltaTime;
            yield return null; 
        }

        // Tutup kembali pintu mobil secara visual karena proses masuk selesai
        doorAnimator.SetBool("isOpen", false);
        yield return new WaitForSeconds(0.1f);

        // Kunci posisi akhir objek ke kursi mobil dengan menjadikannya anak/child komponen mobil
        playerTransform.SetParent(sitPosition);
        playerTransform.localPosition = Vector3.zero;
        playerTransform.localRotation = Quaternion.identity;

        // Aktifkan sistem kendali mobil & ganti prioritas kamera virtual mengemudi
        carController.SetDrivable(true);
        FuelSystem.Instance?.SetDriving(false); // reset dulu
        playerVCam.Priority = 0;
        carVCam.Priority = 10;

        isInsideCar = true;
        isEntering = false;

        Debug.Log("Player masuk mobil selesai: Root motion diproses manual via script.");
    }

    private void ExitCar()
    {
        StartCoroutine(ExitCarSequence());
        FuelSystem.Instance?.SetDriving(false);
    }

    // FIX ANIMATION EVENT: Fungsi ini akan dipanggil otomatis dari timeline animasi player
    public void TriggerPintuMenutup()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("isOpen", false);
            Debug.Log("Pintu mobil ditutup otomatis via Animation Event dari player.");
        }
    }

    private IEnumerator ExitCarSequence()
    {
        carController.SetDrivable(false);

        // Step 1 — Buka pintu mobil untuk persiapan keluar
        doorAnimator.SetBool("isOpen", true);
        yield return new WaitForSeconds(doorOpenWaitTime);

        // Lepas hubungan parent dari mobil seketika
        playerTransform.SetParent(null);

        // Terapkan posisi awal di dalam mobil agar klip berputar pas di titik duduk
        playerTransform.position = exitPosition.position;
        playerTransform.rotation = exitPosition.rotation;
        
        // Pastikan komponen ini benar-benar mati total agar tidak mengunci koordinat transform
        playerCharacterController.enabled = false;
        playerMovement.enabled = false;

        playerTransform.gameObject.SetActive(true);

        // --- PEMICU ANIMASI KELUAR ---
        playerAnimator.SetBool("IsDriving", false);
        playerAnimator.SetTrigger("IsExitingCar");

        playerVCam.Priority = 10;
        carVCam.Priority = 0;
        
        exitPromptUI.SetActive(false);
        isInsideCar = false;

        // --- MANIPULASI ROOT MOTION PER FRAME ---
        float timer = 0f;
        while (timer < exitingAnimationDuration)
        {
            Vector3 animationDelta = playerAnimator.deltaPosition;
            Quaternion animationRotation = playerAnimator.deltaRotation;

            playerTransform.position += animationDelta;
            playerTransform.rotation *= animationRotation;

            timer += Time.deltaTime;
            yield return null; 
        }

        // Ambil titik koordinat visual mendarat terakhir setelah loop selesai
        Vector3 finalLandingPosition = playerTransform.position;
        Quaternion finalLandingRotation = playerTransform.rotation;

        // Jeda tipis untuk memastikan transisi akhir animasi mendarat dengan mulus
        yield return new WaitForSeconds(0.1f);

        // Kunci posisi akhir objek di atas tanah
        playerTransform.position = finalLandingPosition;
        playerTransform.rotation = finalLandingRotation;

        // Nyalakan kembali semua fungsionalitas kontrol pergerakan manual player secara aman
        playerCharacterController.enabled = true;
        playerMovement.enabled = true; 
        
        Debug.Log("Player keluar sukses: Root motion diproses manual via script.");
    }
}