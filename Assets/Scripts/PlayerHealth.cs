using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// This script manages the player's health, including taking damage, healing, and updating health UI elements.
public class PlayerHealth : MonoBehaviour
{
    public float health = 100f; // Current health of the player.
    public float maxHealth = 100f; // Maximum health the player can have.

    [SerializeField] private Color lowHealthColor = Color.red; // Color of the health bar when health is low.
    [SerializeField] private Color highHealthColor = Color.green; // Color of the health bar when health is high.

    [SerializeField] private Image healthBar; // UI image representing the health bar.
    [SerializeField] private TextMeshProUGUI healthText; // UI text displaying the current health.

    private Coroutine healthBarCoroutine; // Coroutine for smoothly updating the health bar.

    // Initializes the health UI when the script starts.
    private void Start()
    {
        UpdateHealText();
    }

    // Reduces the player's health by a specified amount and updates the health UI.
    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount; // Decrease health.
        health = Mathf.Clamp(health, 0, maxHealth); // Ensure health does not go below 0 or above max health.

        UpdateHealthBarSmoothly(); // Smoothly update the health bar.
        UpdateHealText(); // Update the health text UI.

        Debug.Log("Player Health: " + health); // Log the current health.

        // Trigger a damage effect on the screen.
        DamageScreen damageScreen = FindObjectOfType<DamageScreen>();
        if (damageScreen != null)
        {
            damageScreen.TriggerDamageEffect();
        }

        // Check if the player is dead.
        if (health <= 0)
        {
            Debug.Log("Player is Dead!");

            // Notify the GameManager to end the game.
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.EndGame();
            }
            else
            {
                Debug.LogError("GameManager not found!");
            }
        }
    }

    // Increases the player's health by a specified amount and updates the health UI.
    public void Heal(float healAmount)
    {
        if (health < maxHealth) // Only heal if the player's health is not full.
        {
            health = Mathf.Clamp(health + healAmount, 0, maxHealth); // Increase health without exceeding max health.
            UpdateHealthBarSmoothly(); // Smoothly update the health bar.
            UpdateHealText(); // Update the health text UI.

            Debug.Log("Player Healed: " + healAmount + " | Current Health: " + health); // Log healing information.
        }
        else
        {
            Debug.Log("Player's health is already full!"); // Log if healing is not needed.
        }
    }

    // Smoothly updates the health bar over time.
    private void UpdateHealthBarSmoothly()
    {
        if (healthBarCoroutine != null)
        {
            StopCoroutine(healthBarCoroutine); // Stop any ongoing coroutine to avoid conflicts.
        }
        healthBarCoroutine = StartCoroutine(SmoothHealthBarChange());
    }

    // Coroutine to smoothly interpolate the health bar fill and color.
    private IEnumerator SmoothHealthBarChange()
    {
        float startFill = healthBar.fillAmount; // Starting fill amount of the health bar.
        float targetFill = health / maxHealth; // Target fill amount based on current health.
        float elapsedTime = 0f; // Tracks the elapsed time of the animation.
        float duration = 0.5f; // Duration of the smooth transition.

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            healthBar.fillAmount = Mathf.Lerp(startFill, targetFill, elapsedTime / duration); // Interpolate fill amount.
            healthBar.color = Color.Lerp(lowHealthColor, highHealthColor, healthBar.fillAmount); // Interpolate color.
            yield return null; // Wait for the next frame.
        }

        healthBar.fillAmount = targetFill; // Ensure the final fill amount is set accurately.
        healthBar.color = Color.Lerp(lowHealthColor, highHealthColor, healthBar.fillAmount); // Ensure final color.
    }

    // Updates the health text UI with the current health.
    private void UpdateHealText()
    {
        if (healthText != null)
        {
            healthText.text = $"{health}";
        }
    }

    // Checks if the player's health is at maximum.
    public bool IsHealthFull()
    {
        return health >= maxHealth;
    }
}