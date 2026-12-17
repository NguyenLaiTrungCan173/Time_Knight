using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    private GameObject deleteConfirmOverlay;

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (deleteConfirmOverlay != null)
        {
            PlayClickSound();
            Destroy(deleteConfirmOverlay);
            deleteConfirmOverlay = null;
        }
        else if (saveSlotsOverlay != null)
        {
            PlayClickSound();
            CloseSaveSlotsPopup();
        }
    }

    public void OnStartClicked()
    {
        if (isStartingGame) return;
        PlayClickSound();
        ShowSaveSlotsPopup();
    }

    private void CloseSaveSlotsPopup()
    {
        if (deleteConfirmOverlay != null)
        {
            Destroy(deleteConfirmOverlay);
            deleteConfirmOverlay = null;
        }
        if (saveSlotsOverlay != null)
        {
            Destroy(saveSlotsOverlay);
            saveSlotsOverlay = null;
        }
        if (EventSystem.current != null && startButton != null)
        {
            EventSystem.current.SetSelectedGameObject(startButton.gameObject);
        }
    }

    private void ShowSaveSlotsPopup()
    {
        if (deleteConfirmOverlay != null) { Destroy(deleteConfirmOverlay); deleteConfirmOverlay = null; }
        if (saveSlotsOverlay != null) Destroy(saveSlotsOverlay);

        Canvas parentCanvas = GetComponentInParent<Canvas>();
        Transform root = parentCanvas != null ? parentCanvas.transform : transform;
        TMP_FontAsset font = ResolvePopupFont();

        saveSlotsOverlay = new GameObject("SaveSlotsOverlay");
        saveSlotsOverlay.transform.SetParent(root, false);
        RectTransform rt = saveSlotsOverlay.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        saveSlotsOverlay.AddComponent<Image>().color = new Color(0.03f, 0.04f, 0.08f, 0.88f);

        GameObject win = new GameObject("Window");
        win.transform.SetParent(saveSlotsOverlay.transform, false);
        RectTransform wrt = win.AddComponent<RectTransform>();
        wrt.anchorMin = new Vector2(0.18f, 0.18f); wrt.anchorMax = new Vector2(0.82f, 0.82f);
        wrt.offsetMin = Vector2.zero; wrt.offsetMax = Vector2.zero;
        win.AddComponent<Image>().color = new Color(0.09f, 0.11f, 0.17f, 0.98f);
        Outline winOutline = win.AddComponent<Outline>();
        winOutline.effectColor = new Color(0.92f, 0.72f, 0.25f, 0.45f);
        winOutline.effectDistance = new Vector2(1.5f, -1.5f);

        VerticalLayoutGroup vlg = win.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(36, 36, 28, 28);
        vlg.spacing = 16f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        CreatePopupText(win.transform, font, "CHỌN Ô LƯU TRÒ CHƠI (SAVE SLOTS)", 28, FontStyles.Bold, new Color(0.95f, 0.80f, 0.36f, 1f), 46f);

        for (int slot = 1; slot <= SaveSystem.MaxSlots; slot++)
        {
            int capturedSlot = slot;
            SlumWorldState.SaveSnapshot snap = SaveSystem.ReadSlotPreview(capturedSlot);

            GameObject row = new GameObject($"SaveSlotRow_{capturedSlot}");
            row.transform.SetParent(win.transform, false);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.preferredHeight = 68f;
            rowLe.minHeight = 68f;

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            string label = snap != null
                ? $"Ô LƯU {capturedSlot} · TIẾP TỤC — Lv.{snap.playerLevel} · {snap.timeShards} Mảnh · {snap.lastSceneName} ({snap.savedAtIso})"
                : $"Ô LƯU {capturedSlot} · BẮT ĐẦU MỚI (NEW GAME)";

            Button slotBtn = CreatePopupButton(
                row.transform,
                $"SlotButton_{capturedSlot}",
                font,
                label,
                () => LaunchSlot(capturedSlot),
                snap != null ? new Color(0.16f, 0.30f, 0.27f, 1f) : new Color(0.16f, 0.21f, 0.32f, 1f),
                68f);
            LayoutElement slotLe = slotBtn.GetComponent<LayoutElement>();
            slotLe.flexibleWidth = 1f;

            if (snap != null)
            {
                Button delBtn = CreatePopupButton(
                    row.transform,
                    $"DeleteSlotButton_{capturedSlot}",
                    font,
                    "XOÁ",
                    () => ShowDeleteConfirmPopup(capturedSlot, snap),
                    new Color(0.56f, 0.16f, 0.18f, 1f),
                    68f);
                LayoutElement delLe = delBtn.GetComponent<LayoutElement>();
                delLe.preferredWidth = 112f;
                delLe.minWidth = 112f;
                delLe.flexibleWidth = 0f;
            }
        }

        Button backBtn = CreatePopupButton(
            win.transform,
            "BackToMenuButton",
            font,
            "QUAY LẠI MENU [ESC]",
            () => { PlayClickSound(); CloseSaveSlotsPopup(); },
            new Color(0.28f, 0.18f, 0.22f, 1f),
            56f);
        backBtn.GetComponent<LayoutElement>().flexibleWidth = 1f;
    }

    private void ShowDeleteConfirmPopup(int slotIndex, SlumWorldState.SaveSnapshot snap)
    {
        PlayClickSound();
        if (deleteConfirmOverlay != null) Destroy(deleteConfirmOverlay);
        if (saveSlotsOverlay == null) return;

        TMP_FontAsset font = ResolvePopupFont();

        deleteConfirmOverlay = new GameObject("DeleteConfirmOverlay");
        deleteConfirmOverlay.transform.SetParent(saveSlotsOverlay.transform, false);
        RectTransform rt = deleteConfirmOverlay.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        deleteConfirmOverlay.AddComponent<Image>().color = new Color(0.02f, 0.02f, 0.05f, 0.78f);

        GameObject dialog = new GameObject("ConfirmDialog");
        dialog.transform.SetParent(deleteConfirmOverlay.transform, false);
        RectTransform drt = dialog.AddComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0.5f);
        drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.pivot = new Vector2(0.5f, 0.5f);
        drt.sizeDelta = new Vector2(640f, 270f);
        dialog.AddComponent<Image>().color = new Color(0.11f, 0.12f, 0.18f, 0.99f);
        Outline outline = dialog.AddComponent<Outline>();
        outline.effectColor = new Color(0.92f, 0.36f, 0.34f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        VerticalLayoutGroup vlg = dialog.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(30, 30, 26, 26);
        vlg.spacing = 16f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        CreatePopupText(dialog.transform, font, $"XOÁ Ô LƯU {slotIndex}?", 26, FontStyles.Bold, new Color(0.98f, 0.45f, 0.42f, 1f), 38f);

        string info = snap != null
            ? $"Lv.{snap.playerLevel} · {snap.timeShards} Mảnh · {snap.lastSceneName}\nHành động này không thể hoàn tác!"
            : "Bạn có chắc chắn muốn xoá dữ liệu ô lưu này? Hành động này không thể hoàn tác!";
        CreatePopupText(dialog.transform, font, info, 19, FontStyles.Normal, new Color(0.88f, 0.91f, 0.96f, 1f), 64f);

        GameObject btnRow = new GameObject("ConfirmButtonRow");
        btnRow.transform.SetParent(dialog.transform, false);
        LayoutElement rowLe = btnRow.AddComponent<LayoutElement>();
        rowLe.preferredHeight = 56f;

        HorizontalLayoutGroup hlg = btnRow.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 18f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        CreatePopupButton(
            btnRow.transform,
            "ConfirmDeleteButton",
            font,
            "XÁC NHẬN XOÁ",
            () => ConfirmDeleteSlot(slotIndex),
            new Color(0.68f, 0.18f, 0.20f, 1f),
            56f);

        CreatePopupButton(
            btnRow.transform,
            "CancelDeleteButton",
            font,
            "HUỶ [ESC]",
            () =>
            {
                PlayClickSound();
                if (deleteConfirmOverlay != null)
                {
                    Destroy(deleteConfirmOverlay);
                    deleteConfirmOverlay = null;
                }
            },
            new Color(0.22f, 0.26f, 0.36f, 1f),
            56f);
    }

    private void ConfirmDeleteSlot(int slotIndex)
    {
        PlayClickSound();
        SaveSystem.DeleteSlot(slotIndex);
        if (SlumWorldState.ActiveSaveSlot == slotIndex)
        {
            SlumWorldState.ResetAllStateForNewGame();
            SlumWorldState.ActiveSaveSlot = slotIndex;
        }
        ShowSaveSlotsPopup();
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

    private static TMP_FontAsset ResolvePopupFont()
    {
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/SegoeUI SDF");
        return font != null ? font : TMP_Settings.defaultFontAsset;
    }

    private static TextMeshProUGUI CreatePopupText(Transform parent, TMP_FontAsset font, string text, int size, FontStyles style, Color col, float h)
    {
        GameObject o = new GameObject("Text");
        o.transform.SetParent(parent, false);
        LayoutElement le = o.AddComponent<LayoutElement>();
        le.preferredHeight = h;
        le.minHeight = h;

        TextMeshProUGUI tmp = o.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = col;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    private static Button CreatePopupButton(Transform parent, string name, TMP_FontAsset font, string label, UnityEngine.Events.UnityAction onClick, Color bgColor, float height)
    {
        GameObject o = new GameObject(name);
        o.transform.SetParent(parent, false);
        LayoutElement le = o.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;

        Image img = o.AddComponent<Image>();
        img.color = bgColor;

        Button b = o.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(onClick);

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(o.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(14f, 4f);
        trt.offsetMax = new Vector2(-14f, -4f);

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = label;
        tmp.fontSize = 19;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 14;
        tmp.fontSizeMax = 20;
        tmp.raycastTarget = false;

        return b;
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
