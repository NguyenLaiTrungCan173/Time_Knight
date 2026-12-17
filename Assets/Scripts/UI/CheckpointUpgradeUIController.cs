using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the "Cường Hóa" (Upgrade) page embedded inside InventoryOverlay in GameplayUI.prefab.
/// - Viewable anytime from Inventory (tab 2) so the player can inspect stats, costs, and 10-level roadmap.
/// - Upgrading is STRICTLY allowed ONLY while sitting at a Checkpoint (SitSpot.IsPlayerAtCheckpoint == true).
/// - Enforces Boss Level Caps (Lv.4 -> Golem unlocks Lv.7 -> Factory Mech unlocks Lv.10) per Time Knight GDD.
/// </summary>
public class CheckpointUpgradeUIController : MonoBehaviour
{
    [Serializable]
    public class LevelRowView
    {
        public UnityEngine.UI.Image background;
        public UnityEngine.UI.Image accentBar;
        public TMP_Text levelText;
        public TMP_Text statsText;
        public TMP_Text costOrStatusText;
    }

    public static CheckpointUpgradeUIController Instance { get; private set; }

    [Header("Page Root (inside InventoryOverlay/MainWindow)")]
    [SerializeField] private GameObject upgradePageRoot;
    [SerializeField] private RectTransform pulseTargetRect;

    [Header("Current -> Next Level Preview")]
    [SerializeField] private TMP_Text shardsBalanceValueText;
    [SerializeField] private TMP_Text currentLevelBadgeText;
    [SerializeField] private TMP_Text nextLevelBadgeText;
    [SerializeField] private TMP_Text levelArrowText;
    [SerializeField] private TMP_Text levelCapBadgeText;

    [Header("Stat Comparison Cards")]
    [SerializeField] private TMP_Text hpCurrentValueText;
    [SerializeField] private TMP_Text hpNextValueText;
    [SerializeField] private TMP_Text hpDeltaText;

    [SerializeField] private TMP_Text dmgCurrentValueText;
    [SerializeField] private TMP_Text dmgNextValueText;
    [SerializeField] private TMP_Text dmgDeltaText;

    [Header("Requirement / Status Banner")]
    [SerializeField] private UnityEngine.UI.Image statusBannerBg;
    [SerializeField] private UnityEngine.UI.Image statusIcon;
    [SerializeField] private TMP_Text statusTitleText;
    [SerializeField] private TMP_Text statusSubtitleText;
    [SerializeField] private Sprite shardIconSprite;
    [SerializeField] private Sprite bossLockIconSprite;
    [SerializeField] private Sprite maxLevelIconSprite;

    [Header("Upgrade Action Button")]
    [SerializeField] private UnityEngine.UI.Button upgradeButton;
    [SerializeField] private TMP_Text upgradeButtonLabelText;

    [Header("10-Level Roadmap Rows (Lv1..Lv10)")]
    [SerializeField] private LevelRowView[] levelRows;

    [Header("Audio Hooks (Optional)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip upgradeSuccessClip;
    [SerializeField] private AudioClip upgradeBlockedClip;

    private Coroutine popCoroutine;

    public bool IsPageVisible =>
        InventoryUIController.IsAnyOpen &&
        upgradePageRoot != null &&
        upgradePageRoot.activeInHierarchy;

    private void Awake()
    {
        Instance = this;
        BindEvents();
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += HandleWorldStateChanged;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (!IsPageVisible || Keyboard.current == null) return;

        bool pauseActive = PauseMenuController.Instance != null && PauseMenuController.Instance.IsPaused;
        if (pauseActive) return;

        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            OnUpgradeClicked();
        }
    }

    private void BindEvents()
    {
        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }
    }

    public void OnPageShown()
    {
        RefreshView();

        if (EventSystem.current != null && upgradeButton != null && upgradeButton.interactable)
        {
            EventSystem.current.SetSelectedGameObject(upgradeButton.gameObject);
        }
    }

