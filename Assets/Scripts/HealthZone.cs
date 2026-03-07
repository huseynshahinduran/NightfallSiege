using System;
using System.Collections;
using UnityEngine;

// This script manages a healing zone where the player can regenerate health.
public class HealthZone : MonoBehaviour
{
    [SerializeField] private Action onDestroyCallback; // Callback triggered when the health zone is destroyed.
    [SerializeField] private Action onHealFailed; // Callback triggered when healing fails (e.g., full health).

    [SerializeField] private float healAmount = 10f; // Amount of health restored per heal.
    [SerializeField] private float healInterval = 1f; // Interval between continuous healing when the player is inside the zone.
    [SerializeField] private float orbTime = 10f; // Lifetime of the health zone before it expires.

    [SerializeField] private bool destroyOnUse = true; // If true, the health zone is destroyed after a single use.

    private bool isPlayerInside = false; // Tracks if the player is inside the health zone.
    private float nextHealTime = 0f; // Tracks the next time healing can occur.

    // Called when the health zone is initialized.
    private void Start()
    {
        // Start a countdown to destroy the health zone after its lifetime expires.
        StartCoroutine(OrbTimeCountdown());
    }

    // Triggered when another collider enters the health zone.
    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the player.
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                // Heal the player if their health is not full.
                if (playerHealth.health < playerHealth.maxHealth)
                {
                    HealPlayerOnce(playerHealth);

                    // Destroy the health zone if it's configured for single use.
                    if (destroyOnUse)
                    {
                        Destroy(gameObject);
                        onDestroyCallback?.Invoke(); // Invoke the destruction callback if assigned.
                    }
                }
                else
                {
                    Debug.Log("Player's health is already full!");
                    onHealFailed?.Invoke(); // Invoke the healing failed callback if assigned.
                }
            }
        }
    }

    // Continuously checks and heals the player at intervals if the zone is reusable.
    void Update()
    {
        if (!destroyOnUse && isPlayerInside && Time.time >= nextHealTime)
        {
            HealPlayer(); // Heal the player.
            nextHealTime = Time.time + healInterval; // Set the next heal time.
        }
    }

    // Heals the player by the configured amount if their health is not full.
    private void HealPlayer()
    {
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            if (playerHealth.health < playerHealth.maxHealth)
            {
                playerHealth.Heal(healAmount); // Heal the player.
                Debug.Log("Player healed: " + healAmount);
            }
            else
            {
                Debug.Log("Player's health is already full!");
            }
        }
    }

    // Heals the player once (used for single-use health zones).
    private void HealPlayerOnce(PlayerHealth playerHealth)
    {
        playerHealth.Heal(healAmount);
        Debug.Log("Player healed once: " + healAmount);
    }

    // Countdown coroutine to destroy the health zone after its lifetime expires.
    private IEnumerator OrbTimeCountdown()
    {
        yield return new WaitForSeconds(orbTime); // Wait for the configured lifetime.
        Debug.Log("Orb time expired."); // Log expiration message.
        Destroy(gameObject); // Destroy the health zone.
        onDestroyCallback?.Invoke(); // Invoke the destruction callback if assigned.
    }
}