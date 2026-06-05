using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.Audio;

public class OptionsMenu : MonoBehaviour
{
    [Header("Sliders")]
    public Slider fovSlider;
    public Slider sensitivitySlider;

    [Header("Audio Sliders")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider micSlider;

    [Header("Audio Texts")]
    public TMP_Text masterText;
    public TMP_Text musicText;
    public TMP_Text sfxText;
    public TMP_Text micText;

    [Header("Dropdowns")]
    public TMP_Dropdown graphicsDropdown;
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown fullscreenDropdown;
    public TMP_Dropdown vsyncDropdown;
    public TMP_Dropdown fpsDropdown;

    [Header("Tabs")]
    public Button[] tabButtons;
    public GameObject[] tabPanels;
    public int defaultTab = 0;

    [Header("Tab Anim")]
    public float activeScale = 1.1f;
    public float animDuration = 0.25f;
    public float slideDistance = 80f;

    [Header("Buttons")]
    public Button applyButton;
    public Button resetButton;
    public Button backButton;

    [Header("Menus")]
    public GameObject previousMenu;
    public GameObject menuToHide;

    private InputAction exitAction;
    private Resolution[] resolutions;
    private readonly int[] fpsValues = { 30, 60, 120, 144, 180, 240, -1 };

    float savedFOV, savedSensitivity;
    int savedGraphics, savedResolution, savedFullscreen, savedFPS;
    bool savedVSync;

    float savedMaster, savedMusic, savedSFX, savedMic;

    float pendingFOV, pendingSensitivity;
    int pendingGraphics, pendingResolution, pendingFullscreen, pendingFPS;
    bool pendingVSync;

    float pendingMaster, pendingMusic, pendingSFX, pendingMic;

    #region UNITY

    void OnEnable()
    {
        exitAction = InputSystem.actions.FindAction("Exit");
        if (exitAction != null)
        {
            exitAction.Enable();
            exitAction.performed += OnExit;
        }
    }

    void OnDisable()
    {
        if (exitAction != null)
        {
            exitAction.performed -= OnExit;
            exitAction.Disable();
        }
    }

    void Update() 
    {
        LoadSettings();
    }

    void Start()
    {
        SetupTabs();
        SetupDropdowns();
        LoadSettings();
        SetupListeners();

        applyButton.onClick.AddListener(ApplySettings);
        resetButton.onClick.AddListener(ResetSettings);
        backButton.onClick.AddListener(CloseMenu);

        applyButton.gameObject.SetActive(false);
    }

    #endregion

    #region RESOLUTIONS

    void SetupDropdowns()
    {
        Resolution native = Screen.currentResolution;

        resolutions = Screen.resolutions
            .Where(r => r.width <= native.width && r.height <= native.height)
            .GroupBy(r => $"{r.width}x{r.height}")
            .Select(g => g.First())
            .OrderByDescending(r => r.width * r.height)
            .ToArray();

        resolutionDropdown.ClearOptions();
        var options = resolutions
            .Select(r => new TMP_Dropdown.OptionData($"{r.width} x {r.height}"))
            .ToList();

        resolutionDropdown.AddOptions(options);

        int currentIndex = System.Array.FindIndex(resolutions,
            r => r.width == Screen.width && r.height == Screen.height);

        resolutionDropdown.value = currentIndex >= 0 ? currentIndex : 0;
        resolutionDropdown.RefreshShownValue();

        fullscreenDropdown.ClearOptions();
        fullscreenDropdown.AddOptions(new List<TMP_Dropdown.OptionData>
        {
            new("Fullscreen"),
            new("Borderless"),
            new("Windowed")
        });

        vsyncDropdown.ClearOptions();
        vsyncDropdown.AddOptions(new List<TMP_Dropdown.OptionData>
        {
            new("On"),
            new("Off")
        });

        graphicsDropdown.ClearOptions();
        graphicsDropdown.AddOptions(QualitySettings.names.ToList());

        fpsDropdown.ClearOptions();
        fpsDropdown.AddOptions(
            fpsValues
            .Select(f => f == -1 ? "Unlimited" : f.ToString())
            .ToList()
        );
    }

    void SetScreen(int width, int height)
    {
        FullScreenMode mode = pendingFullscreen switch
        {
            0 => FullScreenMode.FullScreenWindow,
            1 => FullScreenMode.FullScreenWindow,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        Screen.SetResolution(width, height, mode, Screen.currentResolution.refreshRateRatio);
    }

    #endregion

    #region LOAD / SYNC

    void LoadSettings()
    {
        savedFOV = pendingFOV = GameSettings.Instance.FOV;
        savedSensitivity = pendingSensitivity = GameSettings.Instance.Sensitivity;
        savedGraphics = pendingGraphics = GameSettings.Instance.GraphicsQuality;
        savedVSync = pendingVSync = GameSettings.Instance.VSyncEnabled;
        savedFPS = pendingFPS = GameSettings.Instance.FPSCap;

        savedResolution = pendingResolution = resolutionDropdown.value;
        savedFullscreen = pendingFullscreen = fullscreenDropdown.value;

        savedMaster = pendingMaster = GameSettings.Instance.MasterVolume;
        savedMusic = pendingMusic = GameSettings.Instance.MusicVolume;
        savedSFX = pendingSFX = GameSettings.Instance.SFXVolume;
        savedMic = pendingMic = GameSettings.Instance.MicVolume;

        SyncUI();
    }

    void SyncUI()
    {
        fovSlider.value = pendingFOV;
        sensitivitySlider.value = pendingSensitivity;
        graphicsDropdown.value = pendingGraphics;
        vsyncDropdown.value = pendingVSync ? 0 : 1;

        int fpsIndex = System.Array.IndexOf(fpsValues, pendingFPS);
        fpsDropdown.value = fpsIndex >= 0 ? fpsIndex : fpsValues.Length - 1;

        resolutionDropdown.value = pendingResolution;
        fullscreenDropdown.value = pendingFullscreen;

        masterSlider.value = pendingMaster;
        musicSlider.value = pendingMusic;
        sfxSlider.value = pendingSFX;
        micSlider.value = pendingMic;

        UpdateAudioTexts();
        GameSettings.Instance.ApplyAudioSettings();
    }

    #endregion

    #region LISTENERS

    void SetupListeners()
    {
        fovSlider.onValueChanged.AddListener(v => { pendingFOV = v; UpdateApplyButton(); });
        sensitivitySlider.onValueChanged.AddListener(v => { pendingSensitivity = v; UpdateApplyButton(); });
        graphicsDropdown.onValueChanged.AddListener(v => { pendingGraphics = v; UpdateApplyButton(); });
        resolutionDropdown.onValueChanged.AddListener(v => { pendingResolution = v; UpdateApplyButton(); });
        fullscreenDropdown.onValueChanged.AddListener(v => { pendingFullscreen = v; UpdateApplyButton(); });
        vsyncDropdown.onValueChanged.AddListener(v => { pendingVSync = v == 0; UpdateApplyButton(); });
        fpsDropdown.onValueChanged.AddListener(v => { pendingFPS = fpsValues[v]; UpdateApplyButton(); });

        masterSlider.onValueChanged.AddListener(v => { pendingMaster = v; UpdateAudioTexts(); GameSettings.Instance.SetMasterVolume(v); UpdateApplyButton(); });
        musicSlider.onValueChanged.AddListener(v => { pendingMusic = v; UpdateAudioTexts(); GameSettings.Instance.SetMusicVolume(v); UpdateApplyButton(); });
        sfxSlider.onValueChanged.AddListener(v => { pendingSFX = v; UpdateAudioTexts(); GameSettings.Instance.SetSFXVolume(v); UpdateApplyButton(); });
        micSlider.onValueChanged.AddListener(v => { pendingMic = v; UpdateAudioTexts(); GameSettings.Instance.SetMicVolume(v); UpdateApplyButton(); });
    }

    void UpdateAudioTexts()
    {
        masterText.text = Mathf.RoundToInt(pendingMaster * 100).ToString();
        musicText.text = Mathf.RoundToInt(pendingMusic * 100).ToString();
        sfxText.text = Mathf.RoundToInt(pendingSFX * 100).ToString();
        micText.text = Mathf.RoundToInt(pendingMic * 100).ToString();
    }

    void UpdateApplyButton()
    {
        bool changed =
            pendingFOV != savedFOV ||
            pendingSensitivity != savedSensitivity ||
            pendingGraphics != savedGraphics ||
            pendingResolution != savedResolution ||
            pendingFullscreen != savedFullscreen ||
            pendingVSync != savedVSync ||
            pendingFPS != savedFPS;

        applyButton.gameObject.SetActive(changed);
    }

    #endregion

    #region APPLY / RESET

    void ApplySettings()
    {
        GameSettings.Instance.SetFOV(pendingFOV);
        GameSettings.Instance.SetSensitivity(pendingSensitivity);
        GameSettings.Instance.SetGraphicsQuality(pendingGraphics);
        GameSettings.Instance.SetVSync(pendingVSync);
        GameSettings.Instance.SetFPSCap(pendingFPS);

        Resolution res = resolutions[pendingResolution];
        SetScreen(res.width, res.height);

        savedFOV = pendingFOV;
        savedSensitivity = pendingSensitivity;
        savedGraphics = pendingGraphics;
        savedResolution = pendingResolution;
        savedFullscreen = pendingFullscreen;
        savedVSync = pendingVSync;
        savedFPS = pendingFPS;

        savedMaster = pendingMaster;
        savedMusic = pendingMusic;
        savedSFX = pendingSFX;
        savedMic = pendingMic;

        UpdateApplyButton();
    }

    void ResetSettings()
    {
        pendingFOV = 90f;
        pendingSensitivity = 50f;
        pendingGraphics = 3;
        pendingVSync = true;
        pendingFPS = 240;
        pendingFullscreen = 0;
        pendingResolution = 0;

        pendingMaster = 1f;
        pendingMusic = 1f;
        pendingSFX = 1f;
        pendingMic = 1f;

        SyncUI();
        UpdateApplyButton();
    }

    #endregion

    #region TABS

    void SetupTabs()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => OpenTab(index));
        }
        OpenTab(defaultTab);
    }

    public void OpenTab(int index)
    {
        for (int i = 0; i < tabPanels.Length; i++)
            tabPanels[i].SetActive(i == index);

        for (int i = 0; i < tabButtons.Length; i++)
        {
            RectTransform rt = tabButtons[i].GetComponent<RectTransform>();
            rt.localScale = Vector3.one * (i == index ? activeScale : 1f);
        }
    }

    #endregion

    #region EXIT

    private void OnExit(InputAction.CallbackContext ctx) => CloseMenu();

    void CloseMenu()
    {
        if (menuToHide != null) menuToHide.SetActive(false);
        else gameObject.SetActive(false);

        if (previousMenu != null) previousMenu.SetActive(true);
    }

    #endregion
}