    public void RefreshView()
    {
        int curLv = SlumWorldState.PlayerLevel;
        int maxCap = SlumWorldState.MaxUnlockedLevel;
        int shards = SlumWorldState.TimeShards;
        bool isMaxLevel = curLv >= SlumWorldState.MaxPlayerLevel;
        int nextLv = isMaxLevel ? curLv : curLv + 1;
        bool isBossLocked = !isMaxLevel && nextLv > maxCap;
        bool isAtCheckpoint = SitSpot.IsPlayerAtCheckpoint;

        float curHp = SlumWorldState.GetMaxHealthForLevel(curLv);
        int curHearts = Mathf.RoundToInt(curHp / SlumWorldState.HpPerHeart);
        int curDmg = SlumWorldState.GetBaseDamageForLevel(curLv);

        float nextHp = SlumWorldState.GetMaxHealthForLevel(nextLv);
        int nextHearts = Mathf.RoundToInt(nextHp / SlumWorldState.HpPerHeart);
        int nextDmg = SlumWorldState.GetBaseDamageForLevel(nextLv);

        int cost = isMaxLevel ? 0 : SlumWorldState.GetUpgradeCostForLevel(nextLv);
        bool statsEligible = SlumWorldState.CanUpgradePlayerLevel(out string blockReason);
        bool canUpgradeNow = isAtCheckpoint && statsEligible;

        if (shardsBalanceValueText != null)
        {
            shardsBalanceValueText.text = $"{shards} Mảnh Thời Gian";
        }

        if (currentLevelBadgeText != null)
        {
            currentLevelBadgeText.text = $"LV. {curLv}";
        }

        if (nextLevelBadgeText != null)
        {
            nextLevelBadgeText.text = isMaxLevel ? "MAX" : $"LV. {nextLv}";
            nextLevelBadgeText.color = isMaxLevel
                ? TimeKnightUITheme.BrassBright
                : (isBossLocked ? TimeKnightUITheme.TextMuted : TimeKnightUITheme.BrassGold);
        }

        if (levelArrowText != null)
        {
            levelArrowText.text = isMaxLevel ? "=" : "→";
        }

        if (levelCapBadgeText != null)
        {
            string cpState = isAtCheckpoint ? "ĐANG NGỒI TẠI CHECKPOINT" : "CẦN NGỒI TẠI CHECKPOINT";
            levelCapBadgeText.text = $"GIỚI HẠN CẤP: LV. {maxCap}/{SlumWorldState.MaxPlayerLevel}   ·   {cpState}";
            levelCapBadgeText.color = isAtCheckpoint ? new Color32(74, 222, 128, 255) : TimeKnightUITheme.BrassGold;
        }

        // HP comparison
        if (hpCurrentValueText != null)
        {
            hpCurrentValueText.text = $"{Mathf.RoundToInt(curHp)} HP ({curHearts} tim)";
        }

        if (hpNextValueText != null)
        {
            hpNextValueText.text = isMaxLevel
                ? "Đã tối đa"
                : $"{Mathf.RoundToInt(nextHp)} HP ({nextHearts} tim)";
        }

        if (hpDeltaText != null)
        {
            float hpDiff = nextHp - curHp;
            if (isMaxLevel)
            {
                hpDeltaText.text = "MAX";
                hpDeltaText.color = TimeKnightUITheme.BrassBright;
            }
            else if (hpDiff > 0f)
            {
                int heartDiff = nextHearts - curHearts;
                hpDeltaText.text = $"+{Mathf.RoundToInt(hpDiff)} HP (+{heartDiff} tim)";
                hpDeltaText.color = new Color32(74, 222, 128, 255);
            }
            else
            {
                hpDeltaText.text = "Giữ nguyên";
                hpDeltaText.color = TimeKnightUITheme.TextMuted;
            }
        }

        // Damage comparison
        if (dmgCurrentValueText != null)
        {
            dmgCurrentValueText.text = $"{curDmg} DMG";
        }

        if (dmgNextValueText != null)
        {
            dmgNextValueText.text = isMaxLevel ? "Đã tối đa" : $"{nextDmg} DMG";
        }

        if (dmgDeltaText != null)
        {
            int dmgDiff = nextDmg - curDmg;
            if (isMaxLevel)
            {
                dmgDeltaText.text = "MAX";
                dmgDeltaText.color = TimeKnightUITheme.BrassBright;
            }
            else
            {
                dmgDeltaText.text = $"+{dmgDiff} DMG";
                dmgDeltaText.color = TimeKnightUITheme.BrassBright;
            }
        }

        // Requirement / Status Banner
        UpdateStatusBanner(isAtCheckpoint, isMaxLevel, isBossLocked, statsEligible, nextLv, cost, shards, blockReason);

        // Upgrade Button state
        if (upgradeButton != null)
        {
            upgradeButton.interactable = canUpgradeNow;
        }

        if (upgradeButtonLabelText != null)
        {
            if (isMaxLevel)
            {
                upgradeButtonLabelText.text = "ĐÃ ĐẠT CẤP TỐI ĐA (LV. 10)";
            }
            else if (!isAtCheckpoint)
            {
                upgradeButtonLabelText.text = "CHỈ CƯỜNG HÓA KHI NGỒI TẠI CHECKPOINT";
            }
            else if (isBossLocked)
            {
                upgradeButtonLabelText.text = $"ĐANG KHÓA GIỚI HẠN CẤP (LV. {maxCap})";
            }
            else
            {
                upgradeButtonLabelText.text = $"CƯỜNG HÓA LÊN LV. {nextLv}   ·   {cost} MẢNH   [ENTER]";
            }

            upgradeButtonLabelText.color = canUpgradeNow
                ? TimeKnightUITheme.TextOnGold
                : TimeKnightUITheme.TextSecondary;
        }

        RefreshRoadmapRows(curLv, maxCap, shards);
    }

