using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the in-game Clockpunk HUD following the Time Knight GDD (Phần 3 & Phần 6):
/// - Top-Left: 12-tick Clock Energy dial (left of HP), Heart-based Health bar (5..10 hearts, 20 HP/heart),
///   Active Item slot + quantity directly below Health, and Time Shards directly below Active Item.
/// - Top-Right: Slums Key 1 & Key 2 progression badges.
/// - Top-Center: Metroidvania Area Banner & Boss Health Bar (auto-hides Area Banner while Boss Bar is active).
/// - Bottom-Center: Interaction Prompt ([F]).
/// - Bottom-Left: GDD default controls bar.
/// </summary>
public class GameplayHUDController : MonoBehaviour
{
    public enum ActiveItemType
    {
        None,
        ClockNeedle,     // Kim giờ (x24, 12 DMG)
        CountdownWatch,  // Đồng hồ đếm ngược (x1, x2 DMG / x2 taken for 10s)
        ReflectMirror,   // Gương phản chiếu (x5, reflect lasers)
        AcidBomb         // Bom axit (x3, 10 HP/s for 15s)
    }

    public static GameplayHUDController Instance { get; private set; }
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsBossBarVisible => bossBarGroup != null && bossBarGroup.alpha > 0.01f;

    [Header("12-Tick Energy Clock (Top-Left, Left of Hearts)")]
    [SerializeField] private UnityEngine.UI.Image clockEnergyRing;
    [SerializeField] private RectTransform clockHandRect;
    [SerializeField] private TMP_Text clockTicksText;
    [SerializeField] private GameObject clockReadyBadge;
    [SerializeField] private RectTransform clockRootRect;

    [Header("Hearts Health Bar (5..10 Hearts, 20 HP Each)")]
    [SerializeField] private UnityEngine.UI.Image[] heartSlots;
    [SerializeField] private Sprite heartFullSprite;
    [SerializeField] private Sprite heartHalfSprite;
    [SerializeField] private Sprite heartEmptySprite;
    [SerializeField] private TMP_Text healthMetaText;
    [SerializeField] private RectTransform heartsRowRect;

    [Header("Active Item Slot (Below Hearts)")]
    [SerializeField] private UnityEngine.UI.Image activeItemIcon;
    [SerializeField] private TMP_Text activeItemNameText;
    [SerializeField] private TMP_Text activeItemCountText;
    [SerializeField] private Sprite iconClockNeedle;
    [SerializeField] private Sprite iconCountdownWatch;
    [SerializeField] private Sprite iconReflectMirror;
    [SerializeField] private Sprite iconAcidBomb;

    [Header("Time Shards (Below Active Item)")]
    [SerializeField] private TMP_Text timeShardsValueText;
    [SerializeField] private UnityEngine.UI.Image timeShardIcon;
    [SerializeField] private RectTransform timeShardsBadgeRect;

    [Header("Slums Keys (Top-Right)")]
    [SerializeField] private UnityEngine.UI.Image key1SlotBg;
    [SerializeField] private UnityEngine.UI.Image key1Icon;
    [SerializeField] private TMP_Text key1Label;
    [SerializeField] private UnityEngine.UI.Image key2SlotBg;
    [SerializeField] private UnityEngine.UI.Image key2Icon;
    [SerializeField] private TMP_Text key2Label;

    [Header("Area Banner (Top-Center)")]
    [SerializeField] private CanvasGroup areaBannerGroup;
    [SerializeField] private RectTransform areaBannerRect;
    [SerializeField] private TMP_Text areaTitleText;
    [SerializeField] private TMP_Text areaSubtitleText;
    [SerializeField] private float areaBannerHoldSeconds = 2.4f;

    [Header("Boss Bar (Top-Center)")]
    [SerializeField] private CanvasGroup bossBarGroup;
    [SerializeField] private TMP_Text bossNameText;
    [SerializeField] private TMP_Text bossSubtitleText;
    [SerializeField] private UnityEngine.UI.Image bossFillImage;
    [SerializeField] private UnityEngine.UI.Image bossDelayImage;
    [SerializeField] private TMP_Text bossValueText;

