using System.Collections;
using UnityEngine;

public class SpawnPop : MonoBehaviour
{
    [Header("Pop Animation Settings")]
    [Tooltip("How long the pop animation takes in seconds")]
    public float duration = 0.3f;

    [Tooltip("The curve that controls the scaling. Tip: Make it go slightly above 1 for a bounce!")]
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Vector3 targetScale;

    void Start()
    {
        // 1. Remember the actual size of the prefab
        targetScale = transform.localScale;

        // 2. Shrink it down to zero instantly before the first frame renders
        transform.localScale = Vector3.zero;

        // 3. Start the growing process
        StartCoroutine(PopAnimation());
    }

    IEnumerator PopAnimation()
    {
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            // Increase our timer
            timeElapsed += Time.deltaTime;

            // Calculate how far along we are (from 0.0 to 1.0)
            float progress = timeElapsed / duration;

            // Check the curve to see what our scale multiplier should be right now
            float curveValue = scaleCurve.Evaluate(progress);

            // Apply the scale!
            transform.localScale = targetScale * curveValue;

            // Wait until the next frame
            yield return null;
        }

        // 4. Force it to the exact final scale just in case the math was off by a fraction
        transform.localScale = targetScale;
    }
}