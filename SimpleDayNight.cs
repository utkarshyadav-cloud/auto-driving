using UnityEngine;

public class SimpleDayNight : MonoBehaviour
{
    public Light sun;
    public Light[] streetLights;
    [Range(0f, 1f)] public float nightAmount = 1f;
    public Color dayFog = new Color(0.65f, 0.72f, 0.78f);
    public Color nightFog = new Color(0.08f, 0.11f, 0.17f);

    void Update()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = Color.Lerp(dayFog, nightFog, nightAmount);
        RenderSettings.fogDensity = Mathf.Lerp(0.002f, 0.012f, nightAmount);

        if (sun)
        {
            sun.intensity = Mathf.Lerp(1.1f, 0.12f, nightAmount);
            sun.color = Color.Lerp(Color.white, new Color(0.45f, 0.55f, 0.8f), nightAmount);
        }

        if (streetLights != null)
            foreach (Light lightSource in streetLights)
                if (lightSource) lightSource.enabled = nightAmount > 0.35f;
    }
}