    [Header("Pickup Toast (Top-Right Below Keys)")]
    [SerializeField] private CanvasGroup toastGroup;
    [SerializeField] private RectTransform toastRect;
    [SerializeField] private UnityEngine.UI.Image toastIcon;
    [SerializeField] private TMP_Text toastTitleText;
    [SerializeField] private TMP_Text toastBodyText;

    [Header("Interaction Prompt (Bottom-Center)")]
    [SerializeField] private CanvasGroup interactPromptGroup;
    [SerializeField] private TMP_Text interactKeyText;
    [SerializeField] private TMP_Text interactActionText;

    [Header("Control Hints (Bottom-Left)")]
    [SerializeField] private GameObject controlHintsRoot;

    [Header("Audio Hooks (Optional)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField] private AudioClip areaBannerSfx;
    [SerializeField] private AudioClip energyFullTingSfx;

    [Header("Default Starting State (GDD Lv1)")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private float maxClockTicks = 12f;
    [SerializeField] private float currentClockTicks = 0f;
    [SerializeField] private ActiveItemType startingActiveItem = ActiveItemType.ClockNeedle;
    [SerializeField] private int startingActiveItemCount = 24;

    private bool isOverdriveActive;
    private bool wasEnergyFull;
    private float targetBossFill = 1f;
    private float delayBossFill = 1f;

    private SlumRoomCameraManager roomCameraManager;
    private string lastAnnouncedRoom = string.Empty;
    private Coroutine areaBannerCoroutine;
    private Coroutine toastCoroutine;
    private Coroutine heartsPulseCoroutine;
    private Coroutine shardsPulseCoroutine;

    private static readonly Dictionary<string, (string title, string subtitle)> RoomDisplayNames =
        new Dictionary<string, (string, string)>
        {
            { "Porch", ("HIÊN NHÀ GỖ", "KHU Ổ CHUỘT  ·  ĐIỂM KHỞI ĐẦU") },
            { "MainAlley", ("HẺM CHÍNH KHU Ổ CHUỘT", "KHU Ổ CHUỘT  ·  THÀNH PHỐ KÝ ỨC") },
            { "SecretPassage", ("ĐƯỜNG ẨN THÔNG GIÓ", "LỐI TẮT BÍ MẬT  ·  KHU Ổ CHUỘT") },
            { "BlackMarket", ("CHỢ ĐEN PHẾ LIỆU", "KHU VỰC AN TOÀN  ·  NGƯỜI BÁN HÀNG") },
            { "Key1Junkyard", ("BÃI RÁC ĐÁY VỰC", "KHU Ổ CHUỘT  ·  VÙNG TRŨNG PHẾ LIỆU") },
            { "Key2Loft", ("GÁC LỬNG KHO HÀNG", "KHU Ổ CHUỘT  ·  ĐỊA BÀN GÃ ĐỒ TỂ") },
            { "Boss1Arena", ("BUỒNG SẮT PHẾ THẢI", "ĐẤU TRƯỜNG BOSS  ·  GOLEM PHẾ THẢI") }
        };

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += RefreshWorldProgress;
        SlumWorldState.OnItemCollected += HandleItemCollected;
        SlumWorldState.OnTimeShardsGained += HandleTimeShardsGained;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= RefreshWorldProgress;
        SlumWorldState.OnItemCollected -= HandleItemCollected;
        SlumWorldState.OnTimeShardsGained -= HandleTimeShardsGained;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        SetHealth(currentHealth, maxHealth, animate: false);
        SetClockEnergy(currentClockTicks, maxClockTicks, overdriveActive: false);
        SetActiveItem(startingActiveItem, startingActiveItemCount);
        RefreshWorldProgress();

        EnsureBossBarTopCenter();
        SetCanvasGroupInstant(bossBarGroup, 0f, false);
        SetCanvasGroupInstant(toastGroup, 0f, false);
        SetCanvasGroupInstant(interactPromptGroup, 0f, false);
        SetCanvasGroupInstant(areaBannerGroup, 0f, false);

        roomCameraManager = FindAnyObjectByType<SlumRoomCameraManager>();
        if (roomCameraManager != null)
        {
            string initialRoom = roomCameraManager.ActiveRoomName;
            if (!string.IsNullOrEmpty(initialRoom))
            {
                AnnounceRoom(initialRoom);
            }
        }
        else if (SceneManager.GetActiveScene().name == "Slum_Room_01")
        {
            ShowAreaBanner("NHÀ KHỞI ĐẦU", "KHU Ổ CHUỘT  ·  KÝ ỨC ĐẦU TIÊN");
        }
    }

    private void Update()
    {
        // Smooth delayed damage bar for boss health
        if (bossDelayImage != null && !Mathf.Approximately(delayBossFill, targetBossFill))
        {
            delayBossFill = Mathf.MoveTowards(delayBossFill, targetBossFill, 0.45f * Time.deltaTime);
            bossDelayImage.fillAmount = delayBossFill;
        }

        // Subtle golden pulse on 12-tick Clock Energy when full or Overdrive active
        if (clockEnergyRing != null && (currentClockTicks >= maxClockTicks || isOverdriveActive))
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5.5f);
            clockEnergyRing.color = Color.Lerp(TimeKnightUITheme.BrassGold, TimeKnightUITheme.BrassBright, pulse);
        }

        // Low-health pulse on first heart when <= 1 heart (20 HP) remaining
        if (heartSlots != null && heartSlots.Length > 0 && heartSlots[0] != null)
        {
            if (currentHealth > 0f && currentHealth <= 20f)
            {
                float s = 1f + 0.08f * Mathf.Sin(Time.unscaledTime * 8f);
                heartSlots[0].rectTransform.localScale = new Vector3(s, s, 1f);
            }
            else if (heartSlots[0].rectTransform.localScale != Vector3.one)
            {
                heartSlots[0].rectTransform.localScale = Vector3.one;
            }
        }

        // Watch SlumRoomCameraManager for room transitions
        if (roomCameraManager != null)
        {
            string currentRoom = roomCameraManager.ActiveRoomName;
            if (!string.IsNullOrEmpty(currentRoom) && currentRoom != lastAnnouncedRoom)
            {
                AnnounceRoom(currentRoom);
            }
        }
    }

