using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// This script manages the pause menu functionality, including pausing and resuming the game,
// updating the field of view (FOV), and returning to the main menu.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel; // Reference to the pause menu UI panel.
    [SerializeField] private Slider fovSlider;      // Slider to adjust the player's field of view (FOV).
    [SerializeField] private Camera playerCamera;   // Reference to the player's camera.

    private bool isPaused = false; // Flag to check if the game is currently paused.

    // Initializes the pause menu settings and retrieves the saved FOV.
    void Start()
    {
        pausePanel.SetActive(false); // Ensure the pause menu is hidden at the start.

        // Load the saved FOV from PlayerPrefs and apply it to the camera and slider.
        float savedFOV = PlayerPrefs.GetFloat("PlayerFOV", playerCamera.fieldOfView);
        playerCamera.fieldOfView = savedFOV;
        fovSlider.value = savedFOV;

        // Add a listener to the FOV slider to update the camera's field of view in real time.
        fovSlider.onValueChanged.AddListener(UpdateFOV);
    }

    // Checks for the Escape key input to toggle between pause and resume.
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // Pauses the game and displays the pause menu.
    void PauseGame()
    {
        pausePanel.SetActive(true); // Show the pause menu.
        Time.timeScale = 0f; // Stop the game's time.
        Cursor.lockState = CursorLockMode.None; // Unlock and show the cursor for interaction.
        Cursor.visible = true;
        isPaused = true;

        // Pause all zombie-related audio.
        ZombieController[] zombies = FindObjectsOfType<ZombieController>();
        foreach (var zombie in zombies)
        {
            AudioSource zombieAudio = zombie.GetComponent<AudioSource>();
            if (zombieAudio != null && zombieAudio.isPlaying)
            {
                zombieAudio.Pause();
            }
        }

        // Pause the player's firing system audio if it's playing.
        FireSystem fireSystem = FindObjectOfType<FireSystem>();
        if (fireSystem != null)
        {
            AudioSource gunAudio = fireSystem.GetComponent<AudioSource>();
            if (gunAudio != null && gunAudio.isPlaying)
            {
                gunAudio.Pause();
            }
        }
    }

    // Resumes the game and hides the pause menu.
    void ResumeGame()
    {
        pausePanel.SetActive(false); // Hide the pause menu.
        Time.timeScale = 1f; // Resume the game's time.
        Cursor.lockState = CursorLockMode.Locked; // Lock and hide the cursor for gameplay.
        Cursor.visible = false;
        isPaused = false;

        // Resume all paused zombie-related audio.
        ZombieController[] zombies = FindObjectsOfType<ZombieController>();
        foreach (var zombie in zombies)
        {
            AudioSource zombieAudio = zombie.GetComponent<AudioSource>();
            if (zombieAudio != null)
            {
                zombieAudio.UnPause();
            }
        }

        // Resume the player's firing system audio.
        FireSystem fireSystem = FindObjectOfType<FireSystem>();
        if (fireSystem != null)
        {
            AudioSource gunAudio = fireSystem.GetComponent<AudioSource>();
            if (gunAudio != null)
            {
                gunAudio.UnPause();
            }
        }
    }

    // Updates the player's field of view (FOV) and saves it to PlayerPrefs.
    public void UpdateFOV(float value)
    {
        playerCamera.fieldOfView = value; // Apply the new FOV value to the camera.
        PlayerPrefs.SetFloat("PlayerFOV", value); // Save the FOV setting.
        PlayerPrefs.Save();
    }

    // Returns to the main menu scene and resets the game's time scale.
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Ensure the game's time is running.
        SceneManager.LoadScene("Main Menu"); // Load the main menu scene.
    }
}