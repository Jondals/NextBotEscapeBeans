using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;

    [Header("Audio")]
    public AudioMixer mixer;

    #region Gameplay
    public float FOV { get; private set; } = 60f;
    public float Sensitivity { get; private set; } = 1f;
    #endregion

    #region Player
    public Color PlayerColor { get; private set; } = Color.white;
    public string PlayerName { get; private set; } = "Player";
    #endregion

    #region Graphics
    public int GraphicsQuality { get; private set; } = 2;
    public bool VSyncEnabled { get; private set; } = true;
    public int FPSCap { get; private set; } = 240;
    #endregion

    #region Audio
    public float MasterVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 1f;
    public float SFXVolume { get; private set; } = 1f;
    public float MicVolume { get; private set; } = 1f;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
        ApplyGraphicsSettings();
        ApplyAudioSettings();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAudioSettings();
    }
    #endregion

    #region Load
    void LoadSettings()
    {
        // Gameplay
        FOV = PlayerPrefs.GetFloat("FOV", 60f);
        Sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1f);

        // Graphics
        GraphicsQuality = PlayerPrefs.GetInt("GraphicsQuality", 2);
        VSyncEnabled = PlayerPrefs.GetInt("VSync", 1) == 1;
        FPSCap = PlayerPrefs.GetInt("FPS", 240);

        // Player
        if (PlayerPrefs.HasKey("PlayerColorR"))
        {
            PlayerColor = new Color(
                PlayerPrefs.GetFloat("PlayerColorR"),
                PlayerPrefs.GetFloat("PlayerColorG"),
                PlayerPrefs.GetFloat("PlayerColorB")
            );
        }

        PlayerName = PlayerPrefs.GetString("PlayerName", "Player");

        // Audio
        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        MicVolume = PlayerPrefs.GetFloat("MicVolume", 1f);
    }
    #endregion

    #region Apply
    public void ApplyGraphicsSettings()
    {
        QualitySettings.SetQualityLevel(GraphicsQuality);
        QualitySettings.vSyncCount = VSyncEnabled ? 1 : 0;
        Application.targetFrameRate = VSyncEnabled ? -1 : FPSCap;
    }

    public void ApplyAudioSettings()
    {
        if (mixer == null) return;

        mixer.SetFloat("Master", LinearToDecibel(MasterVolume));
        mixer.SetFloat("Music", LinearToDecibel(MusicVolume));
        mixer.SetFloat("SFX", LinearToDecibel(SFXVolume));
        mixer.SetFloat("VoiceChat", LinearToDecibel(MicVolume));
    }
    #endregion

    #region Setters
    public void SetFOV(float value)
    {
        FOV = value;
        PlayerPrefs.SetFloat("FOV", value);
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = value;
        PlayerPrefs.SetFloat("Sensitivity", value);
    }

    public void SetGraphicsQuality(int value)
    {
        GraphicsQuality = value;
        QualitySettings.SetQualityLevel(value);
        PlayerPrefs.SetInt("GraphicsQuality", value);
    }

    public void SetVSync(bool enabled)
    {
        VSyncEnabled = enabled;
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        PlayerPrefs.SetInt("VSync", enabled ? 1 : 0);
        Application.targetFrameRate = enabled ? -1 : FPSCap;
    }

    public void SetFPSCap(int fps)
    {
        FPSCap = fps;
        PlayerPrefs.SetInt("FPS", fps);

        if (!VSyncEnabled)
            Application.targetFrameRate = fps;
    }

    public void SetPlayerColor(Color c)
    {
        PlayerColor = c;
        PlayerPrefs.SetFloat("PlayerColorR", c.r);
        PlayerPrefs.SetFloat("PlayerColorG", c.g);
        PlayerPrefs.SetFloat("PlayerColorB", c.b);
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
        PlayerPrefs.SetString("PlayerName", name);
    }

    // Audio
    public void SetMasterVolume(float value)
    {
        MasterVolume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        ApplyAudioSettings();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        ApplyAudioSettings();
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
        ApplyAudioSettings();
    }

    public void SetMicVolume(float value)
    {
        MicVolume = value;
        PlayerPrefs.SetFloat("MicVolume", value);
        ApplyAudioSettings();
    }
    #endregion

    #region Helpers
    float LinearToDecibel(float linear)
    {
        return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
    }
    #endregion
}