    /// <summary>
    /// Updates player health in HP (GDD: 20 HP per heart, 5 hearts = 100 HP at Lv1 up to 10 hearts = 200 HP at Lv10).
    /// </summary>
    public void SetHealth(float current, float max, bool animate = true)
    {
        float prev = currentHealth;
        maxHealth = Mathf.Clamp(max, 20f, 200f);
        currentHealth = Mathf.Clamp(current, 0f, maxHealth);

        int maxHearts = Mathf.Clamp(Mathf.RoundToInt(maxHealth / 20f), 1, heartSlots != null ? heartSlots.Length : 10);

        if (heartSlots != null)
        {
            for (int i = 0; i < heartSlots.Length; i++)
            {
                if (heartSlots[i] == null) continue;
                bool visible = i < maxHearts;
                heartSlots[i].gameObject.SetActive(visible);
                if (!visible) continue;

                float heartThresholdFull = (i + 1) * 20f;
                float heartThresholdHalf = i * 20f + 10f;

                if (currentHealth >= heartThresholdFull - 0.01f)
                {
                    heartSlots[i].sprite = heartFullSprite;
                    heartSlots[i].color = Color.white;
                }
                else if (currentHealth >= heartThresholdHalf - 0.01f)
                {
                    heartSlots[i].sprite = heartHalfSprite;
                    heartSlots[i].color = Color.white;
                }
                else
                {
                    heartSlots[i].sprite = heartEmptySprite;
                    heartSlots[i].color = new Color(1f, 1f, 1f, 0.85f);
                }
            }
        }

        if (healthMetaText != null)
        {
            healthMetaText.text = $"LV.{SlumWorldState.PlayerLevel}  ·  {Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
        }

        if (animate && !Mathf.Approximately(currentHealth, prev) && heartsRowRect != null && gameObject.activeInHierarchy)
        {
            if (heartsPulseCoroutine != null) StopCoroutine(heartsPulseCoroutine);
            heartsPulseCoroutine = StartCoroutine(PopScaleRoutine(heartsRowRect, currentHealth < prev ? 1.07f : 1.05f, 0.18f));
        }
    }

