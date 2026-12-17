using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// In-game Clockpunk Pause Menu & Quick Settings overlay for Time Knight.
/// Opens/closes on ESC, freezes Time.timeScale cleanly, and shares audio/fullscreen
/// PlayerPrefs keys with MainMenuController.
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    private const string MasterVolumeKey = "Settings_MasterVolume";
    private const string MusicVolumeKey = "Settings_MusicVolume";
    private const string SfxVolumeKey = "Settings_SfxVolume";
    private const string FullscreenKey = "Settings_Fullscreen";

    [Header("Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float exitFadeDuration = 0.45f;

    [Header("Root & Panels")]
    [SerializeField] private GameObject pauseOverlayRoot;
    [SerializeField] private GameObject pauseMainPanel;
    [SerializeField] private GameObject pauseSettingsPanel;

    [Header("Status Summary")]
    [SerializeField] private TMP_Text pauseStatusSummaryText;

    [Header("Pause Main Buttons")]
    [SerializeField] private UnityEngine.UI.Button resumeButton;
    [SerializeField] private UnityEngine.UI.Button settingsButton;
    [SerializeField] private UnityEngine.UI.Button mainMenuButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;

    [Header("Pause Settings Controls")]
    [SerializeField] private UnityEngine.UI.Slider masterVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeValueText;
    [SerializeField] private UnityEngine.UI.Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeValueText;
    [SerializeField] private UnityEngine.UI.Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeValueText;
    [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;
    [SerializeField] private TMP_Text fullscreenValueText;
    [SerializeField] private UnityEngine.UI.Button settingsBackButton;

    [Header("Audio Hooks (Optional)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip pauseToggleClip;

    private bool isPaused;
    private bool isLeavingScene;

    public static PauseMenuController Instance { get; private set; }
    public bool IsPaused => isPaused;

    private void Awake()
    {
        Instance = this;
        BindEvents();
        LoadSettings();
        SetPaused(false, playSound: false);
    }

    private void OnDestroy()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
        }
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (isLeavingScene) return;
        if (StoryCutsceneController.IsAnyPlaying || StoryCutsceneController.WasSkippedByEscapeThisFrame) return;
        if (EndingController.IsAnyShowing) return;
        if (DeathScreenUIController.IsAnyOpen) return;
        if (InventoryUIController.IsAnyOpen || InventoryUIController.WasClosedByEscapeThisFrame) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused && pauseSettingsPanel != null && pauseSettingsPanel.activeSelf)
            {
                ShowPauseMain();
                PlayClip(buttonClickClip);
            }
            else
            {
                SetPaused(!isPaused, playSound: true);
            }
        }
    }

    private void BindEvents()
    {
        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(OnSettingsBackClicked);

        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
    }

    public void SetPaused(bool paused, bool playSound = true)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;

        if (pauseOverlayRoot != null) pauseOverlayRoot.SetActive(paused);

        if (paused)
        {
            LoadSettings();
            RefreshStatusSummary();
            ShowPauseMain();
        }

        if (playSound) PlayClip(pauseToggleClip);
    }

    public void ShowPauseMain()
    {
        if (pauseMainPanel != null) pauseMainPanel.SetActive(true);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);

        if (EventSystem.current != null && resumeButton != null)
        {
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }
    }

    public void ShowPauseSettings()
    {
        if (pauseMainPanel != null) pauseMainPanel.SetActive(false);
        if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(true);

        if (EventSystem.current != null && settingsBackButton != null)
        {
            EventSystem.current.SetSelectedGameObject(settingsBackButton.gameObject);
        }
    }

    private void RefreshStatusSummary()
    {
        if (pauseStatusSummaryText == null) return;
        string k1 = SlumWorldState.HasKey1 ? "Đã có" : "Chưa có";
        string k2 = SlumWorldState.HasKey2 ? "Đã có" : "Chưa có";
        pauseStatusSummaryText.text = $"LV.{SlumWorldState.PlayerLevel}  ·  Mảnh thời gian: {SlumWorldState.TimeShards}  ·  Key 1: {k1}  ·  Key 2: {k2}";
    }

    private void LoadSettings()
    {
        float master = PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f);
        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfx = PlayerPrefs.GetFloat(SfxVolumeKey, 0.9f);
        bool isFullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(master);
        if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(music);
        if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(sfx);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);

        AudioListener.volume = master;
        UpdateVolumeText(masterVolumeValueText, master);
        UpdateVolumeText(musicVolumeValueText, music);
        UpdateVolumeText(sfxVolumeValueText, sfx);
        UpdateFullscreenText(isFullscreen);
    }

    private void OnResumeClicked()
    {
        PlayClip(buttonClickClip);
        SetPaused(false, playSound: false);
    }

    private void OnSettingsClicked()
    {
        PlayClip(buttonClickClip);
        ShowPauseSettings();
    }

    private void OnSettingsBackClicked()
    {
        PlayClip(buttonClickClip);
        PlayerPrefs.Save();
        ShowPauseMain();
    }

    private void OnMainMenuClicked()
    {
        if (isLeavingScene) return;
        isLeavingScene = true;
        PlayClip(buttonClickClip);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        isPaused = false;
        SceneFader.Instance.FadeToScene(mainMenuSceneName, exitFadeDuration);
    }

    private void OnQuitClicked()
    {
        PlayClip(buttonClickClip);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnMasterVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
        UpdateVolumeText(masterVolumeValueText, value);
    }

    private void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        UpdateVolumeText(musicVolumeValueText, value);
    }

    private void OnSfxVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        UpdateVolumeText(sfxVolumeValueText, value);
    }

    private void OnFullscreenChanged(bool isFullscreen)
    {
        PlayClip(buttonClickClip);
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        UpdateFullscreenText(isFullscreen);
    }

    private void UpdateFullscreenText(bool isFullscreen)
    {
        if (fullscreenValueText == null) return;
        fullscreenValueText.text = isFullscreen ? "Bật" : "Tắt";
        fullscreenValueText.color = isFullscreen ? TimeKnightUITheme.BrassGold : TimeKnightUITheme.TextSecondary;
    }

    private static void UpdateVolumeText(TMP_Text label, float value)
    {
        if (label != null) label.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }

    private void PlayClip(AudioClip clip)
    {
        if (buttonClickClip == null) buttonClickClip = SFXManager.GetClip("sfx_ui_click");
        if (pauseToggleClip == null) pauseToggleClip = SFXManager.GetClip("sfx_ui_toggle");
        AudioClip resolved = clip != null ? clip : buttonClickClip;
        if (resolved == null) return;
        if (uiAudioSource != null) uiAudioSource.PlayOneShot(resolved, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(resolved);
    }
}
