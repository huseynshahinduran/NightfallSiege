using System.Collections;
using UnityEngine;

// This script spawns health zones at random positions within a defined area at regular intervals.
public class HealthZoneSpawner : MonoBehaviour
{
    [SerializeField] private GameObject healthZonePrefab; // Prefab for the health zone to be spawned.
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(10, 1, 10); // Size of the area where health zones can spawn.

    [SerializeField] private float spawnInterval = 10f; // Time interval between spawning new health zones.
    [SerializeField] private float orbLifetime = 15f; // Lifetime of each spawned health zone before it is destroyed.

    // Called when the script is initialized.
    void Start()
    {
        // Start the coroutine to spawn health zones at regular intervals.
        StartCoroutine(SpawnHealthZones());
    }

    // Coroutine to continuously spawn health zones.
    IEnumerator SpawnHealthZones()
    {
        while (true)
        {
            SpawnHealthZone(); // Spawn a health zone.
            yield return new WaitForSeconds(spawnInterval); // Wait for the specified interval before spawning the next.
        }
    }

    // Spawns a health zone at a random position within the defined area.
    void SpawnHealthZone()
    {
        // Generate a random position within the spawn area.
        Vector3 randomPosition = new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            transform.position.y, // Keep the Y position constant.
            Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
        );

        // Instantiate the health zone prefab at the random position with no rotation.
        GameObject newHealthZone = Instantiate(healthZonePrefab, randomPosition, Quaternion.identity);

        // Start a coroutine to destroy the health zone after its lifetime expires.
        StartCoroutine(DestroyAfterLifetime(newHealthZone));
    }

    // Coroutine to destroy a health zone after a specified lifetime.
    IEnumerator DestroyAfterLifetime(GameObject healthZone)
    {
        yield return new WaitForSeconds(orbLifetime); // Wait for the orb's lifetime.

        if (healthZone != null)
        {
            Destroy(healthZone); // Destroy the health zone.
            Debug.Log("Orb lifetime expired."); // Log the expiration event.
        }
    }

    // Visualizes the spawn area in the Unity Editor using a green wireframe cube.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green; // Set gizmo color to green.
        Gizmos.DrawWireCube(transform.position, spawnAreaSize); // Draw a wireframe cube representing the spawn area.
    }
}