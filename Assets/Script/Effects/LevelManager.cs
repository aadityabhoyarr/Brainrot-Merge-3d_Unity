using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("UI References - In-Game")]
    [Tooltip("Drag the In-Game Orange Fill object here")]
    public RectTransform fillBarRect;
    public TextMeshProUGUI levelText;

    [Header("UI References - Main Menu")]
    [Tooltip("Drag the Main Menu Orange Fill object here")]
    public RectTransform fillBarRect_main;
    public TextMeshProUGUI levelText_main;

    [Header("Bar Transform Settings (Empty)")]
    public float minWidth = 60f;
    public float minPosX = -463.47f;

    [Header("Bar Transform Settings (Full)")]
    public float maxWidth = 493.54f;
    public float maxPosX = -246.77f;

    [Header("Level Settings")]
    public int currentLevel = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 1000f;
    public float xpMultiplierPerLevel = 1.5f;

    [Header("Animation Settings")]
    public float fillSpeed = 5f;

    private float targetPercentage = 0f;
    private float currentPercentage = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        currentXP = PlayerPrefs.GetFloat("CurrentXP", 0f);
        xpToNextLevel = PlayerPrefs.GetFloat("XPToNextLevel", 1000f);

        UpdateUIText();

        targetPercentage = currentXP / xpToNextLevel;
        currentPercentage = targetPercentage;
        UpdateBarVisuals(currentPercentage);
    }

    void Update()
    {
        if (Mathf.Abs(currentPercentage - targetPercentage) > 0.001f)
        {
            currentPercentage = Mathf.Lerp(currentPercentage, targetPercentage, Time.deltaTime * fillSpeed);
            UpdateBarVisuals(currentPercentage);
        }
    }

    private void UpdateBarVisuals(float percent)
    {
        float currentWidth = Mathf.Lerp(minWidth, maxWidth, percent);
        float currentPosX = Mathf.Lerp(minPosX, maxPosX, percent);

        // Update the In-Game Bar
        if (fillBarRect != null)
        {
            fillBarRect.sizeDelta = new Vector2(currentWidth, fillBarRect.sizeDelta.y);
            fillBarRect.anchoredPosition = new Vector2(currentPosX, fillBarRect.anchoredPosition.y);
        }

        // Update the Main Menu Bar
        if (fillBarRect_main != null)
        {
            fillBarRect_main.sizeDelta = new Vector2(currentWidth, fillBarRect_main.sizeDelta.y);
            fillBarRect_main.anchoredPosition = new Vector2(currentPosX, fillBarRect_main.anchoredPosition.y);
        }
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }

        targetPercentage = currentXP / xpToNextLevel;
    }

    private void LevelUp()
    {
        currentLevel++;
        currentXP -= xpToNextLevel;
        xpToNextLevel *= xpMultiplierPerLevel;

        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.SetFloat("CurrentXP", currentXP);
        PlayerPrefs.SetFloat("XPToNextLevel", xpToNextLevel);

        UpdateUIText();

        currentPercentage = 0f;
    }

    private void UpdateUIText()
    {
        if (levelText != null) levelText.text = "LEVEL " + currentLevel;
        if (levelText_main != null) levelText_main.text = "LEVEL " + currentLevel;
    }
}