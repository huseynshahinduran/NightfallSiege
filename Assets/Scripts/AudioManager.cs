using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance to ensure only one AudioManager exists throughout the game.
    public static AudioManager Instance;

    private AudioSource audioSource; // AudioSource to play background music.
    [SerializeField] private AudioClip mainMusic; // Music clip to be played as the main theme.

    private void Awake()
    {
        // Ensure a single instance of the AudioManager exists.
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Prevent the AudioManager from being destroyed when loading new scenes.
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances of AudioManager.
            return;
        }

        // Add and configure the AudioSource component for playing music.
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true; // Enable looping for continuous background music.
        audioSource.playOnAwake = false; // Prevent audio from playing immediately on Awake.
        audioSource.volume = AudioSettingsManager.MusicVolume; // Set initial volume from the settings manager.

        // Play the main background music if assigned.
        if (mainMusic != null)
        {
            PlayMusic(mainMusic);
        }
    }

    // Function to play a specific music clip.
    public void PlayMusic(AudioClip clip)
    {
        // If music is already playing, don't restart it.
        if (audioSource.isPlaying) return;

        audioSource.clip = clip; // Assign the music clip.
        audioSource.Play(); // Start playing the music.
    }

    // Function to update the music volume based on settings changes.
    public void UpdateMusicVolume()
    {
        audioSource.volume = AudioSettingsManager.MusicVolume; // Apply the updated volume setting.
    }
}