    /// <summary>
    /// Updates the 12-tick Energy Clock dial (0..12 ticks).
    /// GDD: 2 ticks = Parry, 4 ticks = Hold R heal 2 hearts, 12 ticks = Q Special Skill (12s countdown).
    /// </summary>
    public void SetClockEnergy(float currentTicks, float maxTicks = 12f, bool overdriveActive = false)
    {
        maxClockTicks = Mathf.Max(1f, maxTicks);
        currentClockTicks = Mathf.Clamp(currentTicks, 0f, maxClockTicks);
        isOverdriveActive = overdriveActive;

        float ratio = currentClockTicks / maxClockTicks;
        if (clockEnergyRing != null)
        {
            clockEnergyRing.fillAmount = ratio;
            if (overdriveActive || currentClockTicks >= maxClockTicks)
            {
                clockEnergyRing.color = TimeKnightUITheme.BrassGold;
            }
            else if (currentClockTicks >= 4f)
            {
                clockEnergyRing.color = new Color32(84, 212, 255, 255);
            }
            else
            {
                clockEnergyRing.color = TimeKnightUITheme.EnergyFill;
            }
        }

        if (clockHandRect != null)
        {
            // Clockwise rotation: 0 ticks = 12h (0 deg), 3 ticks = 3h (-90 deg), 6 ticks = 6h (-180 deg)
            clockHandRect.localEulerAngles = new Vector3(0f, 0f, -360f * ratio);
        }

        if (clockTicksText != null)
        {
            string valStr = Mathf.Approximately(currentClockTicks, Mathf.Round(currentClockTicks))
                ? Mathf.RoundToInt(currentClockTicks).ToString()
                : currentClockTicks.ToString("0.0");
            clockTicksText.text = $"{valStr}/{Mathf.RoundToInt(maxClockTicks)}";
            clockTicksText.color = (overdriveActive || currentClockTicks >= maxClockTicks)
                ? TimeKnightUITheme.BrassBright
                : TimeKnightUITheme.TextPrimary;
        }

        bool isFull = currentClockTicks >= maxClockTicks && !overdriveActive;
        if (clockReadyBadge != null)
        {
            clockReadyBadge.SetActive(isFull || overdriveActive);
        }

        if (isFull && !wasEnergyFull)
        {
            if (pickupSfx == null) pickupSfx = SFXManager.GetClip("sfx_pickup_item");
        if (areaBannerSfx == null) areaBannerSfx = SFXManager.GetClip("sfx_area_banner");
        if (energyFullTingSfx == null) energyFullTingSfx = SFXManager.GetClip("sfx_clock_full_ting");
        PlaySfx(energyFullTingSfx);
            if (clockRootRect != null && gameObject.activeInHierarchy)
            {
                StartCoroutine(PopScaleRoutine(clockRootRect, 1.09f, 0.22f));
            }
        }
        wasEnergyFull = isFull;
    }

    /// <summary>
    /// Backward-compatible wrapper mapping 0..100 energy to 0..12 clock ticks.
    /// </summary>
    public void SetEnergy(float current, float max)
    {
        float ratio = Mathf.Clamp01(current / Mathf.Max(1f, max));
        SetClockEnergy(ratio * 12f, 12f, isOverdriveActive);
    }

