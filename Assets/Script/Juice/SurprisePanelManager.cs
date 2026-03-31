using UnityEngine;
using System.Collections;

public class SurprisePanelManager : MonoBehaviour
{
    public static SurprisePanelManager Instance;

    [Header("UI Settings")]
    [Tooltip("Drag your Surprise UI Panel (the background) here")]
    public GameObject surprisePanelUI;

    [Header("Pop Object Settings")]
    [Tooltip("Drag the specific Game Object you want to physically POP and bounce here")]
    public GameObject objectToPop;

    [Header("Animation Settings")]
    [Tooltip("How long the pop animation takes")]
    public float animDuration = 0.3f;

    [Tooltip("Curve for the bounce effect")]
    public AnimationCurve popCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Make sure the panel is hidden when the game starts
        if (surprisePanelUI != null)
        {
            surprisePanelUI.SetActive(false);
        }
    }

    // The surprise object will call this when it lands!
    public void OpenPanel()
    {
        if (surprisePanelUI != null)
        {
            // Stop any running animations just in case
            StopAllCoroutines();
            StartCoroutine(PopOpenAnimation());
        }
    }

    // Hook this up to a UI Button on your panel to close it!
    public void ClosePanel()
    {
        if (surprisePanelUI != null)
        {
            surprisePanelUI.SetActive(false);
        }
    }

    // THE UPDATED ANIMATION COROUTINE
    private IEnumerator PopOpenAnimation()
    {
        // 1. Shrink the target POP object down to nothing BEFORE the panel turns on
        if (objectToPop != null)
        {
            objectToPop.transform.localScale = Vector3.zero;
        }

        // 2. Turn on the main panel (This triggers UniversalPanel to freeze Time.timeScale to 0!)
        // It will instantly show your dark background.
        surprisePanelUI.SetActive(true);

        // Safety check: if you forgot to assign an object to pop, just stop here.
        if (objectToPop == null) yield break;

        float timeElapsed = 0f;

        while (timeElapsed < animDuration)
        {
            // We MUST use unscaledDeltaTime because the game is paused!
            timeElapsed += Time.unscaledDeltaTime;

            // Calculate how far along we are
            float progress = timeElapsed / animDuration;

            // Look up the bouncy scale multiplier on the curve
            float curveValue = popCurve.Evaluate(progress);

            // Apply the new scale to the specific target object!
            objectToPop.transform.localScale = Vector3.one * curveValue;

            yield return null;
        }

        // 3. Snap to exact final size just to be safe
        objectToPop.transform.localScale = Vector3.one;
    }
}