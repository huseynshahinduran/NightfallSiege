using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script manages the spawning of regular and boss zombies within a defined area.
public class ZombieSpawner : MonoBehaviour
{
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(20, 1, 20); // Size of the area where zombies can spawn.

    [SerializeField] private GameObject zombiePrefab; // Prefab for regular zombies.
    [SerializeField] private GameObject bossZombiePrefab; // Prefab for boss zombies.
    [SerializeField] private LayerMask groundLayer; // Layer mask for identifying valid ground.

    [SerializeField] private float spawnInterval = 1f; // Time interval between spawning regular zombies.
    [SerializeField] private float bossSpawnInterval = 30f; // Time interval between spawning boss zombies.

    [SerializeField] private int maxZombies = 10; // Maximum number of regular zombies allowed at one time.
    [SerializeField] private int maxBossZombies = 2; // Maximum number of boss zombies allowed at one time.

    private List<GameObject> activeZombies = new List<GameObject>(); // List of active regular zombies.
    private List<GameObject> activeBossZombies = new List<GameObject>(); // List of active boss zombies.

    private bool canSpawn = true; // Controls whether zombies can spawn.

    // Called when the script is initialized.
    void Start()
    {
        // Start the coroutines to spawn regular and boss zombies.
        StartCoroutine(SpawnZombies());
        StartCoroutine(SpawnBossZombies());
    }

    // Stops spawning if the spawner is locked.
    void Update()
    {
        if (!canSpawn) return;
    }

    // Locks the spawner, preventing new zombies from spawning.
    public void LockSpawn()
    {
        canSpawn = false;
    }

    // Unlocks the spawner, allowing zombies to spawn again.
    public void UnlockSpawn()
    {
        canSpawn = true;
    }

    // Coroutine to spawn regular zombies.
    IEnumerator SpawnZombies()
    {
        while (canSpawn)
        {
            if (activeZombies.Count < maxZombies) // Check if the limit for regular zombies has been reached.
            {
                Vector3 spawnPosition = GetRandomSpawnPosition(); // Get a random valid spawn position.

                if (spawnPosition != Vector3.zero)
                {
                    GameObject zombie = Instantiate(zombiePrefab, spawnPosition, Quaternion.identity); // Spawn a zombie.
                    activeZombies.Add(zombie); // Add the zombie to the active list.

                    ZombieController zombieController = zombie.GetComponent<ZombieController>();
                    if (zombieController != null)
                    {
                        zombieController.AlignToGround(); // Align the zombie to the ground.
                    }

                    zombie.GetComponent<ZombieController>().onDestroyCallback = () =>
                    {
                        activeZombies.Remove(zombie); // Remove the zombie from the active list when destroyed.
                    };

                    yield return new WaitForSeconds(0.1f); // Brief delay before checking again.
                }
            }

            yield return new WaitForSeconds(spawnInterval); // Wait for the next spawn interval.
        }
    }

    // Coroutine to spawn boss zombies.
    IEnumerator SpawnBossZombies()
    {
        while (canSpawn)
        {
            if (activeBossZombies.Count < maxBossZombies) // Check if the limit for boss zombies has been reached.
            {
                Vector3 spawnPosition = GetRandomSpawnPosition(); // Get a random valid spawn position.

                GameObject bossZombie = Instantiate(bossZombiePrefab, spawnPosition, Quaternion.identity); // Spawn a boss zombie.

                ZombieController zombieController = bossZombie.GetComponent<ZombieController>();
                if (zombieController != null)
                {
                    zombieController.AlignToGround(); // Align the boss zombie to the ground.
                }

                activeBossZombies.Add(bossZombie); // Add the boss zombie to the active list.

                var bossController = bossZombie.GetComponent<ZombieController>();
                if (bossController != null)
                {
                    bossController.health *= 3; // Increase the health of the boss zombie.
                }

                bossZombie.GetComponent<ZombieController>().onDestroyCallback = () =>
                {
                    activeBossZombies.Remove(bossZombie); // Remove the boss zombie from the active list when destroyed.
                };
            }

            yield return new WaitForSeconds(bossSpawnInterval); // Wait for the next boss spawn interval.
        }
    }

    // Returns a random valid spawn position within the defined area.
    Vector3 GetRandomSpawnPosition()
    {
        Vector3 spawnPosition = Vector3.zero;
        bool validPosition = false;
        int maxAttempts = 100; // Maximum attempts to find a valid position.
        int attempts = 0;

        while (!validPosition && attempts < maxAttempts)
        {
            // Generate a random position within the spawn area.
            spawnPosition = new Vector3(
                UnityEngine.Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                transform.position.y + 10f,
                UnityEngine.Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
            );
            spawnPosition += transform.position;

            // Check if the position is valid (on the ground).
            if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground")))
            {
                spawnPosition = hit.point; // Adjust position to the ground level.
                validPosition = true;
            }

            attempts++;
        }

        return spawnPosition;
    }

    // Stops spawning zombies.
    public void StopSpawning()
    {
        canSpawn = false;
    }

    // Visualizes active zombies in the scene using green spheres in the editor.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        foreach (var zombie in activeZombies)
        {
            Gizmos.DrawSphere(zombie.transform.position, 0.1f);
        }
    }
}