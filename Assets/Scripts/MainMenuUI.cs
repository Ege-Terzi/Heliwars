using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI")]
    public Toggle toggleRotorSound; // Toggle for enabling/disabling rotor sound
    public Toggle toggleRocketSound; // Toggle for enabling/disabling rocket sound

    [Header("Play Input Button (Keyboard <-> Mobile)")]
    public Button buttonPlayInput;   // PlayInput button
    public Image playInputImage;     // Image component of the button (usually on the same object)
    public Sprite spriteKeyboard;    // Image 1 (Keyboard)
    public Sprite spriteMobile;      // Image 2 (Mobile)

    [Header("Scenes")]
    public string sceneGameLocal = "GameLocal"; // Scene name for PvE/local game
    public string sceneGameLocal2P = "GameLocal2P"; // Scene name for local 2 player game
    public string sceneGameOnline = "GameOnline"; // Scene name for online game

    // PlayerPrefs keys
    const string K_RotorSound = "opt_rotor_sound"; // Saved preference key for rotor sound
    const string K_RocketSound = "opt_rocket_sound"; // Saved preference key for rocket sound
    const string K_ControlScheme = "opt_control_scheme"; // 0=Keyboard, 1=Mobile
    const string K_GameMode = "opt_game_mode";           // 0=PvE, 1=Local2P, 2=Online

    // Runtime state
    int controlScheme; // 0=Keyboard, 1=Mobile

    void Start()
    {
        // Set default values if they do not exist yet
        if (!PlayerPrefs.HasKey(K_RotorSound)) PlayerPrefs.SetInt(K_RotorSound, 1);
        if (!PlayerPrefs.HasKey(K_RocketSound)) PlayerPrefs.SetInt(K_RocketSound, 1);

        // If the control scheme is explicitly set in preferences, use it.
        // Otherwise choose a sensible default based on platform:
        // mobile -> Mobile, otherwise -> Keyboard.
        if (!PlayerPrefs.HasKey(K_ControlScheme))
        {
            int defaultScheme = (Application.isMobilePlatform) ? 1 : 0; // 1=Mobile, 0=Keyboard
            PlayerPrefs.SetInt(K_ControlScheme, defaultScheme);
        }

        // Load preferences into the UI
        if (toggleRotorSound) toggleRotorSound.isOn = PlayerPrefs.GetInt(K_RotorSound, 1) == 1;
        if (toggleRocketSound) toggleRocketSound.isOn = PlayerPrefs.GetInt(K_RocketSound, 1) == 1;

        // Load current control scheme and update button visual
        controlScheme = PlayerPrefs.GetInt(K_ControlScheme, 0);
        ApplyControlSchemeVisual(controlScheme);

        // Bind UI events
        if (toggleRotorSound) toggleRotorSound.onValueChanged.AddListener(OnRotorToggle);
        if (toggleRocketSound) toggleRocketSound.onValueChanged.AddListener(OnRocketToggle);

        if (buttonPlayInput) buttonPlayInput.onClick.AddListener(ToggleControlScheme);
    }

    void OnDestroy()
    {
        // Remove listeners to prevent duplicate subscriptions or leaks
        if (toggleRotorSound) toggleRotorSound.onValueChanged.RemoveListener(OnRotorToggle);
        if (toggleRocketSound) toggleRocketSound.onValueChanged.RemoveListener(OnRocketToggle);

        if (buttonPlayInput) buttonPlayInput.onClick.RemoveListener(ToggleControlScheme);
    }

    void OnRotorToggle(bool on)
    {
        // Save rotor sound preference
        PlayerPrefs.SetInt(K_RotorSound, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    void OnRocketToggle(bool on)
    {
        // Save rocket sound preference
        PlayerPrefs.SetInt(K_RocketSound, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    // PlayInput button click: Keyboard <-> Mobile
    void ToggleControlScheme()
    {
        // Toggle between keyboard and mobile control schemes
        controlScheme = (controlScheme == 0) ? 1 : 0;
        PlayerPrefs.SetInt(K_ControlScheme, controlScheme);
        PlayerPrefs.Save();

        // Update the button image after changing the scheme
        ApplyControlSchemeVisual(controlScheme);
    }

    void ApplyControlSchemeVisual(int scheme)
    {
        // Do nothing if the button image is not assigned
        if (!playInputImage) return;

        // 0=Keyboard, 1=Mobile
        if (scheme == 0)
        {
            // Show keyboard sprite
            if (spriteKeyboard) playInputImage.sprite = spriteKeyboard;
        }
        else
        {
            // Show mobile sprite
            if (spriteMobile) playInputImage.sprite = spriteMobile;
        }
    }

    // --- Mode buttons ---
    public void PlayPvE()
    {
        // Save selected game mode and load PvE scene
        PlayerPrefs.SetInt(K_GameMode, 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(sceneGameLocal);
    }

    public void PlayLocal2P()
    {
        // Save selected game mode and load local 2 player scene
        PlayerPrefs.SetInt(K_GameMode, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(sceneGameLocal2P);
    }

    public void PlayOnline2P()
    {
        // Save selected game mode and load online scene
        PlayerPrefs.SetInt(K_GameMode, 2);
        PlayerPrefs.Save();
        SceneManager.LoadScene(sceneGameOnline);
    }

    public void QuitGame()
    {
        // Quit the application
        Application.Quit();
    }

    // If you want other scripts to read it easily:
    public static bool IsMobileControls()
    {
        // Returns true if the saved control scheme is mobile
        return PlayerPrefs.GetInt(K_ControlScheme, 0) == 1;
    }
}