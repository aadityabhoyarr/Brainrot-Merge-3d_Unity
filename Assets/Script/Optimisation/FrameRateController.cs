using UnityEngine;

public class FrameRateController : MonoBehaviour
{
    [Header("Performance Settings")]
    [Tooltip("Target frames per second. Set high to push the device to its limits.")]
    [Range(30, 300)] // INCREASED THE LIMIT TO 300!
    public int targetFPS = 200;

    static FrameRateController instance;

    void Awake()
    {
        // Ensure only one controller exists
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        ApplyFrameRate();
    }

    // NEW: This function runs automatically whenever you change the slider in the Unity Inspector!
    void OnValidate()
    {
        // This lets you test different frame rates live while the game is running in the Editor.
        if (Application.isPlaying)
        {
            ApplyFrameRate();
        }
    }

    void ApplyFrameRate()
    {
        // Required so targetFrameRate actually works
        QualitySettings.vSyncCount = 0;

        // Request desired frame rate
        Application.targetFrameRate = targetFPS;

        // Prevent screen dim / sleep on mobile
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

#if UNITY_ANDROID
        // Reduce background thread pressure to give more CPU to the game loop
        Application.backgroundLoadingPriority = ThreadPriority.Low;
#endif
    }
}
