using UnityEngine;

// This script controls the volume of an AudioSource component.
// It dynamically adjusts the volume based on whether it is music or sound effects (SFX).
public class AudioSourceController : MonoBehaviour
{
    private AudioSource audioSource; // Reference to the AudioSource component on the GameObject.

    // Flag to determine if this AudioSource is used for music.
    // If false, it is assumed to be for sound effects (SFX).
    [SerializeField] private bool isMusic = false;

    // Called when the script instance is initialized.
    private void Start()
    {
        audioSource = GetComponent<AudioSource>(); // Get the AudioSource component.
        UpdateVolume(); // Set the initial volume based on audio settings.
    }

    // Updates the volume of the AudioSource based on its type (music or SFX).
    public void UpdateVolume()
    {
        // Set the volume based on whether the AudioSource is for music or SFX.
        audioSource.volume = isMusic ? AudioSettingsManager.MusicVolume : AudioSettingsManager.SFXVolume;
    }
}