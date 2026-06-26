using UnityEngine;

public class TrafficLight : MonoBehaviour
{
    [Header("Light Renderers")]
    public Renderer greenLight;
    public Renderer yellowLight;
    public Renderer redLight;

    [Header("Emission Colors")]
    public Color greenEmission  = new Color(0f, 1f, 0.27f) * 2f;
    public Color yellowEmission = new Color(1f, 0.8f, 0f)  * 2f;
    public Color redEmission    = new Color(1f, 0f, 0f)    * 2f;
    public Color offEmission    = Color.black;

    public enum LightState { Green, Yellow, Red }
    public LightState currentState = LightState.Red;

    private void Start()
    {
        // Apply visual sesuai state awal
        ApplyVisual();
    }

    public void SetState(LightState state)
    {
        currentState = state;
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        SetEmissionColor(redLight,    offEmission);
        SetEmissionColor(yellowLight, offEmission);
        SetEmissionColor(greenLight,  offEmission);

        switch (currentState)
        {
            case LightState.Red:
                SetEmissionColor(redLight, redEmission);
                break;
            case LightState.Yellow:
                SetEmissionColor(yellowLight, yellowEmission);
                break;
            case LightState.Green:
                SetEmissionColor(greenLight, greenEmission);
                break;
        }
    }

    private void SetEmissionColor(Renderer r, Color color)
    {
        if (r == null) return;
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        r.GetPropertyBlock(mpb);
        mpb.SetColor("_EmissionColor", color);
        r.SetPropertyBlock(mpb);

        if (color == offEmission)
            r.material.DisableKeyword("_EMISSION");
        else
            r.material.EnableKeyword("_EMISSION");
    }

    public bool ShouldStop() => currentState == LightState.Red
                             || currentState == LightState.Yellow;
}