    private void UpdateStatusBanner(
        bool isAtCheckpoint,
        bool isMaxLevel,
        bool isBossLocked,
        bool statsEligible,
        int nextLv,
        int cost,
        int shards,
        string blockReason)
    {
        if (isMaxLevel)
        {
            if (statusBannerBg != null) statusBannerBg.color = new Color32(58, 46, 22, 235);
            if (statusIcon != null)
            {
                statusIcon.sprite = maxLevelIconSprite != null ? maxLevelIconSprite : shardIconSprite;
                statusIcon.color = TimeKnightUITheme.BrassBright;
            }
            if (statusTitleText != null)
            {
                statusTitleText.text = "SỨC MẠNH THỜI GIAN ĐẠT ĐỈNH";
                statusTitleText.color = TimeKnightUITheme.BrassBright;
            }
            if (statusSubtitleText != null)
            {
                statusSubtitleText.text = "Nhân vật đã đạt tối đa 200 HP (10 tim) và 50 DMG cơ bản.";
            }
            return;
        }

        if (!isAtCheckpoint)
        {
            if (statusBannerBg != null) statusBannerBg.color = new Color32(54, 42, 24, 235);
            if (statusIcon != null)
            {
                statusIcon.sprite = maxLevelIconSprite != null ? maxLevelIconSprite : shardIconSprite;
                statusIcon.color = TimeKnightUITheme.BrassGold;
            }
            if (statusTitleText != null)
            {
                statusTitleText.text = "CHỈ CƯỜNG HÓA KHI NGỒI TẠI GHẾ CHECKPOINT";
                statusTitleText.color = TimeKnightUITheme.BrassBright;
            }
            if (statusSubtitleText != null)
            {
                string extra = isBossLocked
                    ? $"Cần ngồi tại ghế Checkpoint [F] · {blockReason}"
                    : $"Hãy ngồi vào ghế Checkpoint [F] để nâng cấp lên Lv.{nextLv} (cần {cost} mảnh, hiện có {shards}).";
                statusSubtitleText.text = extra;
            }
            return;
        }

        if (isBossLocked)
        {
            if (statusBannerBg != null) statusBannerBg.color = new Color32(62, 24, 28, 235);
            if (statusIcon != null)
            {
                statusIcon.sprite = bossLockIconSprite != null ? bossLockIconSprite : shardIconSprite;
                statusIcon.color = new Color32(248, 113, 113, 255);
            }
            if (statusTitleText != null)
            {
                statusTitleText.text = "GIỚI HẠN CẤP ĐANG BỊ KHÓA";
                statusTitleText.color = new Color32(248, 113, 113, 255);
            }
            if (statusSubtitleText != null)
            {
                statusSubtitleText.text = blockReason;
            }
            return;
        }

        if (statusBannerBg != null)
        {
            statusBannerBg.color = statsEligible
                ? new Color32(34, 46, 38, 235)
                : new Color32(34, 38, 52, 235);
        }

        if (statusIcon != null)
        {
            statusIcon.sprite = shardIconSprite;
            statusIcon.color = statsEligible ? TimeKnightUITheme.BrassBright : TimeKnightUITheme.TextSecondary;
        }

        if (statusTitleText != null)
        {
            statusTitleText.text = $"CHI PHÍ CƯỜNG HÓA LV. {nextLv}:  {cost} MẢNH THỜI GIAN";
            statusTitleText.color = statsEligible ? TimeKnightUITheme.BrassBright : TimeKnightUITheme.TextPrimary;
        }

        if (statusSubtitleText != null)
        {
            statusSubtitleText.text = statsEligible
                ? $"Đang ngồi tại Checkpoint · Hiện có {shards} mảnh (sau nâng cấp còn {shards - cost} mảnh)."
                : blockReason;
        }
    }

