using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI Settings")]
    public TextMeshProUGUI currentScoreText;
    public TextMeshProUGUI currentScoreTextShadow;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI bestScoreTextShadow;

    public TextMeshProUGUI bestScoreText_main;
    public TextMeshProUGUI bestScoreTextShadow_main;

    [Header("Combo Word Settings ('COMBO')")]
    public TextMeshProUGUI comboWordText;
    public TextMeshProUGUI comboWordShadowText;

    [Header("Combo Number Settings ('x2', 'x3')")]
    public TextMeshProUGUI comboNumberText;
    public TextMeshProUGUI comboNumberShadowText;

    [Header("Score Settings")]
    public float countSpeed = 250f;

    [Header("Combo Timers")]
    public float comboTimeout = 1.5f;
    public float announcementDuration = 0.8f;

    private int currentScore = 0;
    private int bestScore = 0;

    private int currentMultiplier = 0;
    private float comboTimer = 0f;
    private float displayedScore = 0f;

    private Coroutine comboCoroutine;

    private Vector3 originalWordPos;
    private Vector3 originalWordShadowPos;
    private Vector3 originalNumPos;
    private Vector3 originalNumShadowPos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateBestScoreUI();
        if (currentScoreText != null) currentScoreText.text = "0";
        if (currentScoreTextShadow != null) currentScoreTextShadow.text = "0";

        // Setup Word Texts
        if (comboWordText != null)
        {
            originalWordPos = comboWordText.transform.position;
            HideText(comboWordText);
        }
        if (comboWordShadowText != null)
        {
            originalWordShadowPos = comboWordShadowText.transform.position;
            HideText(comboWordShadowText);
        }

        // Setup Number Texts
        if (comboNumberText != null)
        {
            originalNumPos = comboNumberText.transform.position;
            HideText(comboNumberText);
        }
        if (comboNumberShadowText != null)
        {
            originalNumShadowPos = comboNumberShadowText.transform.position;
            HideText(comboNumberShadowText);
        }
    }

    void HideText(TextMeshProUGUI txt)
    {
        Color c = txt.color;
        c.a = 0;
        txt.color = c;
        txt.transform.localScale = Vector3.zero;
    }

    void Update()
    {
        if (currentMultiplier > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f) currentMultiplier = 0;
        }

        if (displayedScore < currentScore)
        {
            displayedScore = Mathf.MoveTowards(displayedScore, currentScore, countSpeed * Time.deltaTime);

            // OPTIMIZATION: Convert to string only once to save memory!
            string scoreString = Mathf.CeilToInt(displayedScore).ToString();

            if (currentScoreText != null) currentScoreText.text = scoreString;
            if (currentScoreTextShadow != null) currentScoreTextShadow.text = scoreString;
        }
    }

    // --- NEW: FOR CONTINUING A SAVED GAME ---
    public void LoadSavedScore(int savedScore)
    {
        currentScore = savedScore;

        // Snap the displayed score instantly so it doesn't slowly count up from 0 when loading
        displayedScore = savedScore;

        string scoreString = savedScore.ToString();
        if (currentScoreText != null) currentScoreText.text = scoreString;
        if (currentScoreTextShadow != null) currentScoreTextShadow.text = scoreString;
    }
    // ----------------------------------------

    public int AddScore(int baseAmount)
    {
        currentMultiplier++;
        comboTimer = comboTimeout;

        if (currentMultiplier >= 2)
        {
            if (comboCoroutine != null) StopCoroutine(comboCoroutine);
            comboCoroutine = StartCoroutine(AnimateComboAnnouncement(currentMultiplier));
        }

        int finalScore = baseAmount * currentMultiplier;
        currentScore += finalScore;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddXP(finalScore);
        }

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            UpdateBestScoreUI();
        }

        // IMPORTANT: We must tell the SaveLoadManager to save the new score!
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.SaveGame(currentScore);
        }

        return finalScore;
    }

    private IEnumerator AnimateComboAnnouncement(int multiplier)
    {
        // (Keep all your existing combo animation code exactly as it is here!)
        bool isFirstPop = (multiplier == 2);

        if (comboWordText != null) comboWordText.text = "COMBO!";
        if (comboWordShadowText != null) comboWordShadowText.text = "COMBO!";

        string numString = "x" + multiplier;
        if (comboNumberText != null) comboNumberText.text = numString;
        if (comboNumberShadowText != null) comboNumberShadowText.text = numString;

        if (comboWordText != null) comboWordText.transform.position = originalWordPos;
        if (comboWordShadowText != null) comboWordShadowText.transform.position = originalWordShadowPos;
        if (comboNumberText != null) comboNumberText.transform.position = originalNumPos;
        if (comboNumberShadowText != null) comboNumberShadowText.transform.position = originalNumShadowPos;

        Color wColor = comboWordText != null ? comboWordText.color : Color.clear;
        Color wsColor = comboWordShadowText != null ? comboWordShadowText.color : Color.clear;
        Color nColor = comboNumberText != null ? comboNumberText.color : Color.clear;
        Color nsColor = comboNumberShadowText != null ? comboNumberShadowText.color : Color.clear;

        if (!isFirstPop)
        {
            wColor.a = 1f; wsColor.a = 1f;
            if (comboWordText != null) { comboWordText.color = wColor; comboWordText.transform.localScale = Vector3.one; }
            if (comboWordShadowText != null) { comboWordShadowText.color = wsColor; comboWordShadowText.transform.localScale = Vector3.one; }
        }

        float bounceTimer = 0f;
        float bounceDuration = 0.2f;

        while (bounceTimer < bounceDuration)
        {
            bounceTimer += Time.deltaTime;
            float t = bounceTimer / bounceDuration;
            float scalePop = Mathf.LerpUnclamped(0.5f, 1.2f, t);
            Vector3 currentScale = new Vector3(scalePop, scalePop, 1f);

            nColor.a = Mathf.Lerp(0, 1, t);
            nsColor.a = Mathf.Lerp(0, 1, t);
            if (comboNumberText != null) { comboNumberText.color = nColor; comboNumberText.transform.localScale = currentScale; }
            if (comboNumberShadowText != null) { comboNumberShadowText.color = nsColor; comboNumberShadowText.transform.localScale = currentScale; }

            if (isFirstPop)
            {
                wColor.a = Mathf.Lerp(0, 1, t);
                wsColor.a = Mathf.Lerp(0, 1, t);
                if (comboWordText != null) { comboWordText.color = wColor; comboWordText.transform.localScale = currentScale; }
                if (comboWordShadowText != null) { comboWordShadowText.color = wsColor; comboWordShadowText.transform.localScale = currentScale; }
            }
            yield return null;
        }

        if (comboNumberText != null) { comboNumberText.transform.localScale = Vector3.one; nColor.a = 1f; comboNumberText.color = nColor; }
        if (comboNumberShadowText != null) { comboNumberShadowText.transform.localScale = Vector3.one; nsColor.a = 1f; comboNumberShadowText.color = nsColor; }
        if (isFirstPop)
        {
            if (comboWordText != null) { comboWordText.transform.localScale = Vector3.one; wColor.a = 1f; comboWordText.color = wColor; }
            if (comboWordShadowText != null) { comboWordShadowText.transform.localScale = Vector3.one; wsColor.a = 1f; comboWordShadowText.color = wsColor; }
        }

        yield return new WaitForSeconds(announcementDuration);

        float fadeTimer = 0f;
        float fadeDuration = 0.5f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            float t = fadeTimer / fadeDuration;
            float currentAlpha = Mathf.Lerp(1, 0, t);
            Vector3 moveUp = Vector3.up * 20f * Time.deltaTime;

            wColor.a = currentAlpha; wsColor.a = currentAlpha;
            nColor.a = currentAlpha; nsColor.a = currentAlpha;

            if (comboWordText != null) { comboWordText.color = wColor; comboWordText.transform.position += moveUp; }
            if (comboWordShadowText != null) { comboWordShadowText.color = wsColor; comboWordShadowText.transform.position += moveUp; }
            if (comboNumberText != null) { comboNumberText.color = nColor; comboNumberText.transform.position += moveUp; }
            if (comboNumberShadowText != null) { comboNumberShadowText.color = nsColor; comboNumberShadowText.transform.position += moveUp; }

            yield return null;
        }

        if (comboWordText != null) HideText(comboWordText);
        if (comboWordShadowText != null) HideText(comboWordShadowText);
        if (comboNumberText != null) HideText(comboNumberText);
        if (comboNumberShadowText != null) HideText(comboNumberShadowText);
    }

    void UpdateBestScoreUI()
    {
        if (bestScoreText != null) bestScoreText.text = bestScore.ToString();
        if (bestScoreText_main != null) bestScoreText_main.text = bestScore.ToString();

        if (bestScoreTextShadow != null) bestScoreTextShadow.text = bestScore.ToString();
        if (bestScoreTextShadow_main != null) bestScoreTextShadow_main.text = bestScore.ToString();
    }
}