    public void SetActiveItem(ActiveItemType itemType, int count)
    {
        ToolIconCatalog catalog = ToolIconCatalog.Instance;
        switch (itemType)
        {
            case ActiveItemType.ClockNeedle:
                SetActiveItemCustom("Kim giờ", count, catalog != null && catalog.clockNeedle != null ? catalog.clockNeedle : iconClockNeedle);
                break;
            case ActiveItemType.CountdownWatch:
                SetActiveItemCustom("Đồng hồ đếm ngược", count, catalog != null && catalog.countdownWatch != null ? catalog.countdownWatch : iconCountdownWatch);
                break;
            case ActiveItemType.ReflectMirror:
                SetActiveItemCustom("Gương phản chiếu", count, catalog != null && catalog.reflectMirror != null ? catalog.reflectMirror : iconReflectMirror);
                break;
            case ActiveItemType.AcidBomb:
                SetActiveItemCustom("Bom axit", count, catalog != null && catalog.acidBomb != null ? catalog.acidBomb : iconAcidBomb);
                break;
            default:
                SetActiveItemCustom("Chưa trang bị", 0, null);
                break;
        }
    }

    public void SetActiveItemCustom(string itemName, int count, Sprite icon)
    {
        if (activeItemNameText != null) activeItemNameText.text = itemName;
        if (activeItemCountText != null)
        {
            activeItemCountText.text = icon != null ? $"x{Mathf.Max(0, count)}" : "--";
            activeItemCountText.color = count > 0 ? TimeKnightUITheme.BrassGold : TimeKnightUITheme.TextMuted;
        }
        if (activeItemIcon != null)
        {
            activeItemIcon.sprite = icon;
            activeItemIcon.preserveAspect = true;
            activeItemIcon.enabled = icon != null;
            activeItemIcon.color = count > 0 ? Color.white : TimeKnightUITheme.KeyLockedTint;
        }
    }

    public void SetTimeShards(int amount)
    {
        if (timeShardsValueText != null)
        {
            timeShardsValueText.text = Mathf.Max(0, amount).ToString();
        }
    }

    public void RefreshWorldProgress()
    {
        ApplyKeyVisual(key1SlotBg, key1Icon, key1Label, SlumWorldState.HasKey1, "KEY 1");
        ApplyKeyVisual(key2SlotBg, key2Icon, key2Label, SlumWorldState.HasKey2, "KEY 2");
        SetTimeShards(SlumWorldState.TimeShards);

        if (healthMetaText != null)
        {
            healthMetaText.text = $"LV.{SlumWorldState.PlayerLevel}  ·  {Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
        }
    }

    private void ApplyKeyVisual(UnityEngine.UI.Image slotBg, UnityEngine.UI.Image icon, TMP_Text label, bool unlocked, string keyCode)
    {
        if (slotBg != null)
        {
            slotBg.color = unlocked ? TimeKnightUITheme.SlotUnlockedBg : TimeKnightUITheme.SlotLockedBg;
        }
        if (icon != null)
        {
            icon.color = unlocked ? TimeKnightUITheme.KeyUnlockedTint : TimeKnightUITheme.KeyLockedTint;
        }
        if (label != null)
        {
            label.text = keyCode;
            label.color = unlocked ? TimeKnightUITheme.BrassBright : TimeKnightUITheme.TextMuted;
        }
    }

    private void HandleTimeShardsGained(int delta)
    {
        SetTimeShards(SlumWorldState.TimeShards);
        PlaySfx(pickupSfx);
        if (timeShardsBadgeRect != null && gameObject.activeInHierarchy)
        {
            if (shardsPulseCoroutine != null) StopCoroutine(shardsPulseCoroutine);
            shardsPulseCoroutine = StartCoroutine(PopScaleRoutine(timeShardsBadgeRect, 1.12f, 0.20f));
        }
    }

