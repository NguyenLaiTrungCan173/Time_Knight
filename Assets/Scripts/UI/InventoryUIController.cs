using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Controls the Dark Clockpunk Inventory overlay in GameplayUI.prefab.
/// Displays:
/// - Player Level & core stats (Level crest, progress bar, HP, Time Shards)
/// - Equipped Tool slots (placeholder-ready for the upcoming Tool system)
/// - Collected Items grid (Keys, Silver Cogs, future collectibles) with filter tabs & Detail Inspector
/// Opens/closes on I or Tab; ESC closes cleanly without triggering PauseMenu on the same frame.
/// </summary>
public class InventoryUIController : MonoBehaviour
{
    public enum InventoryPage
    {
        Bag,
        Upgrade
    }

    public enum ItemFilter
    {
        All,
        KeyItems,
        Other
    }

    [Serializable]
    public class ToolSlotView
    {
        public Button button;
        public Image background;
        public Image icon;
        public TMP_Text slotLabelText;
        public TMP_Text toolNameText;
        public TMP_Text statusBadgeText;
    }

    [Serializable]
    public class ItemSlotView
    {
        public Button button;
        public Image background;
        public Image icon;
        public TMP_Text nameText;
        public TMP_Text quantityText;
        public TMP_Text tagText;
    }

    public static InventoryUIController Instance { get; private set; }
    public static bool IsAnyOpen => Instance != null && Instance.IsOpen;
    public static bool WasClosedByEscapeThisFrame => Instance != null && Instance.closedByEscapeFrame == Time.frameCount;

    [Header("Root & Controls")]
    [SerializeField] private GameObject inventoryOverlayRoot;
    [SerializeField] private Button closeButton;

    [Header("Inventory Page Tabs (Hành Trang / Cường Hóa)")]
    [SerializeField] private GameObject bagPageRoot;
    [SerializeField] private GameObject upgradePageRoot;
    [SerializeField] private Button tabBagButton;
    [SerializeField] private Image tabBagBackground;
    [SerializeField] private TMP_Text tabBagLabelText;
    [SerializeField] private Button tabUpgradeButton;
    [SerializeField] private Image tabUpgradeBackground;
    [SerializeField] private TMP_Text tabUpgradeLabelText;
    [SerializeField] private TMP_Text headerTitleText;
    [SerializeField] private TMP_Text headerSubtitleText;
    [SerializeField] private CheckpointUpgradeUIController upgradePageController;

    [Header("Player Level & Stats Card")]
    [SerializeField] private TMP_Text levelBadgeText;
    [SerializeField] private TMP_Text levelTitleText;
    [SerializeField] private TMP_Text levelSubtitleText;
    [SerializeField] private Image levelProgressFill;
    [SerializeField] private TMP_Text healthStatText;
    [SerializeField] private TMP_Text shardsStatText;

    [Header("Equipped Tools Section (3 Placeholder Slots)")]
    [SerializeField] private ToolSlotView[] toolSlots;

    [Header("Collected Items Section")]
    [SerializeField] private TMP_Text itemCountSummaryText;
    [SerializeField] private Button filterAllButton;
    [SerializeField] private Button filterKeysButton;
    [SerializeField] private Button filterOtherButton;
    [SerializeField] private ItemSlotView[] itemSlots;

    [Header("Detail Inspector Panel")]
    [SerializeField] private Image detailIcon;
    [SerializeField] private TMP_Text detailTitleText;
    [SerializeField] private TMP_Text detailMetaText;
    [SerializeField] private TMP_Text detailDescriptionText;
    [SerializeField] private Button equipActionButton;
    [SerializeField] private Image equipActionButtonBg;
    [SerializeField] private TMP_Text equipActionButtonText;

    [Header("Icon Registry")]
    [SerializeField] private Sprite iconKey1;
    [SerializeField] private Sprite iconKey2;
    [SerializeField] private Sprite iconSilverCog;
    [SerializeField] private Sprite iconTimeShard;
    [SerializeField] private Sprite iconHourglass;
    [SerializeField] private Sprite iconClockNeedle;
    [SerializeField] private Sprite iconCountdownWatch;
    [SerializeField] private Sprite iconReflectMirror;
    [SerializeField] private Sprite iconAcidBomb;