    private void RefreshRoadmapRows(int currentLevel, int maxCap, int shards)
    {
        if (levelRows == null) return;

        for (int i = 0; i < levelRows.Length; i++)
        {
            LevelRowView row = levelRows[i];
            if (row == null) continue;

            int lv = i + 1;
            int hp = Mathf.RoundToInt(SlumWorldState.GetMaxHealthForLevel(lv));
            int hearts = Mathf.RoundToInt(hp / SlumWorldState.HpPerHeart);
            int dmg = SlumWorldState.GetBaseDamageForLevel(lv);
            int cost = SlumWorldState.GetUpgradeCostForLevel(lv);

            bool isReached = lv <= currentLevel;
            bool isCurrent = lv == currentLevel;
            bool isNext = lv == currentLevel + 1;
            bool isLockedByBoss = lv > maxCap;

            if (row.levelText != null)
            {
                row.levelText.text = $"LV.{lv}";
                row.levelText.color = isCurrent
                    ? TimeKnightUITheme.BrassBright
                    : (isReached ? TimeKnightUITheme.BrassGold : (isLockedByBoss ? TimeKnightUITheme.TextMuted : TimeKnightUITheme.TextPrimary));
            }

            if (row.statsText != null)
            {
                row.statsText.text = $"{hp} HP ({hearts} tim)  ·  {dmg} DMG";
                row.statsText.color = isLockedByBoss ? TimeKnightUITheme.TextMuted : TimeKnightUITheme.TextPrimary;
            }

            if (row.costOrStatusText != null)
            {
                if (isCurrent)
                {
                    row.costOrStatusText.text = "HIỆN TẠI";
                    row.costOrStatusText.color = TimeKnightUITheme.BrassBright;
                }
                else if (isReached)
                {
                    row.costOrStatusText.text = "ĐÃ ĐẠT";
                    row.costOrStatusText.color = new Color32(74, 222, 128, 220);
                }
                else if (isLockedByBoss)
                {
                    string bossTag = lv <= SlumWorldState.SlumsBossLevelCap ? "KHÓA · BOSS 1" : "KHÓA · BOSS 2";
                    row.costOrStatusText.text = $"{cost}  ({bossTag})";
                    row.costOrStatusText.color = new Color32(220, 108, 108, 220);
                }
                else
                {
                    row.costOrStatusText.text = $"{cost} mảnh";
                    row.costOrStatusText.color = (isNext && shards >= cost)
                        ? TimeKnightUITheme.BrassBright
                        : TimeKnightUITheme.TextSecondary;
                }
            }

            if (row.background != null)
            {
                if (isCurrent)
                {
                    row.background.color = new Color32(66, 52, 26, 235);
                }
                else if (isNext && !isLockedByBoss)
                {
                    row.background.color = new Color32(38, 46, 66, 240);
                }
                else if (isReached)
                {
                    row.background.color = new Color32(24, 30, 42, 220);
                }
                else
                {
                    row.background.color = new Color32(18, 21, 31, 215);
                }
            }

            if (row.accentBar != null)
            {
                if (isCurrent) row.accentBar.color = TimeKnightUITheme.BrassBright;
                else if (isReached) row.accentBar.color = new Color32(74, 222, 128, 220);
                else if (isNext && !isLockedByBoss) row.accentBar.color = TimeKnightUITheme.EnergyFill;
                else if (isLockedByBoss) row.accentBar.color = new Color32(140, 52, 56, 180);
                else row.accentBar.color = TimeKnightUITheme.BrassDim;
            }
        }
    }

