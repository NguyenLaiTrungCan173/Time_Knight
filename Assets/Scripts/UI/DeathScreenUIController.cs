using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Displays the Dark Clockpunk Death Notification overlay after the Player's Death animation finishes completely.
/// Lets the player confirm respawn at the last Checkpoint via button click, Space, or Enter.
/// </summary>
public class DeathScreenUIController : MonoBehaviour
{
    public static DeathScreenUIController Instance { get; private set; }
    public static bool IsAnyOpen => Instance != null && Instance.IsOpen;

    [Header("Overlay & Animation")]
    [SerializeField] private GameObject deathOverlayRoot;
    [SerializeField] private CanvasGroup overlayCanvasGroup;
    [SerializeField] private RectTransform bannerPanelRect;
    [SerializeField] private float fadeInDuration = 0.45f;
    [SerializeField] private float inputUnlockDelay = 0.35f;

    [Header("Texts & Button")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private UnityEngine.UI.Button respawnButton;
    [SerializeField] private TMP_Text respawnButtonLabel;

    [Header("Audio Hook (Optional)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip deathBannerSfx;
    [SerializeField] private AudioClip respawnClickSfx;

    private Action onRespawnConfirmed;
    private Coroutine fadeCoroutine;
    private float shownAtUnscaledTime;
    private bool confirmTriggered;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        Instance = this;
        if (respawnButton != null)
        {
            respawnButton.onClick.RemoveAllListeners();
            respawnButton.onClick.AddListener(TriggerRespawn);
        }
        HideImmediate();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (!IsOpen || confirmTriggered || Keyboard.current == null) return;
        if (Time.unscaledTime - shownAtUnscaledTime < inputUnlockDelay) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            TriggerRespawn();
        }
    }

    public void Show(Action respawnCallback, string customSubtitle = null)
    {
        if (InventoryUIController.Instance != null && InventoryUIController.Instance.IsOpen)
        {
            InventoryUIController.Instance.SetOpen(false, playSound: false);
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }

        onRespawnConfirmed = respawnCallback;
        confirmTriggered = false;
        IsOpen = true;
        shownAtUnscaledTime = Time.unscaledTime;

        if (titleText != null) titleText.text = "BẠN ĐÃ GỤC NGÃ";
        if (subtitleText != null)
        {
            subtitleText.text = !string.IsNullOrEmpty(customSubtitle)
                ? customSubtitle
                : (SlumWorldState.HasCheckpoint
                    ? "Dòng thời gian đang quay ngược về ghế Checkpoint gần nhất..."
                    : "Dòng thời gian đang quay ngược về điểm khởi đầu...");
        }
        if (respawnButtonLabel != null)
        {
            respawnButtonLabel.text = SlumWorldState.HasCheckpoint
                ? "HỒI SINH TẠI CHECKPOINT   [SPACE / ENTER]"
                : "HỒI SINH LẠI   [SPACE / ENTER]";
        }

        if (deathOverlayRoot != null) deathOverlayRoot.SetActive(true);
        AudioClip banner = deathBannerSfx != null ? deathBannerSfx : SFXManager.GetClip("sfx_death_banner");
        if (banner != null)
        {
            if (uiAudioSource != null) uiAudioSource.PlayOneShot(banner, SFXManager.EffectiveSfxVolume);
            else SFXManager.PlayClip(banner);
        }

        if (gameObject.activeInHierarchy)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeInRoutine());
        }
        else if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 1f;
            overlayCanvasGroup.interactable = true;
            overlayCanvasGroup.blocksRaycasts = true;
        }

        if (EventSystem.current != null && respawnButton != null)
        {
            EventSystem.current.SetSelectedGameObject(respawnButton.gameObject);
        }
    }

    public void HideImmediate()
    {
        IsOpen = false;
        confirmTriggered = false;
        onRespawnConfirmed = null;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 0f;
            overlayCanvasGroup.interactable = false;
            overlayCanvasGroup.blocksRaycasts = false;
        }

        if (deathOverlayRoot != null)
        {
            deathOverlayRoot.SetActive(false);
        }
    }

    public void TriggerRespawn()
    {
        if (!IsOpen || confirmTriggered) return;
        confirmTriggered = true;

        AudioClip click = respawnClickSfx != null ? respawnClickSfx : SFXManager.GetClip("sfx_ui_click");
        if (click != null)
        {
            if (uiAudioSource != null) uiAudioSource.PlayOneShot(click, SFXManager.EffectiveSfxVolume);
            else SFXManager.PlayClip(click);
        }

        Action callback = onRespawnConfirmed;
        HideImmediate();
        callback?.Invoke();
    }

    private IEnumerator FadeInRoutine()
    {
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 0f;
            overlayCanvasGroup.interactable = true;
            overlayCanvasGroup.blocksRaycasts = true;
        }

        float dur = Mathf.Max(0.05f, fadeInDuration);
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / dur);
            float eased = 1f - Mathf.Pow(1f - p, 3f);
            if (overlayCanvasGroup != null) overlayCanvasGroup.alpha = eased;
            if (bannerPanelRect != null)
            {
                float s = Mathf.Lerp(0.94f, 1f, eased);
                bannerPanelRect.localScale = new Vector3(s, s, 1f);
            }
            yield return null;
        }

        if (overlayCanvasGroup != null) overlayCanvasGroup.alpha = 1f;
        if (bannerPanelRect != null) bannerPanelRect.localScale = Vector3.one;
        fadeCoroutine = null;
    }
}
