using UnityEngine;
using TMPro;

public class PickupZone : MonoBehaviour
{
    [Header("UI Prompt")]
    public GameObject pickupPrompt; // "Tekan E untuk ambil makanan"
    public TextMeshProUGUI promptText;

    private bool playerInZone = false;

    void Update()
    {
        if (playerInZone && !GameManager.Instance.hasFood)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                PickupFood();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            playerInZone = true;
            if (!GameManager.Instance.hasFood)
                pickupPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            playerInZone = false;
            pickupPrompt.SetActive(false);
        }
    }

    private void PickupFood()
    {
        pickupPrompt.SetActive(false);
        GameManager.Instance.StartDelivery();
        Debug.Log("Makanan diambil! Timer mulai.");
    }
}