using UnityEngine;

// Static class to manage audio settings, such as music and SFX volumes.
// It provides functionality to load and save settings using Unity's PlayerPrefs.
public static class AudioSettingsManager
{
    // Property to store and retrieve the background music volume.
    // Default volume is set to 0.03f.
    public static float MusicVolume { get; set; } = 0.03f;

    // Property to store and retrieve the sound effects (SFX) volume.
    // Default volume is set to 0.1f.
    public static float SFXVolume { get; set; } = 0.1f;

    // Saves the current audio settings (MusicVolume and SFXVolume) to PlayerPrefs.
    public static void SaveSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume); // Save music volume.
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume);     // Save SFX volume.
        PlayerPrefs.Save(); // Ensure all changes are saved persistently.
    }

    // Loads the audio settings (MusicVolume and SFXVolume) from PlayerPrefs.
    // If no settings are found, default values are used.
    public static void LoadSettings()
    {
        // Load music volume from PlayerPrefs, or default to 0.03f if not set.
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.03f);

        // Load SFX volume from PlayerPrefs, or default to 0.1f if not set.
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 0.1f);
    }
}