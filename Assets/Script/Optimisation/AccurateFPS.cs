using UnityEngine;
using TMPro; // You MUST include this namespace to talk to TextMeshPro!

public class AccurateFPS : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Drag your TextMeshPro UI element here")]
    public TextMeshProUGUI fpsText;

    private float deltaTime = 0.0f;

    void Update()
    {
        // Smooth out the delta time so the numbers are readable
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        // Calculate the milliseconds and the Frames Per Second
        float msec = deltaTime * 1000.0f;
        float fps = 1.0f / deltaTime;

        // Safety check: Make sure we actually assigned the UI text in the Inspector
        if (fpsText != null)
        {
            // Format the text string
            fpsText.text = string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps);

            // Apply the color coding
            if (fps < 30)
                fpsText.color = Color.red; // Bad lag!
            else if (fps < 55)
                fpsText.color = Color.yellow; // Dropping frames
            else
                fpsText.color = Color.green; // Buttery smooth!
        }
    }
}