    [Header("Audio Hooks (Optional)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip toggleClip;
    [SerializeField] private AudioClip selectClip;

    private readonly List<SlumWorldState.InventoryItemEntry> filteredItems = new List<SlumWorldState.InventoryItemEntry>();
    private readonly Dictionary<string, Sprite> runtimeIcons = new Dictionary<string, Sprite>();

    private InventoryPage currentPage = InventoryPage.Bag;
    private ItemFilter currentFilter = ItemFilter.All;
    private int selectedItemIndex = -1;
    private int selectedToolIndex = -1;
    private int closedByEscapeFrame = -1;
    private float lastItemClickTime = -10f;
    private int lastClickedItemIndex = -1;

    public bool IsOpen { get; private set; }
    public InventoryPage CurrentPage => currentPage;

    private void Awake()
    {
        Instance = this;
        EnsureEventSystem();
        if (upgradePageController == null) upgradePageController = GetComponent<CheckpointUpgradeUIController>();
        EnsureEquipActionButton();
        EnsureCleanFilterLabels();
        BindEvents();
        SetOpen(false, playSound: false);
    }

    private static void EnsureEventSystem()
    {
        EventSystem existing = EventSystem.current != null
            ? EventSystem.current
            : FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include);

        if (existing == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            existing = esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();
            return;
        }

        if (!existing.gameObject.activeSelf) existing.gameObject.SetActive(true);
        if (existing.GetComponent<InputSystemUIInputModule>() == null)
        {
            StandaloneInputModule legacy = existing.GetComponent<StandaloneInputModule>();
            if (legacy != null) Destroy(legacy);
            existing.gameObject.AddComponent<InputSystemUIInputModule>();
        }
    }

    private void EnsureCleanFilterLabels()
    {
        SetButtonLabel(filterAllButton, "Tất cả");
        SetButtonLabel(filterKeysButton, "Nhiệm vụ");
        SetButtonLabel(filterOtherButton, "Trang bị");
    }

    private static void SetButtonLabel(Button btn, string label)
    {
        if (btn == null) return;
        TMP_Text t = btn.GetComponentInChildren<TMP_Text>(true);
        if (t != null) t.text = label;
    }

    private void EnsureEquipActionButton()
    {
        if (equipActionButton != null) return;
        if (detailTitleText == null) return;
        Transform detailPanel = detailTitleText.transform.parent;
        if (detailPanel == null) return;

        Transform existing = detailPanel.Find("EquipActionButton");
        if (existing != null)
        {
            equipActionButton = existing.GetComponent<Button>();
            equipActionButtonBg = existing.GetComponent<Image>();
            equipActionButtonText = existing.GetComponentInChildren<TMP_Text>(true);
            return;
        }

        GameObject btnObj = new GameObject("EquipActionButton");
        btnObj.transform.SetParent(detailPanel, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-18f, -18f);
        rt.sizeDelta = new Vector2(190f, 46f);

        equipActionButtonBg = btnObj.AddComponent<Image>();
        equipActionButtonBg.color = TimeKnightUITheme.BrassGold;
        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.98f, 0.85f, 0.52f, 0.85f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        equipActionButton = btnObj.AddComponent<Button>();
        equipActionButton.targetGraphic = equipActionButtonBg;

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(8f, 2f);
        trt.offsetMax = new Vector2(-8f, -2f);

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.font = detailTitleText.font;
        tmp.fontSize = 17;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = TimeKnightUITheme.TextOnGold;
        equipActionButtonText = tmp;

        // Thu gọn chiều rộng tiêu đề để không chạm nút Trang bị
        RectTransform titleRt = detailTitleText.rectTransform;
        if (titleRt.sizeDelta.x > 410f) titleRt.sizeDelta = new Vector2(400f, titleRt.sizeDelta.y);
        if (detailMetaText != null && detailMetaText.rectTransform.sizeDelta.x > 410f)
            detailMetaText.rectTransform.sizeDelta = new Vector2(400f, detailMetaText.rectTransform.sizeDelta.y);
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
        if (IsOpen && (PauseMenuController.Instance == null || !PauseMenuController.Instance.IsPaused))
        {
            Time.timeScale = 1f;
        }
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        bool pauseActive = PauseMenuController.Instance != null && PauseMenuController.Instance.IsPaused;
        if (pauseActive || DeathScreenUIController.IsAnyOpen) return;
        if (StoryCutsceneController.IsAnyPlaying || StoryCutsceneController.WasSkippedByEscapeThisFrame || EndingController.IsAnyShowing) return;

        if (Keyboard.current.bKey.wasPressedThisFrame ||
            Keyboard.current.iKey.wasPressedThisFrame ||
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            SetOpen(!IsOpen, playSound: true);
            return;
        }

        if (IsOpen)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SetPage(InventoryPage.Bag, playSound: true);
                return;
            }
            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SetPage(InventoryPage.Upgrade, playSound: true);
                return;
            }
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                closedByEscapeFrame = Time.frameCount;
                SetOpen(false, playSound: true);
            }
        }
    }

    private void BindEvents()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => SetOpen(false, playSound: true));
        }

        if (tabBagButton != null)
        {
            tabBagButton.onClick.AddListener(() => SetPage(InventoryPage.Bag, playSound: true));
        }
        if (tabUpgradeButton != null)
        {
            tabUpgradeButton.onClick.AddListener(() => SetPage(InventoryPage.Upgrade, playSound: true));
        }

        if (filterAllButton != null)
        {
            filterAllButton.onClick.AddListener(() => SetFilter(ItemFilter.All));
        }
        if (filterKeysButton != null)
        {
            filterKeysButton.onClick.AddListener(() => SetFilter(ItemFilter.KeyItems));
        }
        if (filterOtherButton != null)
        {
            filterOtherButton.onClick.AddListener(() => SetFilter(ItemFilter.Other));
        }

        if (equipActionButton != null)
        {
            equipActionButton.onClick.AddListener(HandleEquipActionClicked);
        }

        if (toolSlots != null)
        {
            for (int i = 0; i < toolSlots.Length; i++)
            {
                int slotIdx = i;
                if (toolSlots[i] != null && toolSlots[i].button != null)
                {
                    toolSlots[i].button.onClick.AddListener(() => SelectToolSlot(slotIdx));
                }
            }
        }

        if (itemSlots != null)
        {
            for (int i = 0; i < itemSlots.Length; i++)
            {
                int slotIdx = i;
                if (itemSlots[i] != null && itemSlots[i].button != null)
                {
                    itemSlots[i].button.onClick.AddListener(() => SelectItemSlot(slotIdx));
                }
            }
        }
    }

    public void RegisterIcon(string iconKey, Sprite sprite)
    {
        if (string.IsNullOrEmpty(iconKey) || sprite == null) return;
        runtimeIcons[iconKey] = sprite;
        if (IsOpen) RefreshAll();
    }

    public void SetOpen(bool open, bool playSound = true)
    {
        IsOpen = open;

        if (inventoryOverlayRoot != null)
        {
            inventoryOverlayRoot.SetActive(open);
        }

        bool pauseActive = PauseMenuController.Instance != null && PauseMenuController.Instance.IsPaused;
        if (!pauseActive)
        {
            Time.timeScale = open ? 0f : 1f;
        }

        if (open)
        {
            SlumWorldState.SyncEquipmentInventoryEntries(notify: false);
            selectedToolIndex = -1;
            selectedItemIndex = -1;
            SetPage(currentPage, playSound: false);
            RefreshAll();
            if (currentPage == InventoryPage.Bag)
            {
                AutoSelectDefaultEntry();
            }

            if (EventSystem.current != null && closeButton != null && currentPage == InventoryPage.Bag)
            {
                EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
            }
        }

        if (playSound) PlayClip(toggleClip);
    }

    public void SetPage(InventoryPage page, bool playSound = true)
    {
        currentPage = page;
        bool isBag = page == InventoryPage.Bag;

        if (bagPageRoot != null) bagPageRoot.SetActive(isBag);
        if (upgradePageRoot != null) upgradePageRoot.SetActive(!isBag);

        UpdatePageTabsVisual();

        if (isBag)
        {
            RefreshAll();
            AutoSelectDefaultEntry();
        }
        else if (upgradePageController != null)
        {
            upgradePageController.OnPageShown();
        }

        if (playSound) PlayClip(selectClip);
    }

    private void UpdatePageTabsVisual()
    {
        bool isBag = currentPage == InventoryPage.Bag;
        bool atCheckpoint = SitSpot.IsPlayerAtCheckpoint;

        if (tabBagBackground != null)
        {
            tabBagBackground.color = isBag ? TimeKnightUITheme.BrassGold : new Color32(28, 34, 48, 240);
        }
        if (tabBagLabelText != null)
        {
            tabBagLabelText.text = "[1] HÀNH TRANG";
            tabBagLabelText.color = isBag ? TimeKnightUITheme.TextOnGold : TimeKnightUITheme.TextSecondary;
        }

        if (tabUpgradeBackground != null)
        {
            tabUpgradeBackground.color = !isBag ? TimeKnightUITheme.BrassGold : new Color32(28, 34, 48, 240);
        }
        if (tabUpgradeLabelText != null)
        {
            tabUpgradeLabelText.text = atCheckpoint ? "[2] CƯỜNG HÓA  ·  OK" : "[2] CƯỜNG HÓA";
            tabUpgradeLabelText.color = !isBag
                ? TimeKnightUITheme.TextOnGold
                : (atCheckpoint ? TimeKnightUITheme.BrassBright : TimeKnightUITheme.TextSecondary);
        }

        if (headerTitleText != null)
        {
            headerTitleText.text = isBag ? "HÀNH TRANG HIỆP SĨ" : "CƯỜNG HÓA THỜI GIAN";
        }
        if (headerSubtitleText != null)
        {
            headerSubtitleText.text = isBag
                ? "Quản lý chỉ số, công cụ đồng hồ và vật phẩm thu thập"
                : (atCheckpoint
                    ? "Đang ngồi tại ghế Checkpoint · Dùng Mảnh Thời Gian để cường hóa"
                    : "Chế độ xem · Ngồi vào ghế Checkpoint [F] để mở khóa cường hóa");
        }
    }

    public void SetFilter(ItemFilter filter)
    {
        currentFilter = filter;
        selectedToolIndex = -1;
        selectedItemIndex = -1;
        RefreshItemsSection();
        AutoSelectDefaultEntry();
        PlayClip(selectClip);
    }

    private void HandleWorldStateChanged()
    {
        if (IsOpen)
        {
            RefreshAll();
        }
    }

    public void RefreshAll()
    {
        UpdatePageTabsVisual();
        RefreshPlayerStats();
        RefreshToolSlots();
        RefreshItemsSection();
        RefreshDetailPanel();
        if (currentPage == InventoryPage.Upgrade && upgradePageController != null)
        {
            upgradePageController.RefreshView();
        }
    }

    private void RefreshPlayerStats()
    {
        int level = SlumWorldState.PlayerLevel;
        if (levelBadgeText != null)
        {
            levelBadgeText.text = $"LV.{level}";
        }

        if (levelTitleText != null)
        {
            levelTitleText.text = "HIỆP SĨ THỜI GIAN";
        }

        if (levelSubtitleText != null)
        {
            levelSubtitleText.text = $"Cấp độ {level} / 10  ·  {GetLevelTitle(level)}";
        }

        if (levelProgressFill != null)
        {
            levelProgressFill.fillAmount = Mathf.Clamp01(level / 10f);
        }

        float maxHp = SlumWorldState.GetMaxHealthForLevel(level);
        float curHp = maxHp;
        if (GameplayHUDController.Instance != null)
        {
            curHp = GameplayHUDController.Instance.CurrentHealth;
            maxHp = GameplayHUDController.Instance.MaxHealth;
        }

        if (healthStatText != null)
        {
            int maxHearts = Mathf.Max(1, Mathf.RoundToInt(maxHp / 20f));
            healthStatText.text = $"Máu: {Mathf.CeilToInt(curHp)}/{Mathf.CeilToInt(maxHp)} ({maxHearts} Tim)";
        }

        if (shardsStatText != null)
        {
            shardsStatText.text = $"Mảnh TG: {SlumWorldState.TimeShards}";
        }
    }

    private void RefreshToolSlots()
    {
        if (toolSlots == null) return;
        IReadOnlyList<SlumWorldState.EquippedToolSlot> tools = SlumWorldState.EquippedTools;

        for (int i = 0; i < toolSlots.Length; i++)
        {
            ToolSlotView view = toolSlots[i];
            if (view == null) continue;

            // Chỉ sử dụng đúng 2 ô trang bị theo thiết kế: 0 = Chủ động [R], 1 = Bị động (Nội tại)
            bool slotActive = i < tools.Count;
            if (view.button != null) view.button.gameObject.SetActive(slotActive);
            if (!slotActive) continue;

            SlumWorldState.EquippedToolSlot data = tools[i];
            bool equipped = data != null && data.IsEquipped;
            bool selected = selectedToolIndex == i;
            bool isActiveSlot = i == 0;

            if (view.slotLabelText != null)
            {
                view.slotLabelText.text = data != null ? data.SlotLabel : (isActiveSlot ? "TRANG BỊ CHỦ ĐỘNG [R]" : "TRANG BỊ BỊ ĐỘNG (NỘI TẠI)");
                view.slotLabelText.color = isActiveSlot
                    ? (equipped ? new Color(0.82f, 0.56f, 0.98f, 1f) : TimeKnightUITheme.TextMuted)
                    : (equipped ? TimeKnightUITheme.BrassBright : TimeKnightUITheme.TextMuted);
            }

            if (view.toolNameText != null)
            {
                view.toolNameText.text = data != null ? data.ToolName : "Chưa trang bị";
                view.toolNameText.color = equipped ? TimeKnightUITheme.TextPrimary : TimeKnightUITheme.TextSecondary;
            }

            if (view.statusBadgeText != null)
            {
                view.statusBadgeText.text = equipped
                    ? (isActiveSlot ? "ĐANG DÙNG [R]" : "ĐANG KÍCH HOẠT")
                    : "TRỐNG";
                view.statusBadgeText.color = equipped
                    ? (isActiveSlot ? new Color(0.42f, 0.94f, 0.98f, 1f) : new Color(0.56f, 0.96f, 0.70f, 1f))
                    : TimeKnightUITheme.TextMuted;
            }

            if (view.icon != null)
            {
                Sprite resolved = equipped && data != null ? ResolveIcon(data.IconKey) : iconHourglass;
                view.icon.sprite = resolved;
                view.icon.preserveAspect = true;
                view.icon.enabled = resolved != null;
                view.icon.color = equipped ? Color.white : new Color32(104, 116, 138, 90);
            }

            if (view.background != null)
            {
                if (selected)
                {
                    view.background.color = new Color32(98, 70, 30, 252);
                }
                else if (equipped)
                {
                    view.background.color = isActiveSlot
                        ? new Color32(42, 34, 62, 248)
                        : new Color32(34, 48, 42, 248);
                }
                else
                {
                    view.background.color = TimeKnightUITheme.SlotLockedBg;
                }
            }
        }
    }

    private void RefreshItemsSection()
    {
        filteredItems.Clear();
        IReadOnlyList<SlumWorldState.InventoryItemEntry> allItems = SlumWorldState.InventoryItems;
        for (int i = 0; i < allItems.Count; i++)
        {
            SlumWorldState.InventoryItemEntry entry = allItems[i];
            if (entry == null) continue;
            bool isEquipment = entry.Category == SlumWorldState.InventoryCategory.ActiveTool
                || entry.Category == SlumWorldState.InventoryCategory.PassiveRelic;
            // Giữ trang bị Chủ động hiện trong túi ngay cả khi tạm hết lượt (x0)
            if (!isEquipment && entry.Quantity <= 0) continue;

            bool match = currentFilter == ItemFilter.All
                || (currentFilter == ItemFilter.KeyItems && !isEquipment)
                || (currentFilter == ItemFilter.Other && isEquipment);

            if (match)
            {
                filteredItems.Add(entry);
            }
        }

        UpdateFilterButtonVisual(filterAllButton, currentFilter == ItemFilter.All);
        UpdateFilterButtonVisual(filterKeysButton, currentFilter == ItemFilter.KeyItems);
        UpdateFilterButtonVisual(filterOtherButton, currentFilter == ItemFilter.Other);

        int capacity = itemSlots != null ? itemSlots.Length : 12;
        if (itemCountSummaryText != null)
        {
            itemCountSummaryText.text = $"{filteredItems.Count} / {capacity} Ô";
        }

        if (selectedItemIndex >= filteredItems.Count)
        {
            selectedItemIndex = filteredItems.Count > 0 ? 0 : -1;
        }

        if (itemSlots == null) return;

        for (int i = 0; i < itemSlots.Length; i++)
        {
            ItemSlotView view = itemSlots[i];
            if (view == null) continue;

            bool hasItem = i < filteredItems.Count;
            bool selected = hasItem && selectedToolIndex < 0 && selectedItemIndex == i;

            if (view.button != null)
            {
                view.button.interactable = hasItem;
            }

            if (hasItem)
            {
                SlumWorldState.InventoryItemEntry item = filteredItems[i];
                Sprite sprite = ResolveIcon(item.IconKey);
                bool isEquippedNow = IsInventoryEntryEquipped(item);

                if (view.icon != null)
                {
                    view.icon.sprite = sprite;
                    view.icon.preserveAspect = true;
                    view.icon.enabled = sprite != null;
                    view.icon.color = Color.white;
                }

                if (view.nameText != null)
                {
                    view.nameText.text = item.DisplayName;
                    view.nameText.color = selected
                        ? TimeKnightUITheme.BrassBright
                        : (isEquippedNow ? new Color(0.68f, 0.98f, 0.80f, 1f) : TimeKnightUITheme.TextPrimary);
                }

                if (view.quantityText != null)
                {
                    if (item.Category == SlumWorldState.InventoryCategory.PassiveRelic)
                    {
                        view.quantityText.text = isEquippedNow ? "ON" : "";
                        view.quantityText.color = new Color(0.55f, 0.96f, 0.68f, 1f);
                    }
                    else
                    {
                        view.quantityText.text = $"x{item.Quantity}";
                        view.quantityText.color = item.Quantity > 0 ? TimeKnightUITheme.BrassGold : new Color(0.95f, 0.45f, 0.45f, 1f);
                    }
                }

                if (view.tagText != null)
                {
                    if (isEquippedNow)
                    {
                        view.tagText.text = item.Category == SlumWorldState.InventoryCategory.ActiveTool ? "GẮN [R]" : "KÍCH HOẠT";
                        view.tagText.color = new Color(0.48f, 0.96f, 0.78f, 1f);
                    }
                    else
                    {
                        view.tagText.text = GetShortCategoryTag(item.Category);
                        view.tagText.color = item.Category == SlumWorldState.InventoryCategory.ActiveTool
                            ? new Color(0.88f, 0.56f, 0.96f, 1f)
                            : (item.Category == SlumWorldState.InventoryCategory.PassiveRelic
                                ? TimeKnightUITheme.BrassBright
                                : (item.Category == SlumWorldState.InventoryCategory.KeyItem
                                    ? TimeKnightUITheme.BrassBright
                                    : TimeKnightUITheme.EnergyFill));
                    }
                }

                if (view.background != null)
                {
                    if (selected)
                    {
                        view.background.color = new Color32(98, 70, 30, 252);
                    }
                    else if (isEquippedNow)
                    {
                        view.background.color = new Color32(34, 58, 50, 248);
                    }
                    else
                    {
                        view.background.color = TimeKnightUITheme.SlotUnlockedBg;
                    }
                }
            }
            else
            {
                if (view.icon != null)
                {
                    view.icon.sprite = null;
                    view.icon.enabled = false;
                }
                if (view.nameText != null)
                {
                    view.nameText.text = "Trống";
                    view.nameText.color = new Color32(72, 82, 102, 130);
                }
                if (view.quantityText != null)
                {
                    view.quantityText.text = string.Empty;
                }
                if (view.tagText != null)
                {
                    view.tagText.text = string.Empty;
                }
                if (view.background != null)
                {
                    view.background.color = TimeKnightUITheme.SlotLockedBg;
                }
            }
        }
    }

    private static bool IsInventoryEntryEquipped(SlumWorldState.InventoryItemEntry entry)
    {
        if (entry == null) return false;
        if (!SlumWorldState.TryParseEquipmentId(entry.Id, out var activeTool, out var passiveRelic))
            return false;
        if (activeTool != GameplayHUDController.ActiveItemType.None)
            return SlumWorldState.EquippedActiveTool == activeTool;
        if (passiveRelic != SlumWorldState.PassiveRelicType.None)
            return SlumWorldState.EquippedPassiveRelic == passiveRelic;
        return false;
    }

    private void SelectToolSlot(int index)
    {
        if (index < 0 || index >= SlumWorldState.EquippedTools.Count) return;
        selectedToolIndex = index;
        selectedItemIndex = -1;
        RefreshToolSlots();
        RefreshItemsSection();
        RefreshDetailPanel();
        PlayClip(selectClip);
    }

    private void SelectItemSlot(int index)
    {
        if (index < 0 || index >= filteredItems.Count) return;
        float now = Time.unscaledTime;
        bool isDoubleClick = (selectedToolIndex < 0 && selectedItemIndex == index && lastClickedItemIndex == index && now - lastItemClickTime <= 0.35f);
        lastClickedItemIndex = index;
        lastItemClickTime = now;

        selectedToolIndex = -1;
        selectedItemIndex = index;
        if (isDoubleClick)
        {
            HandleEquipActionClicked();
            return;
        }
        RefreshToolSlots();
        RefreshItemsSection();
        RefreshDetailPanel();
        PlayClip(selectClip);
    }

    private void HandleEquipActionClicked()
    {
        if (selectedToolIndex >= 0 && selectedToolIndex < SlumWorldState.EquippedTools.Count)
        {
            SlumWorldState.EquippedToolSlot slot = SlumWorldState.EquippedTools[selectedToolIndex];
            if (slot != null && slot.IsEquipped)
            {
                if (selectedToolIndex == 0) SlumWorldState.UnequipActiveTool();
                else if (selectedToolIndex == 1) SlumWorldState.UnequipPassiveRelic();
                SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
                RefreshAll();
                PlayClip(selectClip);
            }
            return;
        }

        if (selectedItemIndex >= 0 && selectedItemIndex < filteredItems.Count)
        {
            SlumWorldState.InventoryItemEntry entry = filteredItems[selectedItemIndex];
            if (entry == null) return;

            if (SlumWorldState.TryParseMemoryShardBossId(entry.Id, out var memoryBoss))
            {
                PlayClip(selectClip);
                SetOpen(false, playSound: false);
                StoryCutsceneController.EnsureInstance().PlayBossMemory(memoryBoss);
                return;
            }

            if (!SlumWorldState.TryParseEquipmentId(entry.Id, out var activeTool, out var passiveRelic))
                return;

            if (activeTool != GameplayHUDController.ActiveItemType.None)
            {
                if (SlumWorldState.EquippedActiveTool == activeTool)
                    SlumWorldState.UnequipActiveTool();
                else
                    SlumWorldState.EquipActiveTool(activeTool);
            }
            else if (passiveRelic != SlumWorldState.PassiveRelicType.None)
            {
                if (SlumWorldState.EquippedPassiveRelic == passiveRelic)
                    SlumWorldState.UnequipPassiveRelic();
                else
                    SlumWorldState.EquipPassiveRelic(passiveRelic);
            }

            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
            RefreshAll();
            PlayClip(selectClip);
        }
    }

    private void AutoSelectDefaultEntry()
    {
        if (filteredItems.Count > 0)
        {
            selectedToolIndex = -1;
            selectedItemIndex = 0;
        }
        else if (SlumWorldState.EquippedTools.Count > 0)
        {
            selectedToolIndex = 0;
            selectedItemIndex = -1;
        }
        else
        {
            selectedToolIndex = -1;
            selectedItemIndex = -1;
        }

        RefreshToolSlots();
        RefreshItemsSection();
        RefreshDetailPanel();
    }

    private void SetEquipButtonState(bool visible, string label, bool isUnequipStyle)
    {
        if (equipActionButton == null) return;
        equipActionButton.gameObject.SetActive(visible);
        if (!visible) return;
        if (equipActionButtonText != null)
        {
            equipActionButtonText.text = label;
            equipActionButtonText.color = isUnequipStyle ? Color.white : TimeKnightUITheme.TextOnGold;
        }
        if (equipActionButtonBg != null)
        {
            equipActionButtonBg.color = isUnequipStyle
                ? new Color(0.46f, 0.17f, 0.20f, 1f)
                : TimeKnightUITheme.BrassGold;
        }
    }

    private void RefreshDetailPanel()
    {
        if (selectedToolIndex >= 0 && selectedToolIndex < SlumWorldState.EquippedTools.Count)
        {
            SlumWorldState.EquippedToolSlot tool = SlumWorldState.EquippedTools[selectedToolIndex];
            Sprite sp = tool.IsEquipped ? ResolveIcon(tool.IconKey) : iconHourglass;
            if (detailIcon != null)
            {
                detailIcon.sprite = sp;
                detailIcon.preserveAspect = true;
                detailIcon.enabled = sp != null;
                detailIcon.color = tool.IsEquipped ? Color.white : new Color32(132, 144, 166, 130);
            }
            if (detailTitleText != null)
            {
                detailTitleText.text = tool.IsEquipped ? tool.ToolName : $"{tool.SlotLabel} - Trống";
            }
            if (detailMetaText != null)
            {
                detailMetaText.text = tool.IsEquipped
                    ? $"{tool.SlotLabel}  ·  ĐANG KÍCH HOẠT"
                    : $"{tool.SlotLabel}  ·  CHỌN TRANG BỊ TRONG LƯỚI ĐỂ GẮN";
            }
            if (detailDescriptionText != null)
            {
                detailDescriptionText.text = tool.Description;
            }
            SetEquipButtonState(tool.IsEquipped, "GỠ TRANG BỊ", isUnequipStyle: true);
            return;
        }

        if (selectedItemIndex >= 0 && selectedItemIndex < filteredItems.Count)
        {
            SlumWorldState.InventoryItemEntry item = filteredItems[selectedItemIndex];
            Sprite sp = ResolveIcon(item.IconKey);
            if (detailIcon != null)
            {
                detailIcon.sprite = sp;
                detailIcon.preserveAspect = true;
                detailIcon.enabled = sp != null;
                detailIcon.color = Color.white;
            }
            if (detailTitleText != null)
            {
                detailTitleText.text = item.DisplayName;
            }

            bool isEquipItem = SlumWorldState.TryParseEquipmentId(item.Id, out var activeTool, out var passiveRelic);
            bool isEquipped = IsInventoryEntryEquipped(item);

            if (detailMetaText != null)
            {
                if (activeTool != GameplayHUDController.ActiveItemType.None)
                {
                    string stateStr = isEquipped ? "ĐANG TRANG BỊ [R]" : "CHƯA TRANG BỊ";
                    detailMetaText.text = $"TRANG BỊ CHỦ ĐỘNG  ·  Còn x{item.Quantity}  ·  {stateStr}";
                }
                else if (passiveRelic != SlumWorldState.PassiveRelicType.None)
                {
                    string stateStr = isEquipped ? "ĐANG KÍCH HOẠT" : "CHƯA TRANG BỊ (KHÔNG KÍCH HOẠT)";
                    detailMetaText.text = $"TRANG BỊ BỊ ĐỘNG  ·  {stateStr}";
                }
                else
                {
                    detailMetaText.text = $"{GetCategoryDisplayName(item.Category)}  ·  Số lượng: x{item.Quantity}";
                }
            }
            if (detailDescriptionText != null)
            {
                detailDescriptionText.text = item.Description;
            }

            if (isEquipItem)
            {
                string btnLabel = isEquipped
                    ? "GỠ TRANG BỊ"
                    : (activeTool != GameplayHUDController.ActiveItemType.None ? "TRANG BỊ [R]" : "TRANG BỊ NỘI TẠI");
                SetEquipButtonState(true, btnLabel, isUnequipStyle: isEquipped);
            }
            else if (SlumWorldState.TryParseMemoryShardBossId(item.Id, out _))
            {
                SetEquipButtonState(true, "XEM LẠI KÝ ỨC", isUnequipStyle: false);
            }
            else
            {
                SetEquipButtonState(false, string.Empty, false);
            }
            return;
        }

        // Empty bag fallback
        if (detailIcon != null)
        {
            detailIcon.sprite = iconHourglass;
            detailIcon.preserveAspect = true;
            detailIcon.enabled = iconHourglass != null;
            detailIcon.color = new Color32(104, 116, 138, 140);
        }
        if (detailTitleText != null)
        {
            detailTitleText.text = "Chưa có vật phẩm nào";
        }
        if (detailMetaText != null)
        {
            detailMetaText.text = "HÀNH TRANG TRỐNG";
        }
        if (detailDescriptionText != null)
        {
            detailDescriptionText.text = "Nhân vật có thể trang bị tối đa 1 Trang bị Chủ động [R] và 1 Trang bị Bị động. Chỉ trang bị đang gắn vào ô mới có thể sử dụng hoặc kích hoạt.";
        }
        SetEquipButtonState(false, string.Empty, false);
    }

    private Sprite ResolveIcon(string iconKey)
    {
        if (string.IsNullOrEmpty(iconKey)) return iconHourglass;
        if (runtimeIcons.TryGetValue(iconKey, out Sprite custom) && custom != null) return custom;

        ToolIconCatalog catalog = ToolIconCatalog.Instance;
        if (catalog != null)
        {
            Sprite fromCatalog = catalog.GetByKey(iconKey);
            if (fromCatalog != null) return fromCatalog;
        }

        switch (iconKey)
        {
            case "memory_shard_slums":
            {
                Sprite sp = StoryCutsceneController.LoadStorySprite("Art/Story/item_memory_shard_slums");
                if (sp != null) { runtimeIcons[iconKey] = sp; return sp; }
                return iconTimeShard != null ? iconTimeShard : iconHourglass;
            }
            case "memory_shard_factory":
            {
                Sprite sp = StoryCutsceneController.LoadStorySprite("Art/Story/item_memory_shard_factory");
                if (sp != null) { runtimeIcons[iconKey] = sp; return sp; }
                return iconTimeShard != null ? iconTimeShard : iconHourglass;
            }
            case "memory_shard_upper":
            {
                Sprite sp = StoryCutsceneController.LoadStorySprite("Art/Story/item_memory_shard_upper");
                if (sp != null) { runtimeIcons[iconKey] = sp; return sp; }
                return iconTimeShard != null ? iconTimeShard : iconHourglass;
            }
            case "memory_shard_sewers":
            {
                Sprite sp = StoryCutsceneController.LoadStorySprite("Art/Story/item_memory_shard_upper") ?? iconTimeShard;
                if (sp != null) { runtimeIcons[iconKey] = sp; return sp; }
                return iconHourglass;
            }
            case "key1": return iconKey1;
            case "key2": return iconKey2;
            case "silver_cog": return iconSilverCog;
            case "time_shard": return iconTimeShard;
            case "clock_needle": return iconClockNeedle;
            case "countdown_watch": return iconCountdownWatch;
            case "mirror":
            case "reflect_mirror": return iconReflectMirror;
            case "acid_bomb": return iconAcidBomb;
            case "tool_placeholder_main": return iconHourglass;
            case "tool_placeholder_sub": return iconHourglass;
            default: return iconHourglass;
        }
    }

    private static void UpdateFilterButtonVisual(Button btn, bool active)
    {
        if (btn == null) return;
        btn.colors = active ? TimeKnightUITheme.CreateGoldButtonColors() : TimeKnightUITheme.CreateSlateButtonColors();
        TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            label.color = active ? TimeKnightUITheme.TextOnGold : TimeKnightUITheme.TextSecondary;
        }
    }

    private static string GetLevelTitle(int level)
    {
        if (level <= 2) return "Người Đánh Thức Thời Gian";
        if (level <= 4) return "Kỵ Sĩ Phế Liệu";
        if (level <= 6) return "Thợ Giữ Nhịp Đồng Hồ";
        if (level <= 8) return "Chiến Binh Kim Giờ";
        return "Chúa Tể Ký Ức";
    }

    private static string GetShortCategoryTag(SlumWorldState.InventoryCategory category)
    {
        switch (category)
        {
            case SlumWorldState.InventoryCategory.ActiveTool: return "CHỦ ĐỘNG";
            case SlumWorldState.InventoryCategory.PassiveRelic: return "BỊ ĐỘNG";
            case SlumWorldState.InventoryCategory.KeyItem: return "KEY";
            case SlumWorldState.InventoryCategory.Consumable: return "DÙNG";
            default: return "VẬT";
        }
    }

    private static string GetCategoryDisplayName(SlumWorldState.InventoryCategory category)
    {
        switch (category)
        {
            case SlumWorldState.InventoryCategory.ActiveTool: return "TRANG BỊ CHỦ ĐỘNG [R]";
            case SlumWorldState.InventoryCategory.PassiveRelic: return "TRANG BỊ BỊ ĐỘNG";
            case SlumWorldState.InventoryCategory.KeyItem: return "VẬT PHẨM NHIỆM VỤ";
            case SlumWorldState.InventoryCategory.Consumable: return "VẬT PHẨM TIÊU HAO";
            default: return "NGUYÊN LIỆU & LINH KIỆN";
        }
    }

    private void PlayClip(AudioClip clip)
    {
        if (toggleClip == null) toggleClip = SFXManager.GetClip("sfx_ui_toggle");
        if (selectClip == null) selectClip = SFXManager.GetClip("sfx_ui_click");
        AudioClip resolved = clip != null ? clip : selectClip;
        if (resolved == null) return;
        if (uiAudioSource != null) uiAudioSource.PlayOneShot(resolved, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(resolved);
    }
}
