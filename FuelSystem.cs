using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FuelSystem : MonoBehaviour
{
    public static FuelSystem Instance;

    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float currentFuel = 100f;
    public float fuelConsumptionRate = 2f;  // per detik saat jalan
    public float lowFuelThreshold = 20f;    // warning saat di bawah ini

    [Header("UI")]
    public GameObject fuelPanel;
    public Image fuelBarFill;
    public TextMeshProUGUI fuelText;
    public GameObject lowFuelWarning;       // optional warning UI

    [Header("References")]
    public CarController carController;

    private bool isRefueling = false;
    private bool isDriving = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        if (isDriving && !isRefueling)
            ConsumeFuel();

        UpdateUI();
    }

    public void SetDriving(bool driving)
    {
        isDriving = driving;
    }

    private void ConsumeFuel()
    {
        if (currentFuel <= 0)
        {
            currentFuel = 0;
            // Matikan mobil saat bensin habis
            carController.SetDrivable(false);
            return;
        }

        currentFuel -= fuelConsumptionRate * Time.deltaTime;
        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);
    }

    public void StartRefuel(float amount, float duration)
    {
        if (isRefueling) return;
        StartCoroutine(RefuelCoroutine(amount, duration));
    }

    private System.Collections.IEnumerator RefuelCoroutine(
        float amount, float duration)
    {
        isRefueling = true;
        float startFuel = currentFuel;
        float targetFuel = Mathf.Clamp(currentFuel + amount, 0f, maxFuel);
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            currentFuel = Mathf.Lerp(startFuel, targetFuel, timer / duration);
            yield return null;
        }

        currentFuel = targetFuel;
        isRefueling = false;

        // Aktifkan kembali mobil setelah isi bensin
        if (currentFuel > 0)
            carController.SetDrivable(true);
    }

    private void UpdateUI()
    {
        float ratio = currentFuel / maxFuel;

        // Update fill bar
        fuelBarFill.fillAmount = ratio;

        // Warna berubah saat hampir habis
        fuelBarFill.color = currentFuel <= lowFuelThreshold
            ? Color.red
            : new Color(0f, 0.8f, 0.27f);

        // Update text
        fuelText.text = Mathf.RoundToInt(currentFuel) + "%";

        // Low fuel warning
        if (lowFuelWarning != null)
            lowFuelWarning.SetActive(currentFuel <= lowFuelThreshold);
    }
}