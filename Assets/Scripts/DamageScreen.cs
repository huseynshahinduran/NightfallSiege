using UnityEngine;
using UnityEngine.UI;

// This script handles the visual effect for showing damage on the screen, 
// such as a blood overlay that fades away over time.
public class DamageScreen : MonoBehaviour
{
    [SerializeField] private Image bloodImage; // UI image used to represent the blood effect on the screen.
    private Color bloodColor = new Color(1f, 0f, 0f, 0.5f); // The initial color of the blood effect (red with 50% opacity).

    [SerializeField] private float fadeSpeed = 2f; // Speed at which the blood effect fades away.

    private bool isTakingDamage = false; // Flag to indicate if the player is currently taking damage.

    // Called once per frame to update the blood effect on the screen.
    private void Update()
    {
        if (isTakingDamage)
        {
            // If the player is taking damage, set the blood overlay to the defined blood color.
            bloodImage.color = bloodColor;
            isTakingDamage = false; // Reset the flag after applying the effect.
        }
        else
        {
            // Gradually fade the blood effect towards being fully transparent.
            bloodImage.color = Color.Lerp(bloodImage.color, Color.clear, fadeSpeed * Time.deltaTime);
        }
    }

    // Triggers the damage effect by setting the blood overlay color and activating the effect.
    public void TriggerDamageEffect()
    {
        isTakingDamage = true; // Set the flag to indicate damage is being taken.

        if (bloodImage != null)
        {
            // Ensure the blood overlay color is reset to 50% opacity when damage occurs.
            bloodImage.color = new Color(bloodImage.color.r, bloodImage.color.g, bloodImage.color.b, 0.5f);
        }
    }
}