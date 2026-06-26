using UnityEngine;
using TMPro;

public class GasStationTrigger : MonoBehaviour
{
    [Header("Refuel Settings")]
    public float fuelAmount = 80f;      // berapa banyak bensin yang diisi
    public float refuelDuration = 5f;   // berapa detik proses isi
    public float pricePerLiter = 500f;  // harga

    [Header("UI")]
    public GameObject refuelPanel;      // panel konfirmasi bayar
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI promptText;

    private bool playerInZone = false;
    private bool isProcessing = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Car")) return;

        // Hanya muncul kalau player di dalam mobil
        if (!IsPlayerDriving()) return;

        playerInZone = true;
        ShowRefuelPrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Car")) return;
        playerInZone = false;
        HideRefuelPanel();
    }

    private void Update()
    {
        if (!playerInZone || isProcessing) return;

        if (Input.GetKeyDown(KeyCode.G))
            TryRefuel();
    }

    private void ShowRefuelPrompt()
    {
        float totalPrice = fuelAmount * pricePerLiter;
        priceText.text = $"Isi bensin: Rp {totalPrice:N0}";
        promptText.text = "Tekan G untuk bayar & isi bensin";
        refuelPanel.SetActive(true);
    }

    private void HideRefuelPanel()
    {
        refuelPanel.SetActive(false);
        isProcessing = false;
    }

    private void TryRefuel()
    {
        float totalPrice = fuelAmount * pricePerLiter;

        // Cek uang cukup
        if (GameManager.Instance.playerMoney < totalPrice)
        {
            promptText.text = "Uang tidak cukup!";
            return;
        }

        // Kurangi uang dan isi bensin
        GameManager.Instance.playerMoney -= totalPrice;
        isProcessing = true;
        promptText.text = "Mengisi bensin...";

        FuelSystem.Instance.StartRefuel(fuelAmount, refuelDuration);

        // Tutup panel setelah selesai
        Invoke(nameof(HideRefuelPanel), refuelDuration);
    }

    private bool IsPlayerDriving()
    {
        // Cek apakah player sedang di dalam mobil
        EnterCarSystem enterCar = FindFirstObjectByType<EnterCarSystem>();
        return enterCar != null && enterCar.IsInsideCar();
    }
}