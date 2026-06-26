using UnityEngine;

public class TrafficLightTrigger : MonoBehaviour
{
    public TrafficLight trafficLight;

    private void OnTriggerEnter(Collider other)
    {
        
        // if (!other.CompareTag("NPC"))
        // {
        //     Debug.Log("Bukan NPC, diabaikan");
        //     return;
        // }

        NPCCarAI car = other.GetComponent<NPCCarAI>();
        if (car != null)
        {
            car.SetTrafficLight(trafficLight);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("NPC")) return;
        NPCCarAI car = other.GetComponent<NPCCarAI>();
        if (car != null) car.SetTrafficLight(null);
    }
}