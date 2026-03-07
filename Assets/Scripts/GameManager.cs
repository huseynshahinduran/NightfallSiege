using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// This script manages the overall game state, including the timer, UI updates, and game-ending conditions.
public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText; // UI element displaying the timer or game status.
    [SerializeField] private Image timerBar; // Progress bar for visualizing time elapsed.

    [SerializeField] private float elapsedTime = 0f; // Tracks the total elapsed time since the game started.
    
    private int zombieKillCount = 0; // Tracks the total number of zombies killed.
    private int bossKillCount = 0; // Tracks the total number of bosses killed.

    private bool gameEnded = false; // Flag to indicate whether the game has ended.

    // Called when the game starts.
    void Start()
    {
        // Start the game timer coroutine.
        StartCoroutine(GameTimer());
    }

    // Coroutine to update the game timer and UI elements every frame.
    IEnumerator GameTimer()
    {
        while (!gameEnded)
        {
            elapsedTime += Time.deltaTime; // Increment elapsed time.

            // Calculate minutes and seconds from elapsed time.
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            // Update the countdown text with the formatted time.
            if (countdownText != null)
            {
                countdownText.text = $"{minutes:D2}:{seconds:D2}";
            }

            // Update the timer bar's fill amount based on elapsed time.
            if (timerBar != null)
            {
                timerBar.fillAmount = (elapsedTime % 60f) / 60;
            }

            yield return null; // Wait for the next frame.
        }
    }

    // Increments the count of regular zombies killed.
    public void IncrementZombieKill()
    {
        zombieKillCount++;
    }

    // Increments the count of boss zombies killed.
    public void IncrementBossKill()
    {
        bossKillCount++;
    }

    // Ends the game and disables player and enemy interactions.
    public void EndGame()
    {
        gameEnded = true; // Set the game-ended flag to true.

        // Disable player movement and interactions.
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        CameraControl cameraControl = FindObjectOfType<CameraControl>();
        FireSystem fireSystem = FindObjectOfType<FireSystem>();
        ZombieSpawner zombieSpawner = FindObjectOfType<ZombieSpawner>();

        if (playerMovement != null)
            playerMovement.LockMovement();

        if (cameraControl != null)
            cameraControl.LockCamera();

        if (fireSystem != null)
            fireSystem.LockShooting();

        if (zombieSpawner != null)
            zombieSpawner.LockSpawn();

        // Save game statistics to PlayerPrefs for display on the end screen.
        PlayerPrefs.SetInt("ZombieKillCount", zombieKillCount);
        PlayerPrefs.SetInt("BossKillCount", bossKillCount);
        PlayerPrefs.SetFloat("GameTime", elapsedTime);
        PlayerPrefs.Save();

        StopAllZombies(); // Stop all zombies from moving or acting.

        SceneManager.LoadScene("EndScreen");
    }

    // Stops all zombies currently active in the scene.
    void StopAllZombies()
    {
        // Find all zombies in the scene and call their stop behavior.
        ZombieController[] zombies = FindObjectsOfType<ZombieController>();

        foreach (ZombieController zombie in zombies)
        {
            zombie.StopZombie(); // Call the method to stop each zombie's behavior.
        }
    }

    // Returns whether the game has ended.
    public bool IsGameEnded()
    {
        return gameEnded;
    }
}