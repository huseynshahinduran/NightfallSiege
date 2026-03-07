using TMPro;
using Unity.VisualScripting;
using UnityEngine;

// This script handles the player's firing system, including shooting, reloading, and managing ammo.
public class FireSystem : MonoBehaviour
{
    private Vector3 originalPosition; // Stores the initial position of the camera for recoil reset.
    RaycastHit hit; // Holds information about what the raycast hits.
    AudioSource AudioSource; // The audio source for playing gun-related sounds.

    [SerializeField] private Transform cameraTransform; // Camera for recoil and aiming.
    [SerializeField] private GameObject RayPoint; // Starting point for the raycast (e.g., gun barrel).
    [SerializeField] private ParticleSystem MuzzleFlash; // Visual effect for gunfire.
    [SerializeField] private AudioClip FireSound; // Sound played when firing.
    [SerializeField] private AudioClip ReloadSound; // Sound played when reloading.
    [SerializeField] private TextMeshProUGUI ammoText; // UI element to display ammo count.
    [SerializeField] private Animator animator; // Animator for reload animations.

    [SerializeField] private bool CanFire = true; // Flag to control firing ability.
    private bool canShoot = true; // Tracks if the player can shoot.
    private bool isReloading = false; // Tracks if the weapon is currently reloading.

    float gunTimer; // Timer to enforce firing cooldown.
    [SerializeField] private float gunCooldown = 0.08f; // Time between shots.
    [SerializeField] private float range = 500f; // Maximum range of the gun.
    [SerializeField] private float damage = 25f; // Damage dealt by each shot.

    [SerializeField] private float recoilAmount = 0.1f; // Amount of recoil per shot.
    [SerializeField] private float recoilSpeed = 10f; // Speed of applying recoil.
    [SerializeField] private float returnSpeed = 5f; // Speed of resetting recoil.
    [SerializeField] private float reloadTime = 2f; // Time taken to reload.

    [SerializeField] private int maxAmmoPerClip = 30; // Maximum ammo in a clip.
    [SerializeField] private int totalAmmo = 120; // Total ammo available to the player.
    private int currentAmmo; // Ammo currently loaded in the gun.

    void Start()
    {
        // Initialize audio and camera position, and set the initial ammo.
        AudioSource = GetComponent<AudioSource>();
        originalPosition = cameraTransform.localPosition;

        // Determine starting ammo based on total ammo available.
        if (totalAmmo >= maxAmmoPerClip)
        {
            currentAmmo = maxAmmoPerClip;
            totalAmmo -= maxAmmoPerClip;
        }
        else
        {
            currentAmmo = totalAmmo;
            totalAmmo = 0;
        }

        UpdateAmmoText(); // Update the UI to show initial ammo.
    }

    void Update()
    {
        // Disable shooting while reloading or locked.
        if (!canShoot || isReloading) return;

        UpdateAmmoText(); // Continuously update ammo count on UI.

        // Handle shooting.
        if (Input.GetKey(KeyCode.Mouse0) && CanFire && Time.time > gunTimer)
        {
            if (currentAmmo > 0)
            {
                Fire(); // Perform the shooting action.
                ApplyRecoil(); // Apply recoil effect.

                gunTimer = Time.time + gunCooldown; // Set cooldown timer.
            }
            else
            {
                StartReload(); // Start reloading if out of ammo.
            }
        }

        // Manual reload input.
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmoPerClip && totalAmmo > 0)
        {
            StartReload();
        }

        // Auto-reload when ammo is empty.
        if (currentAmmo <= 0 && totalAmmo > 0)
        {
            StartReload();
        }

        // Gradually reset recoil effect.
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, originalPosition, returnSpeed * Time.deltaTime);
    }

    public void LockShooting()
    {
        canShoot = false;
    }

    public void UnlockShooting()
    {
        canShoot = true;
    }

    void Fire()
    {
        // Play muzzle flash and sound.
        MuzzleFlash.Play();

         if(FireSound != null)
        {
            AudioSource.PlayOneShot(FireSound);
        }

        currentAmmo--; // Decrease current ammo.

        // Perform a raycast to detect hits.
        if (Physics.Raycast(RayPoint.transform.position, RayPoint.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);

            // Check if the hit object is a zombie and apply damage if true.
            ZombieController zombie = hit.transform.GetComponent<ZombieController>();
            if (zombie != null)
            {
                zombie.TakeDamage(damage, hit.point, hit.normal);
            }
        }
    }

    void ApplyRecoil()
    {
        // Add random offset for recoil effect.
        Vector3 recoilOffset = new Vector3(Random.Range(-recoilAmount, recoilAmount), recoilAmount, 0);
        cameraTransform.localPosition += recoilOffset * recoilSpeed * Time.deltaTime;
    }

    void StartReload()
    {
        // Prevent multiple reloads if already in progress.
        if (isReloading || totalAmmo <= 0) return;
        StartCoroutine(Reload());
    }

    private System.Collections.IEnumerator Reload()
    {
        isReloading = true;

        // Trigger reload animation.
        if (animator != null)
        {
            animator.SetBool("isReloading", true);
            animator.SetBool("isReloadingMag", true);
        }

        // Play reload sound.
        if (ReloadSound != null)
        {
            AudioSource.clip = ReloadSound;
            AudioSource.Play();
        }

        yield return new WaitForSeconds(reloadTime); // Wait for reload time.

        // Calculate ammo to reload.
        int ammoToReload = Mathf.Min(maxAmmoPerClip - currentAmmo, totalAmmo);
        currentAmmo += ammoToReload;
        totalAmmo -= ammoToReload;

        // End reload animations.
        if (animator != null)
        {
            animator.SetBool("isReloading", false);
            animator.SetBool("isReloadingMag", false);
        }

        isReloading = false;
    }

    public void UpdateAmmoText()
    {
        // Update ammo UI if available.
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + "/" + totalAmmo;
        }
    }

    public void AddAmmo(int amount)
    {
        // Add ammo to total and update UI.
        totalAmmo += amount;
        UpdateAmmoText();
    }

    public bool IsReloading()
    {
        return isReloading;
    }

    public int GetCurrentAmmo()
    {
        return currentAmmo;
    }

    public int GetTotalAmmo()
    {
        return totalAmmo;
    }
}