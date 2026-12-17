using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{
    private const string MasterVolumeKey = "Settings_MasterVolume";
    private const string MusicVolumeKey = "Settings_MusicVolume";
    private const string SfxVolumeKey = "Settings_SfxVolume";
    private const string FullscreenKey = "Settings_Fullscreen";
    private const string ResolutionIndexKey = "Settings_ResolutionIndex";

    [Header("Chuyển Scene")]
    [SerializeField] private string firstLevelSceneName = "Slum_Room_01";
    [SerializeField] private float startFadeDuration = 0.5f;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Nút Menu chính")]
    [SerializeField] private UnityEngine.UI.Button startButton;
    [SerializeField] private UnityEngine.UI.Button settingsButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;

    [Header("Tuỳ chỉnh (Settings)")]
    [SerializeField] private UnityEngine.UI.Slider masterVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeValueText;
    [SerializeField] private UnityEngine.UI.Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeValueText;
    [SerializeField] private UnityEngine.UI.Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeValueText;
    [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;
    [SerializeField] private TMP_Text fullscreenValueText;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private UnityEngine.UI.Button resetSettingsButton;
    [SerializeField] private UnityEngine.UI.Button backButton;

    [Header("Âm thanh UI (Tuỳ chọn)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip buttonClickClip;

    private readonly List<Vector2Int> availableResolutions = new List<Vector2Int>();
    private bool isStartingGame;

    void Awake()
    {
        PopulateResolutions();
        BindEvents();
        LoadSettings();
        ShowMainMenu();
    }

    private void BindEvents()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (resetSettingsButton != null)
            resetSettingsButton.onClick.AddListener(OnResetSettingsClicked);

        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);

        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);

        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
    }

    private void PopulateResolutions()
    {
        availableResolutions.Clear();

        Vector2Int[] presets =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080),
            new Vector2Int(2560, 1440)
        };

        foreach (Vector2Int preset in presets)
        {
            availableResolutions.Add(preset);
        }

        if (resolutionDropdown == null) return;

        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>(availableResolutions.Count);
        foreach (Vector2Int res in availableResolutions)
        {
            options.Add($"{res.x} × {res.y}");
        }
        resolutionDropdown.AddOptions(options);
    }

    private void LoadSettings()
    {
        float master = PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f);
        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfx = PlayerPrefs.GetFloat(SfxVolumeKey, 0.9f);
        bool isFullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        int defaultResIndex = Mathf.Clamp(2, 0, Mathf.Max(0, availableResolutions.Count - 1));
        int resIndex = Mathf.Clamp(PlayerPrefs.GetInt(ResolutionIndexKey, defaultResIndex), 0, Mathf.Max(0, availableResolutions.Count - 1));

        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(master);
        if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(music);
        if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(sfx);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);
        if (resolutionDropdown != null) resolutionDropdown.SetValueWithoutNotify(resIndex);

        AudioListener.volume = master;
        UpdateVolumeText(masterVolumeValueText, master);
        UpdateVolumeText(musicVolumeValueText, music);
        UpdateVolumeText(sfxVolumeValueText, sfx);
        UpdateFullscreenText(isFullscreen);
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (EventSystem.current != null && startButton != null)
        {
            EventSystem.current.SetSelectedGameObject(startButton.gameObject);
        }
    }

    public void ShowSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);

        if (EventSystem.current != null && backButton != null)
        {
            EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }
    }

    private GameObject saveSlotsOverlay;

    public void OnStartClicked()
    {
        if (isStartingGame) return;
        PlayClickSound();
        ShowSaveSlotsPopup();
    }

    private void ShowSaveSlotsPopup()
    {
        if (saveSlotsOverlay != null) Destroy(saveSlotsOverlay);
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        Transform root = parentCanvas != null ? parentCanvas.transform : transform;

        saveSlotsOverlay = new GameObject("SaveSlotsOverlay");
        saveSlotsOverlay.transform.SetParent(root, false);
        RectTransform rt = saveSlotsOverlay.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        saveSlotsOverlay.AddComponent<UnityEngine.UI.Image>().color = new Color(0.03f, 0.04f, 0.08f, 0.86f);

        GameObject win = new GameObject("Window");
        win.transform.SetParent(saveSlotsOverlay.transform, false);
        RectTransform wrt = win.AddComponent<RectTransform>();
        wrt.anchorMin = new Vector2(0.28f, 0.22f); wrt.anchorMax = new Vector2(0.72f, 0.78f);
        wrt.offsetMin = Vector2.zero; wrt.offsetMax = Vector2.zero;
        win.AddComponent<UnityEngine.UI.Image>().color = new Color(0.10f, 0.12f, 0.18f, 0.98f);

        UnityEngine.UI.VerticalLayoutGroup vlg = win.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        vlg.padding = new RectOffset(36, 36, 28, 28);
        vlg.spacing = 16f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;

        CreatePopupText(win.transform, "CHỌN Ô LƯU TRÒ CHƠI (SAVE SLOTS)", 30, new Color(0.95f, 0.80f, 0.36f, 1f), 44f);

        for (int slot = 1; slot <= SaveSystem.MaxSlots; slot++)
        {
            int capturedSlot = slot;
            SlumWorldState.SaveSnapshot snap = SaveSystem.ReadSlotPreview(capturedSlot);
            string label = snap != null
                ? $"Ô LƯU {capturedSlot} · TIẾP TỤC — Lv.{snap.playerLevel} · {snap.timeShards} Mảnh · {snap.lastSceneName} ({snap.savedAtIso})"
                : $"Ô LƯU {capturedSlot} · BẮT ĐẦU MỚI (NEW GAME)";
            CreatePopupButton(win.transform, label, () => LaunchSlot(capturedSlot), snap != null ? new Color(0.18f, 0.30f, 0.28f, 1f) : new Color(0.18f, 0.22f, 0.32f, 1f));
        }

        CreatePopupButton(win.transform, "QUAY LẠI MENU", () => { if (saveSlotsOverlay != null) Destroy(saveSlotsOverlay); }, new Color(0.32f, 0.18f, 0.20f, 1f));
    }

    private void LaunchSlot(int slotIndex)
    {
        if (isStartingGame) return;
        isStartingGame = true;
        PlayClickSound();
        SlumWorldState.ActiveSaveSlot = slotIndex;

        if (SaveSystem.HasSave(slotIndex))
        {
            SaveSystem.LoadSlotAndTransition(slotIndex, firstLevelSceneName);
            return;
        }

        SlumWorldState.ResetAllStateForNewGame();
        SlumWorldState.ActiveSaveSlot = slotIndex;
        if (!string.IsNullOrEmpty(firstLevelSceneName))
        {
            SceneFader.Instance.FadeToScene(firstLevelSceneName, startFadeDuration);
        }
    }

    private static void CreatePopupText(Transform parent, string text, int size, Color col, float h)
    {
        GameObject o = new GameObject("Text");
        o.transform.SetParent(parent, false);
        o.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight = h;
        TextMeshProUGUI tmp = o.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size; tmp.color = col;
        tmp.alignment = TextAlignmentOptions.Center;
    }

    private static void CreatePopupButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick, Color bgColor)
    {
        GameObject o = new GameObject("Btn");
        o.transform.SetParent(parent, false);
        o.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight = 58f;
        o.AddComponent<UnityEngine.UI.Image>().color = bgColor;
        UnityEngine.UI.Button b = o.AddComponent<UnityEngine.UI.Button>();
        b.onClick.AddListener(onClick);
        CreatePopupText(o.transform, label, 20, Color.white, 58f);
    }

    public void OnSettingsClicked()
    {
        PlayClickSound();
        ShowSettings();
    }

    public void OnBackClicked()
    {
        PlayClickSound();
        PlayerPrefs.Save();
        ShowMainMenu();
    }

    public void OnResetSettingsClicked()
    {
        PlayClickSound();

        if (masterVolumeSlider != null) masterVolumeSlider.value = 0.8f;
        if (musicVolumeSlider != null) musicVolumeSlider.value = 0.8f;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = 0.9f;
        if (fullscreenToggle != null) fullscreenToggle.isOn = true;
        if (resolutionDropdown != null && availableResolutions.Count > 2) resolutionDropdown.value = 2;

        PlayerPrefs.Save();
    }

    public void OnQuitClicked()
    {
        PlayClickSound();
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
        PlayClickSound();
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        UpdateFullscreenText(isFullscreen);
    }

    private void UpdateFullscreenText(bool isFullscreen)
    {
        if (fullscreenValueText != null)
        {
            fullscreenValueText.text = isFullscreen ? "Bật" : "Tắt";
            fullscreenValueText.color = isFullscreen
                ? new Color32(240, 178, 74, 255)
                : new Color32(166, 176, 195, 255);
        }
    }

    private void OnResolutionChanged(int index)
    {
        PlayClickSound();
        if (index < 0 || index >= availableResolutions.Count) return;

        Vector2Int res = availableResolutions[index];
        bool isFullscreen = fullscreenToggle != null ? fullscreenToggle.isOn : Screen.fullScreen;
        Screen.SetResolution(res.x, res.y, isFullscreen);
        PlayerPrefs.SetInt(ResolutionIndexKey, index);
    }

    private static void UpdateVolumeText(TMP_Text label, float normalizedValue)
    {
        if (label != null)
        {
            label.text = $"{Mathf.RoundToInt(normalizedValue * 100f)}%";
        }
    }

    private void PlayClickSound()
    {
        AudioClip click = buttonClickClip != null ? buttonClickClip : SFXManager.GetClip("sfx_ui_click");
        if (click == null) return;
        if (uiAudioSource != null) uiAudioSource.PlayOneShot(click, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(click);
    }
}