    public bool TryPerformUpgrade()
    {
        // Quy tắc bắt buộc: chỉ cho phép cường hóa khi đang ngồi tại ghế Checkpoint
        if (!SitSpot.IsPlayerAtCheckpoint)
        {
            PlayClip(upgradeBlockedClip);
            RefreshView();
            return false;
        }

        if (!SlumWorldState.TryUpgradePlayerLevel(out string reason))
        {
            PlayClip(upgradeBlockedClip);
            if (!string.IsNullOrEmpty(reason) && statusSubtitleText != null)
            {
                statusSubtitleText.text = reason;
            }
            return false;
        }

        PlayerHealth playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.HealFull();
        }

        PlayClip(upgradeSuccessClip);
        RefreshView();

        if (gameObject.activeInHierarchy && pulseTargetRect != null)
        {
            if (popCoroutine != null) StopCoroutine(popCoroutine);
            popCoroutine = StartCoroutine(UpgradePulseRoutine());
        }

        if (GameplayHUDController.Instance != null)
        {
            int lv = SlumWorldState.PlayerLevel;
            int hp = Mathf.RoundToInt(SlumWorldState.GetMaxHealthForLevel(lv));
            int dmg = SlumWorldState.GetBaseDamageForLevel(lv);
            GameplayHUDController.Instance.ShowNotification(
                $"CƯỜNG HÓA THÀNH CÔNG · LV.{lv}",
                $"Máu tối đa: {hp} HP  ·  Sát thương: {dmg} DMG",
                shardIconSprite);
        }

        return true;
    }

    private void OnUpgradeClicked()
    {
        TryPerformUpgrade();
    }

    private void HandleWorldStateChanged()
    {
        if (IsPageVisible)
        {
            RefreshView();
        }
    }

    private IEnumerator UpgradePulseRoutine()
    {
        float half = 0.08f;
        float t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            float s = Mathf.Lerp(1f, 1.02f, Mathf.Clamp01(t / half));
            if (pulseTargetRect != null) pulseTargetRect.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        t = 0f;
        float back = 0.14f;
        while (t < back)
        {
            t += Time.unscaledDeltaTime;
            float s = Mathf.Lerp(1.02f, 1f, Mathf.Clamp01(t / back));
            if (pulseTargetRect != null) pulseTargetRect.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        if (pulseTargetRect != null) pulseTargetRect.localScale = Vector3.one;
        popCoroutine = null;
    }

    private void PlayClip(AudioClip clip)
    {
        if (upgradeSuccessClip == null) upgradeSuccessClip = SFXManager.GetClip("sfx_ui_upgrade_ok");
        if (upgradeBlockedClip == null) upgradeBlockedClip = SFXManager.GetClip("sfx_ui_upgrade_blocked");
        AudioClip resolved = clip != null ? clip : upgradeSuccessClip;
        if (resolved == null) return;
        if (uiAudioSource != null) uiAudioSource.PlayOneShot(resolved, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(resolved);
    }

    [ContextMenu("Test: Add +200 Time Shards")]
    private void DebugAdd200Shards()
    {
        SlumWorldState.AddTimeShards(200);
    }

    [ContextMenu("Test: Defeat Boss 1 (Unlock Lv.7)")]
    private void DebugUnlockBoss1()
    {
        SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.SlumsGolem);
    }

    [ContextMenu("Test: Defeat Boss 2 (Unlock Lv.10)")]
    private void DebugUnlockBoss2()
    {
        SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.FactoryMech);
    }
}
