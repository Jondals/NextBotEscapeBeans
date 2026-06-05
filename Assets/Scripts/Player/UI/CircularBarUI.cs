using UnityEngine;
using UnityEngine.UI;

public class CircularBarUI : MonoBehaviour
{
    public Image fillImage;
    [Range(0f, 1f)] public float currentValue = 1f;
    public float smoothSpeed = 8f;

    float displayedValue = 1f;

    public Image borderImage;
    public float pulseThreshold = 0.3f;
    public float pulseSpeed = 3f;

    void Update()
    {
        displayedValue = Mathf.Lerp(displayedValue, currentValue, Time.deltaTime * smoothSpeed);
        fillImage.fillAmount = displayedValue;

        if (borderImage && currentValue < pulseThreshold)
        {
            float pulse = 0.5f + Mathf.PingPong(Time.time * pulseSpeed, 0.5f);
            borderImage.color = new Color(1f, pulse, pulse);
        }
    }

    public void SetValue(float normalizedValue)
    {
        currentValue = Mathf.Clamp01(normalizedValue);
    }
}
