using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Money")]
    private float _playerMoney = 100000f;
    public float playerMoney
    {
        get => _playerMoney;
        set
        {
            _playerMoney = value;
            UpdateMoneyUI();
        }
    }
    public float deliveryReward = 100f;
    public float latePenalty = 50f;

    [Header("Timer")]
    public float deliveryTimeLimit = 60f;
    private float currentTimer = 0f;
    private bool timerRunning = false;

    // Tambahkan ini
    public float CurrentTimer => currentTimer;
    public bool TimerRunning => timerRunning;

    [Header("State")]
    public bool hasFood = false;
    public bool isDelivering = false;

    [Header("UI")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI timerText;
    public GameObject timerPanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (timerRunning)
        {
            currentTimer -= Time.deltaTime;

            // Tambahkan ini — stop di 0
            currentTimer = Mathf.Max(currentTimer, 0f);
            
            UpdateTimerUI();

            if (currentTimer <= 0)
            {
                TimerExpired();
            }
        }
    }

    public void StartDelivery()
    {
        currentTimer = deliveryTimeLimit;
        timerRunning = true;
        isDelivering = true;
        hasFood = true;
        timerPanel.SetActive(true);
        UpdateMoneyUI();

        FoodConditionSystem.Instance?.StartTracking();
    }

    public void CompleteDelivery(bool isLate)
    {
        timerRunning = false;
        isDelivering = false;
        hasFood = false;
        timerPanel.SetActive(false);

        float damagePenalty = FoodConditionSystem.Instance != null
            ? FoodConditionSystem.Instance.AccumulatedPenalty
            : 0f;

        if (isLate)
        {
            // Denda terlambat + denda kerusakan
            playerMoney -= latePenalty;
            playerMoney -= damagePenalty;

            Debug.Log($"Terlambat! Denda keterlambatan: Rp {latePenalty:N0}, " +
                    $"Denda kerusakan: Rp {damagePenalty:N0}");
        }
        else
        {
            // Reward penuh dikurangi denda kerusakan
            playerMoney += deliveryReward;
            playerMoney -= damagePenalty;

            Debug.Log($"Berhasil! Reward: Rp {deliveryReward:N0}, " +
                    $"Denda kerusakan: Rp {damagePenalty:N0}, " +
                    $"Net: Rp {deliveryReward - damagePenalty:N0}");
        }

        // Stop tracking setelah denda dihitung
        FoodConditionSystem.Instance?.StopTracking();

        UpdateMoneyUI();
    }

    private void TimerExpired()
    {
        timerRunning = false; // ← pastikan ada ini
        currentTimer = 0f;
        // timer berhenti di 00:00 dan tunggu player deliver
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTimer / 60);
        int seconds = Mathf.FloorToInt(currentTimer % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Warning saat waktu hampir habis
        timerText.color = currentTimer <= 10f ? Color.red : Color.white;
    }

    public void UpdateMoneyUI()
    {
        Debug.Log("UpdateMoneyUI dipanggil, uang: " + playerMoney);
        moneyText.text = "Rp " + playerMoney.ToString("N0");
    }
}