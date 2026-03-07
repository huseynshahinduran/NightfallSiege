using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// This script manages the game's settings menu, including video, audio, and "How to Play" panels.
// It allows the player to configure screen resolution, window mode, quality, and audio volumes,
// and saves these preferences for persistence.
public class Settings : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject videoPanel;     // Reference to the video settings panel.
    [SerializeField] private GameObject audioPanel;     // Reference to the audio settings panel.
    [SerializeField] private GameObject howToPlayPanel; // Reference to the "How to Play" panel.

    [Header("Button Texts")]
    [SerializeField] private TMP_Text videoButtonText;  // Text label for the video button.
    [SerializeField] private TMP_Text audioButtonText;  // Text label for the audio button.
    [SerializeField] private TMP_Text howToPlayText;    // Text label for the "How to Play" button.

    [Header("Video Settings")]
    [SerializeField] private Toggle windowedToggle;         // Toggle for enabling windowed mode.
    [SerializeField] private TMP_Dropdown resolutionDropdown; // Dropdown for selecting screen resolution.
    [SerializeField] private TMP_Dropdown qualityDropdown;  // Dropdown for selecting graphics quality.

    [Header("Audio Settings")]
    [SerializeField] private Slider gameMusicSlider; // Slider to adjust music volume.
    [SerializeField] private Slider sfxSlider;       // Slider to adjust sound effects (SFX) volume.

    private Resolution[] availableResolutions;       // Array to store available screen resolutions.
    private Color defaultButtonTextColor = Color.white; // Default button text color.
    private Color activeButtonTextColor = Color.red;    // Active button text color.

    // Initializes the settings menu and loads previously saved settings.
    void Start()
    {
        ShowVideoPanel(); // Default to showing the video panel.

        // Populate the resolution dropdown with available screen resolutions.
        availableResolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        int currentResolutionIndex = 0;
        var options = new System.Collections.Generic.List<string>();
        for (int i = 0; i < availableResolutions.Length; i++)
        {
            string option = availableResolutions[i].width + " x " + availableResolutions[i].height;
            options.Add(option);

            if (availableResolutions[i].width == Screen.currentResolution.width
                && availableResolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);

        LoadSettings(); // Load saved settings.

        // Add listeners for settings changes.
        resolutionDropdown.onValueChanged.AddListener(ApplyResolution);
        windowedToggle.onValueChanged.AddListener(ApplyWindowed);
        qualityDropdown.onValueChanged.AddListener(ApplyQuality);

        gameMusicSlider.onValueChanged.AddListener(SetGameMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    // Displays the video settings panel.
    public void ShowVideoPanel()
    {
        videoPanel.SetActive(true);
        audioPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        videoButtonText.color = activeButtonTextColor;
        audioButtonText.color = defaultButtonTextColor;
        howToPlayText.color = defaultButtonTextColor;
    }

    // Displays the audio settings panel.
    public void ShowAudioPanel()
    {
        audioPanel.SetActive(true);
        videoPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        audioButtonText.color = activeButtonTextColor;
        videoButtonText.color = defaultButtonTextColor;
        howToPlayText.color = defaultButtonTextColor;
    }

    // Displays the "How to Play" panel.
    public void ShowHowToPlayPanel()
    {
        howToPlayPanel.SetActive(true);
        videoPanel.SetActive(false);
        audioPanel.SetActive(false);

        howToPlayText.color = activeButtonTextColor;
        audioButtonText.color = defaultButtonTextColor;
        videoButtonText.color = defaultButtonTextColor;
    }

    // Applies windowed or fullscreen mode based on toggle state.
    public void ApplyWindowed(bool isWindowed)
    {
        Screen.fullScreen = !isWindowed;
        PlayerPrefs.SetInt("Windowed", isWindowed ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Applies the selected screen resolution.
    public void ApplyResolution(int index)
    {
        Resolution res = availableResolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    // Applies the selected graphics quality.
    public void ApplyQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("QualityLevel", qualityIndex);
        PlayerPrefs.Save();
    }

    // Sets the music volume and updates the AudioManager.
    public void SetGameMusicVolume(float volume)
    {
        AudioSettingsManager.MusicVolume = volume;
        AudioSettingsManager.SaveSettings();
        AudioManager.Instance.UpdateMusicVolume();
    }

    // Sets the sound effects (SFX) volume and updates all active audio sources.
    public void SetSFXVolume(float volume)
    {
        AudioSettingsManager.SFXVolume = volume;
        AudioSettingsManager.SaveSettings();
        UpdateAudioSources();
    }

    // Updates all active audio sources in the scene with the new SFX volume.
    private void UpdateAudioSources()
    {
        AudioSourceController[] allSources = FindObjectsOfType<AudioSourceController>();
        foreach (var source in allSources)
        {
            source.UpdateVolume();
        }
    }

    // Loads previously saved settings for video and audio.
    private void LoadSettings()
    {
        AudioSettingsManager.LoadSettings();

        gameMusicSlider.value = AudioSettingsManager.MusicVolume;
        sfxSlider.value = AudioSettingsManager.SFXVolume;

        bool isWindowed = PlayerPrefs.GetInt("Windowed", Screen.fullScreen ? 1 : 0) == 1;
        Screen.fullScreen = !isWindowed;
        windowedToggle.isOn = isWindowed;

        int resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", availableResolutions.Length - 1);
        resolutionDropdown.value = resolutionIndex;
        resolutionDropdown.RefreshShownValue();
        ApplyResolution(resolutionIndex);

        int qualityIndex = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
        qualityDropdown.value = qualityIndex;
        qualityDropdown.RefreshShownValue();
        ApplyQuality(qualityIndex);
    }

    // Returns to the main menu scene.
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}