using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

// This script manages the end screen UI, displaying game statistics such as zombies killed,
// bosses killed, and total playtime. It also allows the player to return to the main menu.
public class EndScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI zombiesKilledText; // UI text element to display the number of zombies killed.
    [SerializeField] private TextMeshProUGUI bossesKilledText;  // UI text element to display the number of bosses killed.
    [SerializeField] private TextMeshProUGUI playTimeText;      // UI text element to display the total playtime.

    private void Start()
    {
        // Retrieve the player's statistics saved in PlayerPrefs.
        int zombieKillCount = PlayerPrefs.GetInt("ZombieKillCount", 0); // Total zombies killed.
        int bossKillCount = PlayerPrefs.GetInt("BossKillCount", 0);     // Total bosses killed.
        float gameTime = PlayerPrefs.GetFloat("GameTime", 0f);          // Total playtime in seconds.

        // Update the UI text elements with the retrieved values.
        zombiesKilledText.text = $"Zombies: {zombieKillCount}";
        bossesKilledText.text = $"Bosses: {bossKillCount}";
        playTimeText.text = $"Time: {FormatTime(gameTime)}";
    }

    // Formats the total playtime from seconds into a MM:SS string format.
    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60); // Extract the total minutes.
        int seconds = Mathf.FloorToInt(time % 60); // Extract the remaining seconds.
        return $"{minutes:D2}:{seconds:D2}";       // Return formatted time as "MM:SS".
    }

    // Handles the action to return to the main menu scene.
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("Main Menu"); // Load the main menu scene.
    }
}