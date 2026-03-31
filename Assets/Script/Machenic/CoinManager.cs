using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI Settings")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI coinTextShadow;
    public TextMeshProUGUI coinText_main;
    public TextMeshProUGUI coinTextShadow_main;

    [Tooltip("How fast the text counts up to the new total")]
    public float countSpeed = 10f;

    [Header("Combo Settings")]
    [Tooltip("How many seconds between merges to keep the combo alive?")]
    public float comboTimeout = 1.0f;

    // The actual amount of money you have
    private int currentCoins = 0;

    // The number currently spinning on the screen
    private float displayedCoins = 0f;

    private int currentCombo = 0;
    private float comboTimer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // ---------------------------------------------------------
        // THE FIX 1: Load saved coins from the phone's memory
        // ---------------------------------------------------------
        currentCoins = PlayerPrefs.GetInt("TotalCoins", 0);

        // Instantly snap the visual display to match the saved total
        // so it doesn't try to count all the way up from 0 every time you open the app!
        displayedCoins = currentCoins;
        if (coinText != null) coinText.text = currentCoins.ToString();
        if (coinTextShadow != null) coinTextShadow.text = currentCoins.ToString();
        if (coinText_main != null) coinText_main.text = currentCoins.ToString();
        if (coinTextShadow_main != null) coinTextShadow_main.text = currentCoins.ToString();
    }

    void Update()
    {
        // 1. COMBO TIMER LOGIC
        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                currentCombo = 0;
            }
        }

        // 2. THE COUNTING ANIMATION
        if (displayedCoins < currentCoins)
        {
            displayedCoins = Mathf.MoveTowards(displayedCoins, currentCoins, countSpeed * Time.deltaTime);

            // OPTIMIZATION: Convert the number to a string just once!
            string coinString = Mathf.CeilToInt(displayedCoins).ToString();

            // Update the in-game UI
            if (coinText != null) coinText.text = coinString;
            if (coinTextShadow != null) coinTextShadow.text = coinString; // Fixed: Shadow now updates!

            // Update the Main Menu UI
            if (coinText_main != null) coinText_main.text = coinString;
            if (coinTextShadow_main != null) coinTextShadow_main.text = coinString; // Fixed: Main Menu Shadow now updates!
        }
    }

    public void RegisterMerge(int coinValue)
    {
        currentCombo++;
        comboTimer = comboTimeout;

        if (currentCombo >= 3)
        {
            AddCoins(coinValue);
        }
    }

    private void AddCoins(int amount)
    {
        currentCoins += amount;

        // ---------------------------------------------------------
        // THE FIX 2: Save the new total the exact millisecond they are earned
        // ---------------------------------------------------------
        PlayerPrefs.SetInt("TotalCoins", currentCoins);
    }
}