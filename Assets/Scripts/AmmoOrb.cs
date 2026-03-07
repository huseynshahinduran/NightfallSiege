using System;
using System.Collections;
using UnityEngine;

// Class representing an ammo orb that provides additional ammo to the player when collected.
public class AmmoOrb : MonoBehaviour
{
    [SerializeField] private int ammoToGive = 30; // The amount of ammo the orb will give to the player.
    [SerializeField] private float orbLifetime = 10f; // The time in seconds before the orb automatically expires.

    public Action OnDestroyCallback; // Callback triggered when the orb is destroyed.

    // Called when the orb is initialized.
    private void Start()
    {
        // Starts a coroutine to destroy the orb after its lifetime expires.
        StartCoroutine(DestroyAfterTime());
    }

    // Triggered when another collider enters the orb's trigger collider.
    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the player.
        if (other.CompareTag("Player"))
        {
            // Try to get the FireSystem component from the player.
            FireSystem fireSystem = other.GetComponentInChildren<FireSystem>();

            if (fireSystem != null)
            {
                // Add ammo to the player's fire system.
                fireSystem.AddAmmo(ammoToGive);
                // Update the ammo display on the player's UI.
                fireSystem.UpdateAmmoText();
                // Destroy the orb after it's collected.
                DestroyOrb();
            }
        }
    }

    // Coroutine to destroy the orb after a set duration.
    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(orbLifetime); // Waits for the orb's lifetime duration.
        DestroyOrb(); // Removes the orb from the scene.
    }

    private void DestroyOrb()
    {
        OnDestroyCallback?.Invoke(); // Notify spawner about destruction.
        Destroy(gameObject);
    }
}