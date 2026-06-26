using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PhoneSystem : MonoBehaviour
{
    public static PhoneSystem Instance;

    [Header("Phone UI Panels")]
    public GameObject phoneCanvas;
    public GameObject incomingCallPanel;  // gambar handphone_dial
    public GameObject onCallPanel;        // gambar handphone_oncall

    [Header("Phone Animation")]
    public RectTransform phoneRect;
    public float slideDuration = 0.5f;

    private Vector2 hiddenPosition;
    private Vector2 shownPosition;

    [Header("Subtitle & Talking")]
    public TextMeshProUGUI subtitleText;
    public GameObject cartoonTalkingIndicator; // animasi ngomong (opsional)

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip ringtoneClip;
    public AudioClip callConnectedClip;

    [Header("Call Settings")]
    public float declineRedialDelay = 5f;  // detik sebelum telepon bunyi lagi

    private bool isIncomingCall = false;

    [Header("Test — Trigger dari Inspector")]
    public bool testIncomingCall = false;  // centang di Inspector untuk test

    // Subtitle conversation
    private string[] dialogueLines = {
        "Ujang, Stok bahan baku di dapur sudah menipis nih.",
        "Kamu pergi ke Toko langganan kita dan belikan beberapa bahan ya",
        "Uangnya sudah aku transfer kok, jadi kamu tinggal belanja aja.",
    };

    private bool isOnCall = false;
    private bool isDeclined = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Sembunyikan semua panel di awal
        phoneCanvas.SetActive(false);
        incomingCallPanel.SetActive(false);
        onCallPanel.SetActive(false);

        shownPosition = phoneRect.anchoredPosition;

        hiddenPosition = shownPosition + new Vector2(0, -800);
        phoneRect.anchoredPosition = hiddenPosition;
    }

    private void Update()
    {
        // Test from inspector
        if (testIncomingCall)
        {
            testIncomingCall = false;
            TriggerIncomingCall();
        }

        // Phone input
        if (isIncomingCall)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                OnAccept();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                OnDecline();
            }
        }
    }

    // ─── PUBLIC METHODS ───────────────────────────────────────────────────

    public void TriggerIncomingCall()
    {
        if (isOnCall) return;
        StartCoroutine(IncomingCallRoutine());
    }

    public void OnAccept()
    {
        if (!isDeclined)
        {
            isIncomingCall = false;
            StartCoroutine(AcceptCallRoutine());
        }
    }

    public void OnDecline()
    {
        if (isIncomingCall)
        {
            isIncomingCall = false;
            StartCoroutine(DeclineCallRoutine());
        }
    }

    // ─── COROUTINES ───────────────────────────────────────────────────────

    private IEnumerator IncomingCallRoutine()
    {
        isDeclined = false;
        isIncomingCall = true;

        phoneCanvas.SetActive(true);
        incomingCallPanel.SetActive(true);
        onCallPanel.SetActive(false);

        yield return StartCoroutine(
            SlidePhone(shownPosition)
        );

        if (audioSource != null && ringtoneClip != null)
        {
            audioSource.clip = ringtoneClip;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private IEnumerator SlidePhone(Vector2 targetPos)
    {
        Vector2 startPos = phoneRect.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / slideDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            phoneRect.anchoredPosition =
                Vector2.Lerp(startPos, targetPos, t);

            yield return null;
        }

        phoneRect.anchoredPosition = targetPos;
    }

    private IEnumerator AcceptCallRoutine()
    {
        isOnCall = true;

        // Stop ringtone
        if (audioSource != null) audioSource.Stop();

        // Ganti ke panel on-call
        incomingCallPanel.SetActive(false);
        onCallPanel.SetActive(true);

        // Play connected sound
        if (audioSource != null && callConnectedClip != null)
            audioSource.PlayOneShot(callConnectedClip);

        // Jalankan subtitle satu per satu
        yield return StartCoroutine(PlayDialogue());

        // Selesai — tutup UI
        yield return new WaitForSeconds(1f);
        EndCall();

        // Generate shopping list saat call diterima
        ShoppingListManager.Instance.GenerateShoppingList();

        // Kasih uang belanja ke player
        int budget = ShoppingListManager.Instance.GetEstimatedBudget();
        int budgetWithBuffer = Mathf.RoundToInt(budget * 1.2f);
        GameManager.Instance.playerMoney += budgetWithBuffer;
        GameManager.Instance.UpdateMoneyUI();

        Debug.Log($"Budget belanja diterima: Rp {budgetWithBuffer:N0}");

        yield return StartCoroutine(PlayDialogue());
        // ...
    }

    private IEnumerator DeclineCallRoutine()
    {
        isDeclined = true;

        if (audioSource != null)
            audioSource.Stop();

        yield return StartCoroutine(
            SlidePhone(hiddenPosition)
        );

        phoneCanvas.SetActive(false);
        incomingCallPanel.SetActive(false);

        yield return new WaitForSeconds(declineRedialDelay);

        TriggerIncomingCall();
    }

    private IEnumerator PlayDialogue()
    {
        if (subtitleText == null) yield break;

        foreach (string line in dialogueLines)
        {
            subtitleText.text = line;

            // Nyalakan indikator ngomong
            if (cartoonTalkingIndicator != null)
                cartoonTalkingIndicator.SetActive(true);

            // Tampilkan tiap kalimat selama ~3 detik
            yield return new WaitForSeconds(3f);
        }

        // Matikan indikator ngomong
        if (cartoonTalkingIndicator != null)
            cartoonTalkingIndicator.SetActive(false);

        subtitleText.text = "";
    }

    private void EndCall()
    {
        StartCoroutine(EndCallRoutine());
    }

    private IEnumerator EndCallRoutine()
    {
        isOnCall = false;

        yield return StartCoroutine(
            SlidePhone(hiddenPosition)
        );

        phoneCanvas.SetActive(false);
        onCallPanel.SetActive(false);
    }
}