    private void HandleItemCollected(CollectibleItem.ItemType itemType)
    {
        RefreshWorldProgress();
        PlaySfx(pickupSfx);

        switch (itemType)
        {
            case CollectibleItem.ItemType.Key1_RustedGear:
                ShowNotification("NHẶT ĐƯỢC KEY 1", "Chìa Bánh Răng Rỉ · Mở 1/2 cổng Boss 1", key1Icon != null ? key1Icon.sprite : null);
                if (key1SlotBg != null && gameObject.activeInHierarchy)
                    StartCoroutine(PopScaleRoutine(key1SlotBg.rectTransform, 1.15f, 0.24f));
                break;
            case CollectibleItem.ItemType.Key2_BrassBoiler:
                ShowNotification("NHẶT ĐƯỢC KEY 2", "Chìa Van Đồng Thau · Mở 2/2 cổng Boss 1", key2Icon != null ? key2Icon.sprite : null);
                if (key2SlotBg != null && gameObject.activeInHierarchy)
                    StartCoroutine(PopScaleRoutine(key2SlotBg.rectTransform, 1.15f, 0.24f));
                break;
            case CollectibleItem.ItemType.SilverCog:
                SlumWorldState.AddTimeShards(15);
                ShowNotification("+15 MẢNH THỜI GIAN", "Dùng tại ghế Checkpoint để nâng cấp kỹ năng", timeShardIcon != null ? timeShardIcon.sprite : null);
                break;
        }
    }

    public void AnnounceRoom(string roomKey)
    {
        lastAnnouncedRoom = roomKey;
        if (RoomDisplayNames.TryGetValue(roomKey, out var info))
        {
            ShowAreaBanner(info.title, info.subtitle);
        }
        else
        {
            ShowAreaBanner(roomKey.ToUpperInvariant(), "KHU Ổ CHUỘT");
        }
    }

    public void ShowAreaBanner(string title, string subtitle)
    {
        if (areaBannerGroup == null) return;
        if (bossBarGroup != null && bossBarGroup.alpha > 0.01f) return;
        if (areaTitleText != null) areaTitleText.text = title;
        if (areaSubtitleText != null) areaSubtitleText.text = subtitle;

        PlaySfx(areaBannerSfx);

        if (areaBannerCoroutine != null) StopCoroutine(areaBannerCoroutine);
        if (gameObject.activeInHierarchy)
        {
            areaBannerCoroutine = StartCoroutine(AreaBannerRoutine());
        }
        else
        {
            SetCanvasGroupInstant(areaBannerGroup, 1f, false);
        }
    }

    public void ShowBossBar(string bossName, string subtitle, float currentHp, float maxHp)
    {
        if (bossBarGroup == null) return;
        EnsureBossBarTopCenter();

        // Ẩn Area Banner nếu đang hiển thị để tránh chồng lên thanh máu Boss ở top-center
        if (areaBannerCoroutine != null)
        {
            StopCoroutine(areaBannerCoroutine);
            areaBannerCoroutine = null;
        }
        SetCanvasGroupInstant(areaBannerGroup, 0f, false);

        if (bossNameText != null) bossNameText.text = bossName;
        if (bossSubtitleText != null) bossSubtitleText.text = subtitle;

        float ratio = Mathf.Clamp01(currentHp / Mathf.Max(1f, maxHp));
        targetBossFill = ratio;
        delayBossFill = ratio;
        if (bossFillImage != null) bossFillImage.fillAmount = ratio;
        if (bossDelayImage != null) bossDelayImage.fillAmount = ratio;
        if (bossValueText != null) bossValueText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";

        SetCanvasGroupInstant(bossBarGroup, 1f, false);
    }

