using UnityEngine;

// This script handles camera control for a first-person or third-person perspective,
// allowing the player to look around and control the camera's rotation using mouse input.
public class CameraControl : MonoBehaviour
{
    [SerializeField] private Transform body; // Reference to the player's body transform for horizontal rotation.
    [SerializeField] private Transform visible; // Optional reference for a visible part of the character to rotate with the camera.

    [SerializeField] private float sens = 100f; // Sensitivity for mouse movement.
    private float mouseX, mouseY; // Mouse input values.
    private float xRotation; // Current vertical rotation of the camera.

    private bool isLoced = false; // Flag to lock or unlock camera movement.

    // Called once when the script is initialized.
    void Start()
    {
        // Lock the cursor to the game window and hide it for better control.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Called once per frame to update camera and body rotation based on mouse input.
    void Update()
    {
        // If the camera is locked, exit the function to disable movement.
        if (isLoced) return;

        // Get mouse input for horizontal and vertical movement.
        mouseX = Input.GetAxis("Mouse X") * sens * Time.deltaTime;
        mouseY = Input.GetAxis("Mouse Y") * sens * Time.deltaTime;

        // Adjust vertical rotation and clamp it to prevent over-rotation.
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Apply vertical rotation to the camera.
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate the player's body horizontally.
        body.Rotate(Vector3.up * mouseX);

        // Optionally rotate the visible part of the character.
        if (visible != null)
        {
            visible.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }

    // Locks the camera, disabling movement.
    public void LockCamera()
    {
        isLoced = true;
    }

    // Unlocks the camera, enabling movement.
    public void UnlockCamera()
    {
        isLoced = false;
    }
}