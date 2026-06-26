using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    [Header("Traffic Lights")]
    public TrafficLight laneALight;
    public TrafficLight laneBLight;

    [Header("Timing")]
    public float greenDuration = 10f;
    public float yellowDuration = 2f;

    private float timer = 0f;

    public enum Phase { LaneAGreen, LaneAYellow, LaneBGreen, LaneBYellow }
    public Phase currentPhase = Phase.LaneAGreen;

    private void Start()
    {
        // LaneA mulai hijau, LaneB mulai merah
        SetPhase(Phase.LaneAGreen);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        switch (currentPhase)
        {
            case Phase.LaneAGreen:
                if (timer >= greenDuration)
                    SetPhase(Phase.LaneAYellow);
                break;

            case Phase.LaneAYellow:
                if (timer >= yellowDuration)
                    SetPhase(Phase.LaneBGreen);
                break;

            case Phase.LaneBGreen:
                if (timer >= greenDuration)
                    SetPhase(Phase.LaneBYellow);
                break;

            case Phase.LaneBYellow:
                if (timer >= yellowDuration)
                    SetPhase(Phase.LaneAGreen);
                break;
        }
    }

    private void SetPhase(Phase phase)
    {
        currentPhase = phase;
        timer = 0f;

        switch (phase)
        {
            case Phase.LaneAGreen:
                laneALight.SetState(TrafficLight.LightState.Green);
                laneBLight.SetState(TrafficLight.LightState.Red);
                break;

            case Phase.LaneAYellow:
                laneALight.SetState(TrafficLight.LightState.Yellow);
                laneBLight.SetState(TrafficLight.LightState.Red);
                break;

            case Phase.LaneBGreen:
                laneALight.SetState(TrafficLight.LightState.Red);
                laneBLight.SetState(TrafficLight.LightState.Green);
                break;

            case Phase.LaneBYellow:
                laneALight.SetState(TrafficLight.LightState.Red);
                laneBLight.SetState(TrafficLight.LightState.Yellow);
                break;
        }
    }
}