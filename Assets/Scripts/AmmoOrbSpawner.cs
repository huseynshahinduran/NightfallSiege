using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Class responsible for spawning ammo orbs within a specified area at regular intervals.
public class AmmoOrbSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ammoOrbPrefab; // Prefab for the ammo orb to be spawned.
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(10, 1, 10); // Defines the size of the spawn area.
    private List<GameObject> activeOrbs = new List<GameObject>(); // List to track active orbs.

    [SerializeField] private float spawnInterval = 10f; // Time interval between each spawn.

    [SerializeField] private int maxOrbs = 3; // Maximum number of orbs that can exist at the same time.

    // Called when the spawner is initialized.
    private void Start()
    {
        // Start a coroutine to spawn orbs continuously at regular intervals.
        StartCoroutine(SpawnOrbsContinously());
    }

    // Coroutine that spawns orbs repeatedly after the specified spawn interval.
    private IEnumerator SpawnOrbsContinously()
    {
        while (true)
        {
            activeOrbs.RemoveAll(orb => orb == null);

            if(activeOrbs.Count < maxOrbs)
            {
                SpawnOrb(); // Spawn a new ammo orb.
            }
            yield return new WaitForSeconds(spawnInterval); // Wait for the next spawn interval.
        }
    }

    // Spawns an ammo orb at a random position within the defined spawn area.
    private void SpawnOrb()
    {
        // Generate a random position within the spawn area.
        Vector3 randomPosition = new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2), // Random X position.
            transform.position.y,
            Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)  // Random Z position.
        );

        // Calculate the spawn position relative to the spawner's position.
        Vector3 spawnPosition = transform.position + randomPosition;

        GameObject newOrb = Instantiate(ammoOrbPrefab, spawnPosition, Quaternion.identity);
        activeOrbs.Add(newOrb);

        if (newOrb.TryGetComponent<AmmoOrb>(out AmmoOrb ammoOrb))
        {
            ammoOrb.OnDestroyCallback = () =>
            {
                activeOrbs.Remove(newOrb);
            };
        }
    }

    // Visualize the spawn area in the editor using a blue wireframe cube.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue; // Set gizmo color to blue.
        Gizmos.DrawWireCube(transform.position, spawnAreaSize); // Draw a wireframe cube representing the spawn area.
    }
}