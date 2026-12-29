using UnityEngine;
using TMPro;

public class SpeedometerUI : MonoBehaviour
{
    public AutoController vehicle;
    public TMP_Text speedText;

    void Update()
    {
        if (vehicle && speedText)
            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph) + " km/h";
    }
}
