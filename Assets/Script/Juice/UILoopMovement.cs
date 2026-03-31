using UnityEngine;

public class UILoopMovement : MonoBehaviour
{
    private RectTransform rectTransform;

    [Header("Movement Settings")]
    public float startX = -200f;
    public float endX = 211f;
    public float speed = 150f; // Adjust this in the Inspector to change how fast it moves

    void Start()
    {
        // Automatically grab the RectTransform attached to this UI element
        rectTransform = GetComponent<RectTransform>();

        // Ensure it starts at the correct position
        Vector2 startPos = rectTransform.anchoredPosition;
        startPos.x = startX;
        rectTransform.anchoredPosition = startPos;
    }

    void Update()
    {
        // Use unscaledDeltaTime so the movement ignores Time.timeScale = 0
        float step = speed * Time.unscaledDeltaTime;

        // Move the UI element to the right
        rectTransform.anchoredPosition += new Vector2(step, 0);

        // Check if it has reached or passed the target X position
        if (rectTransform.anchoredPosition.x >= endX)
        {
            // Reset back to the starting X position
            Vector2 resetPos = rectTransform.anchoredPosition;
            resetPos.x = startX;
            rectTransform.anchoredPosition = resetPos;
        }
    }
}