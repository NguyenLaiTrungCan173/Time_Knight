using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// NPC Thợ Cơ Khí (Thương Nhân Chợ Đen) tại Khu Ổ Chuột:
/// - Nhấn [F] khi đứng trước gian hàng để mở Cửa Hàng.
/// - Bán trọn bộ 4 Công cụ Chủ động (Kim Giờ, Gương Phản Chiếu, Bom Axit, Đồng Hồ Đếm Ngược),
///   gói nạp đầy công cụ, và trọn bộ 5 Cổ vật Bị động chuẩn GDD.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class BlackMarketShopNPC : MonoBehaviour
{
    [SerializeField] private string npcTitle = "GIAN HÀNG THỢ CƠ KHÍ CHỢ ĐEN";
    [SerializeField] private string npcGreeting = "Mang Mảnh Thời Gian tới đây — ta có đủ mọi công cụ đồng hồ và cổ vật hiếm cho nhóc.";

    [Header("Giá bán Công cụ Chủ động")]
    [SerializeField] private int pack5NeedlesCost = 25;
    [SerializeField] private int reflectMirrorCost = 120;
    [SerializeField] private int acidBombCost = 150;
    [SerializeField] private int countdownWatchCost = 220;
    [SerializeField] private int refillAllCost = 30;

    [Header("Giá bán Cổ vật Bị động")]
    [SerializeField] private int minuteHandCost = 140;
    [SerializeField] private int guardianBellCost = 180;
    [SerializeField] private int accelGearCost = 200;
    [SerializeField] private int cuckooBirdCost = 240;
    [SerializeField] private int ghostCloakCost = 280;

    private TMP_FontAsset uiFont;
    private bool playerInRange;
    private bool shopOpen;
    private GameObject shopCanvasObj;
    private TMP_Text shardsCountText;
    private TMP_Text equipStatusText;
    private TMP_Text statusFeedbackText;
    private readonly List<Action> refreshButtonCallbacks = new List<Action>();

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.size = new Vector2(10f, 5.5f);
            col.offset = new Vector2(0f, 2.5f);
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (shopOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.fKey.wasPressedThisFrame)
            {
                CloseShop();
            }
            return;
        }

        if (!playerInRange || Time.timeScale <= 0f || InventoryUIController.IsAnyOpen) return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            OpenShop();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInRange = true;
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.ShowInteractPrompt("F", "Mở Cửa Hàng Chợ Đen");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInRange = false;
        if (shopOpen) CloseShop();
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.HideInteractPrompt();
    }

    public void OpenShop()
    {
        shopOpen = true;
        Time.timeScale = 0f;
        BuildShopUI();
        RefreshAllUI();
    }

    public void CloseShop()
    {
        shopOpen = false;
        refreshButtonCallbacks.Clear();
        if (shopCanvasObj != null) Destroy(shopCanvasObj);
        Time.timeScale = 1f;
    }

    private void BuyNeedles(int qty, int cost)
    {
        if (!SlumWorldState.TrySpendTimeShards(cost))
        {
            SetFeedback($"Không đủ Mảnh Thời Gian (cần {cost} mảnh)!", new Color(1f, 0.48f, 0.44f, 1f));
            return;
        }
        SlumWorldState.GrantActiveTool(GameplayHUDController.ActiveItemType.ClockNeedle, qty);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        SetFeedback($"Đã mua +{qty} Kim Giờ! (Tổng: x{SlumWorldState.ClockNeedleCount})", new Color(0.55f, 0.96f, 0.68f, 1f));
        RefreshAllUI();
    }

    private void BuyActiveTool(GameplayHUDController.ActiveItemType tool, string displayName, int cost, Func<bool> isOwned)
    {
        if (isOwned())
        {
            if (SlumWorldState.EquippedActiveTool == tool)
            {
                SetFeedback($"{displayName} đang được trang bị sẵn ở ô Chủ động [R].", new Color(0.70f, 0.90f, 1f, 1f));
                return;
            }
            SlumWorldState.EquipActiveTool(tool);
            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
            SetFeedback($"Đã trang bị {displayName} vào ô Chủ động [R]!", new Color(0.55f, 0.88f, 1f, 1f));
            RefreshAllUI();
            return;
        }

        if (!SlumWorldState.TrySpendTimeShards(cost))
        {
            SetFeedback($"Không đủ Mảnh Thời Gian để mua {displayName} (cần {cost} mảnh)!", new Color(1f, 0.48f, 0.44f, 1f));
            return;
        }

        SlumWorldState.GrantActiveTool(tool);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        SetFeedback($"Đã mua {displayName}! Mở Hành trang [B] (hoặc bấm lại) để trang bị vào ô [R].", new Color(0.55f, 0.96f, 0.68f, 1f));
        RefreshAllUI();
    }

    private void BuyPassiveRelic(SlumWorldState.PassiveRelicType relic, string displayName, int cost, Func<bool> isOwned)
    {
        if (isOwned())
        {
            if (SlumWorldState.EquippedPassiveRelic == relic)
            {
                SetFeedback($"{displayName} đang được trang bị & kích hoạt ở ô Bị động.", new Color(0.75f, 0.95f, 0.82f, 1f));
                return;
            }
            SlumWorldState.EquipPassiveRelic(relic);
            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
            SetFeedback($"Đã trang bị & kích hoạt {displayName} vào ô Bị động duy nhất!", new Color(0.55f, 0.96f, 0.72f, 1f));
            RefreshAllUI();
            return;
        }

        if (!SlumWorldState.TrySpendTimeShards(cost))
        {
            SetFeedback($"Không đủ Mảnh Thời Gian để mua {displayName} (cần {cost} mảnh)!", new Color(1f, 0.48f, 0.44f, 1f));
            return;
        }

        SlumWorldState.GrantPassiveRelic(relic);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        SetFeedback($"Đã mua Cổ vật {displayName}! Mở Hành trang [B] (hoặc bấm lại) để trang bị & kích hoạt.", new Color(0.55f, 0.96f, 0.68f, 1f));
        RefreshAllUI();
    }

    private void BuyRefillAll()
    {
        if (!SlumWorldState.TrySpendTimeShards(refillAllCost))
        {
            SetFeedback($"Không đủ {refillAllCost} Mảnh Thời Gian!", new Color(1f, 0.48f, 0.44f, 1f));
            return;
        }
        SlumWorldState.NotifyCheckpointRested();
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        SetFeedback("Đã nạp đầy toàn bộ Công cụ Chủ động & Chuông Bảo Hộ!", new Color(0.55f, 0.96f, 0.68f, 1f));
        RefreshAllUI();
    }

    private void SetFeedback(string msg, Color color)
    {
        if (statusFeedbackText == null) return;
        statusFeedbackText.text = msg;
        statusFeedbackText.color = color;
    }

    private void RefreshAllUI()
    {
        if (shardsCountText != null)
        {
            shardsCountText.text = $"Mảnh Thời Gian: <color=#67F0FF>{SlumWorldState.TimeShards}</color>";
        }
        if (equipStatusText != null)
        {
            string activeLabel = GetToolLabel(SlumWorldState.EquippedActiveTool);
            string passiveLabel = SlumWorldState.GetPassiveRelicDisplayName(SlumWorldState.EquippedPassiveRelic);
            equipStatusText.text = $"Chủ động [R]: {activeLabel}  |  Bị động: {passiveLabel}";
        }
        foreach (Action cb in refreshButtonCallbacks) cb?.Invoke();
    }

    private static string GetToolLabel(GameplayHUDController.ActiveItemType t)
    {
        return t switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => "Kim Giờ",
            GameplayHUDController.ActiveItemType.ReflectMirror => "Gương Phản Chiếu",
            GameplayHUDController.ActiveItemType.AcidBomb => "Bom Axit",
            GameplayHUDController.ActiveItemType.CountdownWatch => "Đồng Hồ Đếm Ngược",
            _ => "Chưa có"
        };
    }

    private void ResolveFont()
    {
        if (uiFont == null)
        {
            uiFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/SegoeUI SDF");
        }
        if (uiFont == null)
        {
            uiFont = TMP_Settings.defaultFontAsset;
        }
    }

    private void BuildShopUI()
    {
        ResolveFont();
        refreshButtonCallbacks.Clear();
        if (shopCanvasObj != null) Destroy(shopCanvasObj);

        shopCanvasObj = new GameObject("BlackMarketShopCanvas");
        Canvas canvas = shopCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 220;
        CanvasScaler scaler = shopCanvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        shopCanvasObj.AddComponent<GraphicRaycaster>();

        // Full-screen dim backdrop
        GameObject dim = new GameObject("Dim");
        dim.transform.SetParent(shopCanvasObj.transform, false);
        RectTransform dimRt = dim.AddComponent<RectTransform>();
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;
        dimRt.offsetMin = Vector2.zero;
        dimRt.offsetMax = Vector2.zero;
        dim.AddComponent<Image>().color = new Color(0.03f, 0.03f, 0.05f, 0.84f);

        // Main two-column shop window (cleanly padded inside 16:9 viewport)
        GameObject win = new GameObject("Window");
        win.transform.SetParent(dim.transform, false);
        RectTransform wRt = win.AddComponent<RectTransform>();
        wRt.anchorMin = new Vector2(0.08f, 0.06f);
        wRt.anchorMax = new Vector2(0.92f, 0.94f);
        wRt.offsetMin = Vector2.zero;
        wRt.offsetMax = Vector2.zero;
        win.AddComponent<Image>().color = new Color(0.08f, 0.07f, 0.10f, 0.98f);

        Outline winBorder = win.AddComponent<Outline>();
        winBorder.effectColor = new Color(0.80f, 0.48f, 0.22f, 0.92f);
        winBorder.effectDistance = new Vector2(3f, -3f);

        VerticalLayoutGroup rootVlg = win.AddComponent<VerticalLayoutGroup>();
        rootVlg.padding = new RectOffset(32, 32, 22, 20);
        rootVlg.spacing = 12f;
        rootVlg.childAlignment = TextAnchor.UpperCenter;
        rootVlg.childControlWidth = true;
        rootVlg.childControlHeight = true;
        rootVlg.childForceExpandWidth = true;
        rootVlg.childForceExpandHeight = false;

        // 1. HEADER BAR (Title + Greeting on left, Currency + Active Tool pill on right)
        BuildHeaderBar(win.transform);

        // 2. COPPER DIVIDER
        AddDivider(win.transform, new Color(0.78f, 0.46f, 0.22f, 0.65f), 2f);

        // 3. TWO-COLUMN ITEM GRID (fills remaining space cleanly without overflow)
        GameObject cols = new GameObject("Columns");
        cols.transform.SetParent(win.transform, false);
        LayoutElement colsLe = cols.AddComponent<LayoutElement>();
        colsLe.flexibleHeight = 1f;
        colsLe.minHeight = 460f;
        HorizontalLayoutGroup hlg = cols.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 22f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        Transform leftCol = CreateColumnPanel(
            cols.transform,
            "CÔNG CỤ CHỦ ĐỘNG   (TRANG BỊ 1 Ô [R])",
            new Color(0.90f, 0.50f, 0.92f, 1f),
            new Color(0.45f, 0.24f, 0.50f, 0.75f));

        Transform rightCol = CreateColumnPanel(
            cols.transform,
            "CỔ VẬT BỊ ĐỘNG   (TRANG BỊ 1 Ô NỘI TẠI)",
            new Color(0.96f, 0.76f, 0.34f, 1f),
            new Color(0.54f, 0.39f, 0.18f, 0.75f));

        ToolIconCatalog icons = ToolIconCatalog.Instance;

        // LEFT COLUMN: ALL 4 ACTIVE TOOLS + REFILL
        AddShopItemCard(
            leftCol,
            icons != null ? icons.clockNeedle : null,
            Color.white,
            () => $"Kim Giờ (+5 cái)",
            () => $"Phi kim gây 12 DMG tầm xa (hiện có x{SlumWorldState.ClockNeedleCount})",
            pack5NeedlesCost,
            () => false,
            () => false,
            () => BuyNeedles(5, pack5NeedlesCost));

        AddShopItemCard(
            leftCol,
            icons != null ? icons.reflectMirror : null,
            Color.white,
            () => "Gương Phản Chiếu",
            () => "5 lần/Checkpoint - Phản xạ tia laser & đạn kẻ địch",
            reflectMirrorCost,
            () => SlumWorldState.OwnsReflectMirror,
            () => SlumWorldState.EquippedActiveTool == GameplayHUDController.ActiveItemType.ReflectMirror,
            () => BuyActiveTool(GameplayHUDController.ActiveItemType.ReflectMirror, "Gương Phản Chiếu", reflectMirrorCost, () => SlumWorldState.OwnsReflectMirror));

        AddShopItemCard(
            leftCol,
            icons != null ? icons.acidBomb : null,
            Color.white,
            () => "Bom Axit",
            () => "3 lần/Checkpoint - Khói axit gây 10 HP/s trong 15 giây",
            acidBombCost,
            () => SlumWorldState.OwnsAcidBomb,
            () => SlumWorldState.EquippedActiveTool == GameplayHUDController.ActiveItemType.AcidBomb,
            () => BuyActiveTool(GameplayHUDController.ActiveItemType.AcidBomb, "Bom Axit", acidBombCost, () => SlumWorldState.OwnsAcidBomb));

        AddShopItemCard(
            leftCol,
            icons != null ? icons.countdownWatch : null,
            Color.white,
            () => "Đồng Hồ Đếm Ngược",
            () => "1 lần/Checkpoint - 10s gây x2 DMG & nhận x2 DMG",
            countdownWatchCost,
            () => SlumWorldState.OwnsCountdownWatch,
            () => SlumWorldState.EquippedActiveTool == GameplayHUDController.ActiveItemType.CountdownWatch,
            () => BuyActiveTool(GameplayHUDController.ActiveItemType.CountdownWatch, "Đồng Hồ Đếm Ngược", countdownWatchCost, () => SlumWorldState.OwnsCountdownWatch));

        AddShopItemCard(
            leftCol,
            icons != null ? icons.accelerationGear : null,
            new Color(0.55f, 0.95f, 1f, 1f),
            () => "Nạp đầy Công cụ & Chuông Bảo Hộ",
            () => "Hồi toàn bộ lượt dùng Gương, Bom Axit, Đồng Hồ & Chuông",
            refillAllCost,
            () => false,
            () => false,
            BuyRefillAll);

        // RIGHT COLUMN: ALL 5 PASSIVE RELICS
        AddShopItemCard(
            rightCol,
            icons != null ? icons.minuteHandJoint : null,
            Color.white,
            () => "Khớp Nối Kim Phút",
            () => "Tăng +40% tầm chém kiếm kim đồng hồ",
            minuteHandCost,
            () => SlumWorldState.HasMinuteHandJoint,
            () => SlumWorldState.EquippedPassiveRelic == SlumWorldState.PassiveRelicType.MinuteHandJoint,
            () => BuyPassiveRelic(SlumWorldState.PassiveRelicType.MinuteHandJoint, "Khớp Nối Kim Phút", minuteHandCost, () => SlumWorldState.HasMinuteHandJoint),
            isPassiveRelic: true);

        AddShopItemCard(
            rightCol,
            icons != null ? icons.guardianBell : null,
            Color.white,
            () => "Chuông Bảo Hộ",
            () => "Miễn 1 đòn chí mạng + đẩy lùi địch (hồi tại Checkpoint)",
            guardianBellCost,
            () => SlumWorldState.HasGuardianBell,
            () => SlumWorldState.EquippedPassiveRelic == SlumWorldState.PassiveRelicType.GuardianBell,
            () => BuyPassiveRelic(SlumWorldState.PassiveRelicType.GuardianBell, "Chuông Bảo Hộ", guardianBellCost, () => SlumWorldState.HasGuardianBell),
            isPassiveRelic: true);

        AddShopItemCard(
            rightCol,
            icons != null ? icons.accelerationGear : null,
            Color.white,
            () => "Bánh Răng Gia Tốc",
            () => "Hồi 1.5 mốc năng lượng mỗi nhát chém (thay vì 1)",
            accelGearCost,
            () => SlumWorldState.HasAccelerationGear,
            () => SlumWorldState.EquippedPassiveRelic == SlumWorldState.PassiveRelicType.AccelerationGear,
            () => BuyPassiveRelic(SlumWorldState.PassiveRelicType.AccelerationGear, "Bánh Răng Gia Tốc", accelGearCost, () => SlumWorldState.HasAccelerationGear),
            isPassiveRelic: true);

        AddShopItemCard(
            rightCol,
            icons != null ? icons.cuckooBird : null,
            Color.white,
            () => "Chim Cúc Cu",
            () => "Tự động phóng tấn công kẻ địch gần nhất 20 DMG mỗi 10s",
            cuckooBirdCost,
            () => SlumWorldState.HasCuckooBird,
            () => SlumWorldState.EquippedPassiveRelic == SlumWorldState.PassiveRelicType.CuckooBird,
            () => BuyPassiveRelic(SlumWorldState.PassiveRelicType.CuckooBird, "Chim Cúc Cu", cuckooBirdCost, () => SlumWorldState.HasCuckooBird),
            isPassiveRelic: true);

        AddShopItemCard(
            rightCol,
            icons != null ? icons.ghostCloak : null,
            Color.white,
            () => "Khăn Choàng Bóng Ma",
            () => "Cấp bất tử (i-frame) trong lúc Lướt (Dash), hồi chiêu 3s",
            ghostCloakCost,
            () => SlumWorldState.HasGhostCloak,
            () => SlumWorldState.EquippedPassiveRelic == SlumWorldState.PassiveRelicType.GhostCloak,
            () => BuyPassiveRelic(SlumWorldState.PassiveRelicType.GhostCloak, "Khăn Choàng Bóng Ma", ghostCloakCost, () => SlumWorldState.HasGhostCloak),
            isPassiveRelic: true);

        // 4. FEEDBACK / TIP STRIP
        GameObject feedbackBar = new GameObject("FeedbackBar");
        feedbackBar.transform.SetParent(win.transform, false);
        LayoutElement fbLe = feedbackBar.AddComponent<LayoutElement>();
        fbLe.preferredHeight = 40f;
        fbLe.minHeight = 36f;
        feedbackBar.AddComponent<Image>().color = new Color(0.12f, 0.11f, 0.16f, 0.90f);

        statusFeedbackText = CreateStretchedText(
            feedbackBar.transform,
            "Mẹo: Mở Hành trang [B] để gắn tối đa 1 Trang bị Chủ động [R] và 1 Trang bị Bị động.",
            18,
            new Color(0.95f, 0.88f, 0.65f, 1f),
            TextAlignmentOptions.Center,
            FontStyles.Normal,
            16f,
            4f);

        // 5. FOOTER WITH CENTERED CLOSE BUTTON
        GameObject footer = new GameObject("Footer");
        footer.transform.SetParent(win.transform, false);
        LayoutElement footerLe = footer.AddComponent<LayoutElement>();
        footerLe.preferredHeight = 52f;
        footerLe.minHeight = 48f;
        HorizontalLayoutGroup footerHlg = footer.AddComponent<HorizontalLayoutGroup>();
        footerHlg.childAlignment = TextAnchor.MiddleCenter;
        footerHlg.childControlWidth = true;
        footerHlg.childControlHeight = true;
        footerHlg.childForceExpandWidth = false;
        footerHlg.childForceExpandHeight = false;

        GameObject closeObj = new GameObject("CloseButton");
        closeObj.transform.SetParent(footer.transform, false);
        LayoutElement closeLe = closeObj.AddComponent<LayoutElement>();
        closeLe.preferredWidth = 340f;
        closeLe.preferredHeight = 46f;
        Image closeImg = closeObj.AddComponent<Image>();
        closeImg.color = new Color(0.42f, 0.16f, 0.19f, 1f);
        Outline closeOutline = closeObj.AddComponent<Outline>();
        closeOutline.effectColor = new Color(0.84f, 0.42f, 0.36f, 0.85f);
        closeOutline.effectDistance = new Vector2(2f, -2f);

        Button closeBtn = closeObj.AddComponent<Button>();
        closeBtn.targetGraphic = closeImg;
        ColorBlock cb = closeBtn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.20f, 1.12f, 1.12f, 1f);
        cb.pressedColor = new Color(0.78f, 0.72f, 0.72f, 1f);
        closeBtn.colors = cb;
        closeBtn.onClick.AddListener(CloseShop);

        CreateStretchedText(
            closeObj.transform,
            "ĐÓNG CỬA HÀNG   [F / ESC]",
            21,
            Color.white,
            TextAlignmentOptions.Center,
            FontStyles.Bold,
            12f,
            4f);
    }

    private void BuildHeaderBar(Transform parent)
    {
        GameObject header = new GameObject("HeaderBar");
        header.transform.SetParent(parent, false);
        LayoutElement hLe = header.AddComponent<LayoutElement>();
        hLe.preferredHeight = 78f;
        hLe.minHeight = 72f;

        HorizontalLayoutGroup hlg = header.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 24f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        // Left: Title + Greeting
        GameObject titleCol = new GameObject("TitleBlock");
        titleCol.transform.SetParent(header.transform, false);
        titleCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        VerticalLayoutGroup titleVlg = titleCol.AddComponent<VerticalLayoutGroup>();
        titleVlg.spacing = 4f;
        titleVlg.childAlignment = TextAnchor.MiddleLeft;
        titleVlg.childControlWidth = true;
        titleVlg.childControlHeight = true;
        titleVlg.childForceExpandWidth = true;
        titleVlg.childForceExpandHeight = false;

        TMP_Text titleTxt = AddFixedLabel(titleCol.transform, npcTitle, 32, new Color(0.97f, 0.77f, 0.34f, 1f), 40f, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
        titleTxt.textWrappingMode = TextWrappingModes.NoWrap;

        TMP_Text greetTxt = AddFixedLabel(titleCol.transform, npcGreeting, 17, new Color(0.78f, 0.81f, 0.88f, 1f), 28f, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        greetTxt.textWrappingMode = TextWrappingModes.Normal;

        // Right: Currency & Active Equipment Badge
        GameObject statusBox = new GameObject("CurrencyBadge");
        statusBox.transform.SetParent(header.transform, false);
        LayoutElement sbLe = statusBox.AddComponent<LayoutElement>();
        sbLe.preferredWidth = 490f;
        sbLe.minWidth = 420f;
        statusBox.AddComponent<Image>().color = new Color(0.12f, 0.14f, 0.19f, 0.96f);
        Outline sbOutline = statusBox.AddComponent<Outline>();
        sbOutline.effectColor = new Color(0.32f, 0.72f, 0.78f, 0.70f);
        sbOutline.effectDistance = new Vector2(2f, -2f);

        VerticalLayoutGroup sbVlg = statusBox.AddComponent<VerticalLayoutGroup>();
        sbVlg.padding = new RectOffset(18, 18, 8, 8);
        sbVlg.spacing = 4f;
        sbVlg.childAlignment = TextAnchor.MiddleRight;
        sbVlg.childControlWidth = true;
        sbVlg.childControlHeight = true;
        sbVlg.childForceExpandWidth = true;
        sbVlg.childForceExpandHeight = false;

        shardsCountText = AddFixedLabel(statusBox.transform, "", 24, new Color(0.86f, 0.94f, 0.98f, 1f), 32f, TextAlignmentOptions.MidlineRight, FontStyles.Bold);
        equipStatusText = AddFixedLabel(statusBox.transform, "", 16, new Color(0.68f, 0.80f, 0.88f, 1f), 24f, TextAlignmentOptions.MidlineRight, FontStyles.Normal);
    }

    private Transform CreateColumnPanel(Transform parent, string header, Color headerColor, Color borderColor)
    {
        GameObject panel = new GameObject("Col_" + header);
        panel.transform.SetParent(parent, false);
        panel.AddComponent<Image>().color = new Color(0.11f, 0.10f, 0.15f, 0.96f);
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = borderColor;
        outline.effectDistance = new Vector2(2f, -2f);

        VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(16, 16, 14, 14);
        vlg.spacing = 10f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        AddFixedLabel(panel.transform, header, 20, headerColor, 32f, TextAlignmentOptions.Center, FontStyles.Bold);
        AddDivider(panel.transform, new Color(headerColor.r, headerColor.g, headerColor.b, 0.45f), 2f);
        return panel.transform;
    }

    private void AddShopItemCard(
        Transform parent,
        Sprite itemSprite,
        Color iconTint,
        Func<string> getTitle,
        Func<string> getDesc,
        int cost,
        Func<bool> isOwned,
        Func<bool> isEquipped,
        UnityEngine.Events.UnityAction onClick,
        bool isPassiveRelic = false)
    {
        GameObject card = new GameObject("ShopItemCard");
        card.transform.SetParent(parent, false);
        LayoutElement cardLe = card.AddComponent<LayoutElement>();
        cardLe.flexibleHeight = 1f;
        cardLe.minHeight = 76f;

        Image cardImg = card.AddComponent<Image>();
        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectDistance = new Vector2(1.5f, -1.5f);

        Button btn = card.AddComponent<Button>();
        btn.targetGraphic = cardImg;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.16f, 1.16f, 1.22f, 1f);
        cb.pressedColor = new Color(0.84f, 0.84f, 0.88f, 1f);
        cb.selectedColor = Color.white;
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        HorizontalLayoutGroup row = card.AddComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(12, 14, 8, 8);
        row.spacing = 12f;
        row.childAlignment = TextAnchor.MiddleCenter;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = true;

        // Left: Crisp Icon Frame (from TimeKnight_Tools.aseprite)
        GameObject iconFrame = new GameObject("IconFrame");
        iconFrame.transform.SetParent(card.transform, false);
        LayoutElement iconFrameLe = iconFrame.AddComponent<LayoutElement>();
        iconFrameLe.preferredWidth = 64f;
        iconFrameLe.minWidth = 60f;
        iconFrameLe.flexibleWidth = 0f;
        Image iconFrameBg = iconFrame.AddComponent<Image>();
        iconFrameBg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);
        Outline iconOutline = iconFrame.AddComponent<Outline>();
        iconOutline.effectColor = new Color(0.55f, 0.42f, 0.24f, 0.70f);
        iconOutline.effectDistance = new Vector2(1.2f, -1.2f);

        GameObject iconImgObj = new GameObject("Icon");
        iconImgObj.transform.SetParent(iconFrame.transform, false);
        RectTransform iconRt = iconImgObj.AddComponent<RectTransform>();
        iconRt.anchorMin = Vector2.zero;
        iconRt.anchorMax = Vector2.one;
        iconRt.offsetMin = new Vector2(5f, 5f);
        iconRt.offsetMax = new Vector2(-5f, -5f);
        Image iconImg = iconImgObj.AddComponent<Image>();
        iconImg.sprite = itemSprite;
        iconImg.preserveAspect = true;
        iconImg.color = iconTint;
        iconImg.enabled = itemSprite != null;

        // Middle: Item title + description
        GameObject textCol = new GameObject("Info");
        textCol.transform.SetParent(card.transform, false);
        textCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        VerticalLayoutGroup infoVlg = textCol.AddComponent<VerticalLayoutGroup>();
        infoVlg.spacing = 3f;
        infoVlg.childAlignment = TextAnchor.MiddleLeft;
        infoVlg.childControlWidth = true;
        infoVlg.childControlHeight = true;
        infoVlg.childForceExpandWidth = true;
        infoVlg.childForceExpandHeight = false;

        TMP_Text titleTmp = AddFixedLabel(textCol.transform, "", 19, Color.white, 26f, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
        TMP_Text descTmp = AddFixedLabel(textCol.transform, "", 14, new Color(0.75f, 0.80f, 0.88f, 1f), 36f, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        descTmp.textWrappingMode = TextWrappingModes.Normal;

        // Right: Price / Ownership Status Badge
        GameObject badge = new GameObject("Badge");
        badge.transform.SetParent(card.transform, false);
        LayoutElement badgeLe = badge.AddComponent<LayoutElement>();
        badgeLe.preferredWidth = 158f;
        badgeLe.minWidth = 144f;
        badgeLe.flexibleHeight = 0f;
        Image badgeImg = badge.AddComponent<Image>();

        TMP_Text badgeTmp = CreateStretchedText(
            badge.transform,
            "",
            15,
            Color.white,
            TextAlignmentOptions.Center,
            FontStyles.Bold,
            8f,
            4f);

        refreshButtonCallbacks.Add(() =>
        {
            bool owned = isOwned();
            bool equipped = owned && isEquipped();
            bool affordable = SlumWorldState.TimeShards >= cost;

            titleTmp.text = getTitle();
            descTmp.text = getDesc();

            if (owned)
            {
                cardImg.color = equipped
                    ? new Color(0.14f, 0.28f, 0.24f, 1f)
                    : new Color(0.15f, 0.20f, 0.26f, 1f);
                cardOutline.effectColor = equipped
                    ? new Color(0.35f, 0.88f, 0.72f, 0.85f)
                    : new Color(0.32f, 0.56f, 0.72f, 0.65f);
                titleTmp.color = equipped
                    ? new Color(0.76f, 0.98f, 0.84f, 1f)
                    : new Color(0.86f, 0.93f, 1f, 1f);
                descTmp.color = new Color(0.70f, 0.86f, 0.84f, 1f);

                if (isPassiveRelic)
                {
                    if (equipped)
                    {
                        badgeImg.color = new Color(0.16f, 0.42f, 0.28f, 1f);
                        badgeTmp.color = new Color(0.74f, 1f, 0.82f, 1f);
                        badgeTmp.text = "ĐANG KÍCH HOẠT";
                    }
                    else
                    {
                        badgeImg.color = new Color(0.18f, 0.34f, 0.46f, 1f);
                        badgeTmp.color = new Color(0.74f, 0.94f, 1f, 1f);
                        badgeTmp.text = "TRANG BỊ";
                    }
                }
                else if (equipped)
                {
                    badgeImg.color = new Color(0.14f, 0.46f, 0.42f, 1f);
                    badgeTmp.color = new Color(0.72f, 1f, 0.96f, 1f);
                    badgeTmp.text = "ĐANG DÙNG [R]";
                }
                else
                {
                    badgeImg.color = new Color(0.18f, 0.34f, 0.46f, 1f);
                    badgeTmp.color = new Color(0.74f, 0.94f, 1f, 1f);
                    badgeTmp.text = "TRANG BỊ [R]";
                }
            }
            else if (affordable)
            {
                cardImg.color = new Color(0.18f, 0.18f, 0.25f, 1f);
                cardOutline.effectColor = new Color(0.42f, 0.40f, 0.56f, 0.70f);
                titleTmp.color = Color.white;
                descTmp.color = new Color(0.76f, 0.81f, 0.89f, 1f);
                badgeImg.color = new Color(0.36f, 0.25f, 0.10f, 1f);
                badgeTmp.color = new Color(0.99f, 0.84f, 0.38f, 1f);
                badgeTmp.text = $"{cost} Mảnh";
            }
            else
            {
                cardImg.color = new Color(0.15f, 0.14f, 0.19f, 0.92f);
                cardOutline.effectColor = new Color(0.32f, 0.24f, 0.28f, 0.55f);
                titleTmp.color = new Color(0.78f, 0.78f, 0.84f, 1f);
                descTmp.color = new Color(0.60f, 0.64f, 0.72f, 1f);
                badgeImg.color = new Color(0.28f, 0.14f, 0.17f, 1f);
                badgeTmp.color = new Color(0.98f, 0.62f, 0.60f, 1f);
                badgeTmp.text = $"{cost} Mảnh";
            }
        });
    }

    private static void AddDivider(Transform parent, Color color, float height)
    {
        GameObject div = new GameObject("Divider");
        div.transform.SetParent(parent, false);
        LayoutElement le = div.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        div.AddComponent<Image>().color = color;
    }

    private TMP_Text AddFixedLabel(
        Transform parent,
        string txt,
        int size,
        Color color,
        float height,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center,
        FontStyles style = FontStyles.Normal)
    {
        GameObject o = new GameObject("Label");
        o.transform.SetParent(parent, false);
        LayoutElement le = o.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        TextMeshProUGUI tmp = o.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = txt;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.richText = true;
        return tmp;
    }

    private TMP_Text CreateStretchedText(
        Transform parent,
        string txt,
        int size,
        Color color,
        TextAlignmentOptions alignment,
        FontStyles style,
        float padX,
        float padY)
    {
        GameObject o = new GameObject("Text");
        o.transform.SetParent(parent, false);
        RectTransform rt = o.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
        TextMeshProUGUI tmp = o.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = txt;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.richText = true;
        return tmp;
    }
}