    private void EnsureBossBarTopCenter()
    {
        if (bossBarGroup == null) return;
        RectTransform rt = bossBarGroup.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -24f);
    }

    public void UpdateBossHealth(float currentHp, float maxHp)
    {
        float ratio = Mathf.Clamp01(currentHp / Mathf.Max(1f, maxHp));
        targetBossFill = ratio;
        if (bossFillImage != null) bossFillImage.fillAmount = ratio;
        if (bossValueText != null) bossValueText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";
    }

    public void HideBossBar()
    {
        EnsureBossBarTopCenter();
        SetCanvasGroupInstant(bossBarGroup, 0f, false);
    }

    public void ShowNotification(string title, string description, Sprite icon = null)
    {
        if (toastGroup == null) return;
        if (toastTitleText != null) toastTitleText.text = title;
        if (toastBodyText != null) toastBodyText.text = description;
        if (toastIcon != null)
        {
            Sprite resolvedIcon = icon != null ? icon : (timeShardIcon != null ? timeShardIcon.sprite : null);
            toastIcon.sprite = resolvedIcon;
            toastIcon.enabled = resolvedIcon != null;
        }

        if (toastCoroutine != null) StopCoroutine(toastCoroutine);
        if (gameObject.activeInHierarchy)
        {
            toastCoroutine = StartCoroutine(ToastRoutine());
        }
        else
        {
            SetCanvasGroupInstant(toastGroup, 1f, false);
        }
    }

    public void ShowInteractPrompt(string keyLabel, string actionText)
    {
        if (interactPromptGroup == null) return;
        if (interactKeyText != null) interactKeyText.text = keyLabel;
        if (interactActionText != null) interactActionText.text = actionText;
        RectTransform promptRt = interactPromptGroup.GetComponent<RectTransform>();
        if (promptRt != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(promptRt);
        SetCanvasGroupInstant(interactPromptGroup, 1f, false);

        if (gameObject.activeInHierarchy && promptRt != null)
        {
            StartCoroutine(PopScaleRoutine(promptRt, 1.08f, 0.16f));
        }
    }

    public void HideInteractPrompt()
    {
        SetCanvasGroupInstant(interactPromptGroup, 0f, false);
    }

    public void SetControlHintsVisible(bool visible)
    {
        if (controlHintsRoot != null) controlHintsRoot.SetActive(visible);
    }

    private IEnumerator AreaBannerRoutine()
    {
        yield return FadeCanvasGroup(areaBannerGroup, 0f, 1f, 0.28f);
        yield return new WaitForSecondsRealtime(areaBannerHoldSeconds);
        yield return FadeCanvasGroup(areaBannerGroup, 1f, 0f, 0.45f);
        areaBannerCoroutine = null;
    }

    private IEnumerator ToastRoutine()
    {
        yield return FadeCanvasGroup(toastGroup, 0f, 1f, 0.22f);
        yield return new WaitForSecondsRealtime(2.8f);
        yield return FadeCanvasGroup(toastGroup, 1f, 0f, 0.35f);
        toastCoroutine = null;
    }

    private static IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration)
    {
        if (group == null) yield break;
        float elapsed = 0f;
        group.alpha = from;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        group.alpha = to;
    }

    private static IEnumerator PopScaleRoutine(RectTransform targetRect, float peakScale, float duration)
    {
        if (targetRect == null) yield break;
        Vector3 baseScale = Vector3.one;
        Vector3 peak = Vector3.one * peakScale;
        float half = duration * 0.4f;
        float t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            targetRect.localScale = Vector3.Lerp(baseScale, peak, Mathf.Clamp01(t / half));
            yield return null;
        }
        t = 0f;
        float back = duration * 0.6f;
        while (t < back)
        {
            t += Time.unscaledDeltaTime;
            targetRect.localScale = Vector3.Lerp(peak, baseScale, Mathf.Clamp01(t / back));
            yield return null;
        }
        targetRect.localScale = baseScale;
    }

    private static void SetCanvasGroupInstant(CanvasGroup group, float alpha, bool interactive)
    {
        if (group == null) return;
        group.alpha = alpha;
        group.interactable = interactive;
        group.blocksRaycasts = interactive;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (pickupSfx == null) pickupSfx = SFXManager.GetClip("sfx_pickup_item");
        if (areaBannerSfx == null) areaBannerSfx = SFXManager.GetClip("sfx_area_banner");
        if (energyFullTingSfx == null) energyFullTingSfx = SFXManager.GetClip("sfx_clock_full_ting");
        if (clip == null) return;
        if (uiAudioSource != null) uiAudioSource.PlayOneShot(clip, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(clip);
    }
}
