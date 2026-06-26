using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FoodConditionSystem : MonoBehaviour
{
    public static FoodConditionSystem Instance;

    [Header("Food Condition Settings")]
    public float maxCondition = 100f;
    public float currentCondition = 100f;

    [Header("Collision Settings")]
    public float minImpactSpeed = 2f;
    public float damageMultiplier = 5f;

    [Header("UI")]
    public Image conditionBarFill;
    public TextMeshProUGUI conditionText;
    public TextMeshProUGUI damageText;     // teks denda akumulasi
    public GameObject conditionPanel;

    [Header("Colors")]
    public Color goodColor   = new Color(0f,   0.8f, 0.27f);
    public Color mediumColor = new Color(1f,   0.7f, 0f);
    public Color badColor    = new Color(0.9f, 0.1f, 0.1f);

    // Akumulasi denda — belum dipotong dari uang
    private float accumulatedPenalty = 0f;
    public float AccumulatedPenalty => accumulatedPenalty;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        conditionPanel.SetActive(false);
    }

    public void StartTracking()
    {
        currentCondition = maxCondition;
        accumulatedPenalty = 0f;
        conditionPanel.SetActive(true);
        UpdateUI();
    }

    public void StopTracking()
    {
        conditionPanel.SetActive(false);
        
        // TAMBAHKAN INI: Bersihkan teks denda saat delivery selesai
        if (damageText != null)
        {
            damageText.text = "";
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!GameManager.Instance.hasFood) return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return;

        float damage = Mathf.Clamp(impactSpeed * damageMultiplier, 0f, maxCondition);
        ApplyDamage(damage, impactSpeed);
    }

    private void ApplyDamage(float damage, float impactSpeed)
    {
        float previous = currentCondition;
        currentCondition = Mathf.Clamp(currentCondition - damage, 0f, maxCondition);
        float actualDamage = previous - currentCondition;

        // Akumulasi denda, BELUM dipotong dari uang
        float penalty = CalculatePenalty(actualDamage, impactSpeed);
        accumulatedPenalty += penalty;

        Debug.Log($"Tabrakan! Speed: {impactSpeed:F1}, " +
                  $"Damage: {actualDamage:F1}, " +
                  $"Denda ditambah: Rp {penalty:N0}, " +
                  $"Total denda: Rp {accumulatedPenalty:N0}");

        UpdateUI();
    }

    private float CalculatePenalty(float damage, float impactSpeed)
    {
        float damageRatio = damage / maxCondition;
        float penalty = GameManager.Instance.deliveryReward * damageRatio;

        if (impactSpeed > 15f)
            penalty *= 1.5f;

        return Mathf.Round(penalty);
    }

    public float GetConditionRatio() => currentCondition / maxCondition;

    private void UpdateUI()
    {
        float ratio = GetConditionRatio();
        conditionBarFill.fillAmount = ratio;

        if (ratio > 0.6f)
            conditionBarFill.color = goodColor;
        else if (ratio > 0.3f)
            conditionBarFill.color = mediumColor;
        else
            conditionBarFill.color = badColor;

        conditionText.text = Mathf.RoundToInt(currentCondition) + "%";

        // Update teks denda — hanya tampil kalau ada denda
        if (damageText != null)
        {
            if (accumulatedPenalty > 0)
            {
                damageText.text = $"Denda: -Rp {accumulatedPenalty:N0}";
                damageText.color = Color.red;
            }
            else
            {
                damageText.text = "";
            }
        }
    }
}