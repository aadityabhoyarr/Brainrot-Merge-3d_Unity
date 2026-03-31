using UnityEngine;

public class RotateAndPulseUI : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("How fast the image spins. Negative numbers spin the other way!")]
    public float rotationSpeed = -25f;

    [Header("Pulse Settings")]
    [Tooltip("The smallest size it will shrink to")]
    public float minScale = 10.5f;

    [Tooltip("The largest size it will grow to")]
    public float maxScale = 12.0f;

    [Tooltip("How fast it breathes in and out")]
    public float pulseSpeed = 2f;

    void Update()
    {
        // 1. CONTINUOUS ROTATION
        // We use unscaledDeltaTime so it ignores the Time.timeScale = 0 freeze!
        transform.Rotate(0f, 0f, rotationSpeed * Time.unscaledDeltaTime);

        // 2. SMOOTH PULSING
        // Mathf.Sin creates a smooth, repeating wave based on real-world time.
        // We convert that wave to a 0-to-1 percentage so we can Lerp between min and max size!
        float wave = Mathf.Sin(Time.unscaledTime * pulseSpeed);
        float percentage = (wave + 1f) / 2f;

        // Calculate the current size
        float currentScale = Mathf.Lerp(minScale, maxScale, percentage);

        // Apply it to the UI RectTransform (keep Z at 1 for UI elements)
        transform.localScale = new Vector3(currentScale, currentScale, 1f);
    }
}