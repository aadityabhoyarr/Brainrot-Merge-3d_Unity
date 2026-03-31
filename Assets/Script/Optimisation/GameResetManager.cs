using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResetManager : MonoBehaviour
{
    // You will link this function to a "Reset" UI Button
    public void HardResetGame()
    {
        // 1. Completely wipe all saved data (Coins, Best Score, Level, XP)
        PlayerPrefs.DeleteAll();

        // Force Unity to save the wipe to the phone's storage immediately
        PlayerPrefs.Save();

        // 2. Safety Check: Unfreeze the game! 
        // If the player clicks reset while a UI panel is open, time is set to 0.
        // We must reset it to 1 so the newly loaded scene isn't frozen.
        Time.timeScale = 1f;

        // 3. Reload the current scene to start fresh from the very beginning
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Debug.Log("GAME FULLY RESET!");
    }
}