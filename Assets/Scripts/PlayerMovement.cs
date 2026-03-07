using UnityEngine;

// This script handles the player's movement, including walking, running, jumping, crouching, and playing corresponding animations and sounds.
public class PlayerMovement : MonoBehaviour
{
    Vector3 move, velocity, jumpDirection; // Vectors for movement, velocity, and jump direction.

    [SerializeField] private CharacterController controller; // CharacterController component for managing movement.
    [SerializeField] private Transform groundCheck; // Transform used to check if the player is grounded.
    [SerializeField] private LayerMask groundMask; // Layer mask to identify what is considered "ground."
    [SerializeField] private GameObject model; // Player's model for animations.
    private Animator animator; // Animator for managing animations.
    private FireSystem fireSystem; // Reference to the FireSystem to prevent movement while reloading.
    private AudioSource audioSource; // Audio source for playing movement-related sounds.
    [SerializeField] private AudioClip walkingSound; // Sound played while walking.
    [SerializeField] private AudioClip runningSound; // Sound played while running.
    [SerializeField] private AudioClip jumpingSound; // Sound played when jumping.

    [SerializeField] private float speed = 3f; // Walking speed.
    [SerializeField] private float runSpeed = 6f; // Running speed.
    [SerializeField] private float jumpForce = 5f; // Jump force applied to the player.
    [SerializeField] private float gravity = -15f; // Gravity applied to the player.
    [SerializeField] private float groundDistance = 0.4f; // Distance to check for ground.
    [SerializeField] private float crouchHeight = 1f; // Height of the player when crouching.
    private float x, z; // Horizontal and vertical movement inputs.
    private float originalHeight; // Original height of the CharacterController.

    [SerializeField] private bool isGrounded; // Flag indicating whether the player is on the ground.
    private bool canMove = true; // Flag indicating whether the player can move.

    // Called when the script is initialized.
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = model.GetComponent<Animator>();
        fireSystem = GetComponent<FireSystem>();

        originalHeight = controller.height; // Store the original height for crouching.

        // Initialize the audio source if not already assigned.
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        UpdateVolume();
    }

    // Called every frame to update player movement and actions.
    void Update()
    {
        // Prevent movement if locked or while reloading.
        if (!canMove || (fireSystem != null && fireSystem.IsReloading())) return;

        Movement(); // Handle movement.
        HandleCrouch(); // Handle crouching.
    }

    // Locks the player's movement and unlocks the cursor.
    public void LockMovement()
    {
        canMove = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Unlocks the player's movement and locks the cursor to the screen.
    public void UnlockMovement()
    {
        canMove = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Handles player movement, running, jumping, and animations.
    public void Movement()
    {
        // Check if the player is grounded using a sphere cast.
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // Get input for horizontal and vertical movement.
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        float currentSpeed = speed; // Set default speed to walking speed.

        // Handle running.
        if (Input.GetKey(KeyCode.LeftShift) && isGrounded)
        {
            currentSpeed = runSpeed; // Switch to running speed.
            PlaySound(runningSound); // Play running sound.
        }
        else if (isGrounded && move.magnitude > 0)
        {
            PlaySound(walkingSound); // Play walking sound.
        }

        // Handle ground-based movement.
        if (isGrounded)
        {
            move = transform.right * x + transform.forward * z; // Calculate movement direction.

            if (move.magnitude > 0)
            {
                jumpDirection = move.normalized * currentSpeed; // Set jump direction for momentum.
                animator.SetBool("isIdle", false); // Play walking animation.
                animator.SetBool("isWalking", true);
            }
            else
            {
                jumpDirection = Vector3.zero; // Stop directional momentum.
                animator.SetBool("isIdle", true); // Play idle animation.
                animator.SetBool("isWalking", false);
                audioSource.Stop(); // Stop movement sounds.
            }
        }

        // Move the player based on input and speed.
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Apply gravity to the player's velocity.
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Handle air momentum while not grounded.
        if (!isGrounded)
        {
            controller.Move(jumpDirection * Time.deltaTime);
            jumpDirection *= 0.98f; // Gradually reduce air momentum.
        }

        // Handle jumping.
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = jumpForce; // Apply upward force for jumping.
            PlaySound(jumpingSound); // Play jumping sound.
        }

        // Apply additional gravity when falling.
        if (!isGrounded && velocity.y < 0)
        {
            velocity.y += gravity * 2f * Time.deltaTime;
        }
    }

    // Handles crouching by adjusting the height of the CharacterController.
    private void HandleCrouch()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            controller.height = Mathf.Lerp(controller.height, crouchHeight, Time.deltaTime * 10); // Smoothly transition to crouch height.
        }
        else
        {
            controller.height = Mathf.Lerp(controller.height, originalHeight, Time.deltaTime * 10); // Smoothly transition back to original height.
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource.clip != clip || !audioSource.isPlaying)
        {
            audioSource.clip = clip;
            audioSource.volume = AudioSettingsManager.SFXVolume;
            audioSource.Play();
        }
    }

    public void UpdateVolume()
    {
        audioSource.volume = AudioSettingsManager.SFXVolume;
    }
}