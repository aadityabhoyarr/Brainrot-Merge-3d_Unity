using UnityEngine;
using TMPro;

public class AccurateFPS : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI fpsText;

    private float deltaTime = 0.0f;

    // NEW: Timer to prevent Canvas rebuilds
    private float textUpdateTimer = 0.25f;

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        // Count down the timer
        textUpdateTimer -= Time.deltaTime;

        // Only update the Text element every 0.25 seconds (4 times a second)
        if (textUpdateTimer <= 0f && fpsText != null)
        {
            float msec = deltaTime * 1000.0f;
            float fps = 1.0f / deltaTime;

            fpsText.text = string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps);

            if (fps < 30) fpsText.color = Color.red;
            else if (fps < 55) fpsText.color = Color.yellow;
            else fpsText.color = Color.green;

            // Reset the timer
            textUpdateTimer = 0.25f;
        }
    }
}