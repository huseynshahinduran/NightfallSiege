using UnityEngine;
using UnityEngine.SceneManagement;

// This script handles the main menu functionality, allowing the player to start the game,
// navigate to the settings menu, or quit the application.
public class MainMenu : MonoBehaviour
{
    // Starts the game by loading the "Game" scene.
    public void PlayGame()
    {
        SceneManager.LoadScene("Game"); // Load the main gameplay scene.
    }

    // Opens the settings menu by loading the "Settings" scene.
    public void Settings()
    {
        SceneManager.LoadScene("Settings"); // Load the settings scene.
    }

    // Quits the game and logs the action (useful during testing).
    public void QuitGame()
    {
        Application.Quit(); // Quit the application.
        Debug.Log("Game has been quit."); // Log to confirm quit action in the Unity Editor.
    }
}