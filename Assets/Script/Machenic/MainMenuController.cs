using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameplayUIPanel; // Your in-game score/level UI

    [Header("Buttons")]
    public GameObject continueButton;

    void Start()
    {
        // 1. Ensure the right UI is showing at launch
        mainMenuPanel.SetActive(true);
        if (gameplayUIPanel != null) gameplayUIPanel.SetActive(false);

        // 2. Only show the CONTINUE button if a save file actually exists!
        if (SaveLoadManager.Instance != null && SaveLoadManager.Instance.HasSaveFile())
        {
            continueButton.SetActive(true);
        }
        else
        {
            continueButton.SetActive(false);
        }

        // Freeze the game in the background while in the menu
        Time.timeScale = 0f;
    }

    public void OnClick_NewGame()
    {
        // Delete old save and clear the arena
        SaveLoadManager.Instance.DeleteSaveFile();
        SaveLoadManager.Instance.ClearBoard();

        // Optional: You might need to tell your ScoreManager and LevelManager to reset to 0 here!

        StartGame();
    }

    public void OnClick_Continue()
    {
        SaveLoadManager.Instance.ClearBoard();
        GameSaveData data = SaveLoadManager.Instance.LoadGame();

        if (data != null)
        {
            SaveLoadManager.Instance.SpawnSavedItems(data);

            // --- ADD THIS LINE ---
            if (ScoreManager.Instance != null) ScoreManager.Instance.LoadSavedScore(data.savedScore);
        }

        StartGame();
    }

    private void StartGame()
    {
        // Unfreeze time
        Time.timeScale = 1f;

        // Switch panels
        mainMenuPanel.SetActive(false);
        if (gameplayUIPanel != null) gameplayUIPanel.SetActive(true);
    }
}