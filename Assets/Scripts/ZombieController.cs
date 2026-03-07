using System;
using System.Collections;
using UnityEngine;

// This script manages the behavior of a zombie, including movement, attacking, taking damage, and death.
public class ZombieController : MonoBehaviour
{
    [SerializeField] private Transform player; // Reference to the player's transform for chasing and attacking.
    public Action onDestroyCallback; // Callback invoked when the zombie is destroyed.
    private Vector3 randomOffset; // Random offset to add variability to the zombie's movement.

    [SerializeField] private GameObject bloodEffectPrefab; // Prefab for the blood effect when the zombie is hit.
    private Animator animator; // Animator for controlling zombie animations.
    [SerializeField] private AudioSource audioSource; // Audio source for zombie sounds.
    [SerializeField] private AudioClip walkingSound; // Sound played while the zombie is walking.
    [SerializeField] private AudioClip voice; // Occasional voice sound made by the zombie.
    [SerializeField] private AudioClip attackingSound; // Sound played when the zombie attacks.

    private Rigidbody rb; // Rigidbody component for physics interaction.

    [SerializeField] private float speed = 2f; // Movement speed of the zombie.
    [SerializeField] private float attackDistance = 1.5f; // Distance within which the zombie can attack the player.
    [SerializeField] private float damage = 10f; // Damage dealt to the player when attacked.
    public float health = 100f; // Zombie's current health.
    [SerializeField] private float stoppingDistance = 1.5f; // Distance to stop when reaching the player.
    [SerializeField] private float attackCooldown = 1f; // Cooldown duration between consecutive attacks.

    private bool isAttacking = false; // Tracks if the zombie is currently attacking.
    private bool isGameOver = false; // Tracks if the game is over, disabling zombie behavior.
    private bool isDead = false;

    // Called when the zombie is initialized.
    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Initialize Rigidbody component.
        player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player in the scene.
        animator = GetComponent<Animator>(); // Initialize the Animator component.
        audioSource = GetComponent<AudioSource>(); // Initialize the AudioSource component.

        // Generate a random offset to create movement variability.
        randomOffset = new Vector3(
            UnityEngine.Random.Range(-stoppingDistance, stoppingDistance),
            0,
            UnityEngine.Random.Range(-stoppingDistance, stoppingDistance)
        );

        AlignToGround(); // Adjust the zombie's position to align with the ground.

        if (!audioSource.isPlaying && voice != null)
        {
            audioSource.clip = voice;
            audioSource.loop = false;
            audioSource.Play();
        }
    }

    // Called once per frame to update the zombie's behavior.
    void Update()
    {
        if (isGameOver || isDead || player == null) return; // Stop behavior if the game is over or the player is null.

        float distanceToPlayer = Vector3.Distance(transform.position, player.position); // Calculate distance to the player.
        Vector3 targetPosition = player.position + randomOffset; // Add variability to the target position.

        if (distanceToPlayer > attackDistance)
        {
            MoveTowards(targetPosition); // Move toward the player.
        }
        else if (!isAttacking)
        {
            StartCoroutine(AttackPlayer()); // Begin the attack process.
        }
    }

    // Moves the zombie toward the specified target position.
    void MoveTowards(Vector3 targetPosition)
    {
        targetPosition.y = transform.position.y; // Maintain the zombie's current height.
        Vector3 direction = (targetPosition - transform.position).normalized;

        // Adjust the position using physics raycasting to ensure ground alignment.
        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground")))
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z)); // Face the player.
            animator.SetBool("isWalking", true);

            if (!audioSource.isPlaying && walkingSound != null)
            {
                audioSource.clip = walkingSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }

    // Handles the attack behavior.
    IEnumerator AttackPlayer()
    {
        if (isAttacking || isDead) yield break;

        isAttacking = true;
        animator.SetBool("isAttacking", true);

        if (attackingSound != null)
        {
            audioSource.PlayOneShot(attackingSound);
        }

        yield return new WaitForSeconds(attackCooldown / 2f);

        if (Vector3.Distance(transform.position, player.position) <= attackDistance)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage); // Deal damage to the player.
            }
        }

        yield return new WaitForSeconds(attackCooldown / 2f);
        isAttacking = false;
        animator.SetBool("isAttacking", false);
    }

    // Reduces the zombie's health and handles death if necessary.
    public void TakeDamage(float damageAmount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if(isDead) return;

        health -= damageAmount;
        SpawnBloodEffect(hitPoint, hitNormal);

        if (health <= 0)
        {
            Die();
        }
    }

    // Handles the zombie's death behavior.
    void Die()
    {
        if (isDead) return;
        isDead = true;

        isGameOver = true;
        animator.SetTrigger("isDead");

        // Notify the GameManager of the kill type.
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            if (gameObject.CompareTag("BossZombie"))
                gameManager.IncrementBossKill();
            else
                gameManager.IncrementZombieKill();
        }

        onDestroyCallback?.Invoke(); // Trigger any additional cleanup.
        Destroy(gameObject, 2f);
    }

    // Spawns a blood effect at the hit location.
    private void SpawnBloodEffect(Vector3 position, Vector3 normal)
    {
        if (bloodEffectPrefab != null)
        {
            GameObject bloodEffect = Instantiate(bloodEffectPrefab, position, Quaternion.LookRotation(normal));
            Destroy(bloodEffect, 0.2f);
        }
    }

    // Stops all zombie behavior, typically used when the game ends.
    public void StopZombie()
    {
        isGameOver = true;
        animator.SetBool("isWalking", false);
        animator.SetBool("isAttacking", false);

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    // Aligns the zombie to the ground to avoid floating.
    public void AlignToGround()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground")))
        {
            transform.position = hit.point; // Adjust position to align with the ground.
        }
    }
}