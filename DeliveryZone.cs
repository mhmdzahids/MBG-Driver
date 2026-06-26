using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [Header("UI Prompt")]
    public GameObject deliveryPrompt;

    private bool playerInZone = false;

    void Update()
    {
        if (playerInZone && GameManager.Instance.hasFood)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                DeliverFood();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            playerInZone = true;
            if (GameManager.Instance.hasFood)
                deliveryPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            playerInZone = false;
            deliveryPrompt.SetActive(false);
        }
    }

    private void DeliverFood()
    {
        deliveryPrompt.SetActive(false);

        // Cek apakah terlambat
        bool isLate = !GameManager.Instance.TimerRunning 
              || GameManager.Instance.CurrentTimer <= 0;

        GameManager.Instance.CompleteDelivery(isLate);
    }
}