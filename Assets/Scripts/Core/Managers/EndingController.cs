using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Quản lý chuỗi cao trào Mảnh Ký Ức Cuối (Hội Ngộ -> Sự Thật Giấc Mơ) và 2 kết cục minh họa Aseprite toàn màn hình theo GDD Time Knight (Phần 4.2):
/// - Bao phủ toàn bộ màn hình bằng tranh minh họa, tự động chuyển qua các cảnh hồi ức, nút Skip góc trên bên trái.
/// - Khung kể chuyện đặt ở chính giữa ngay phía bên dưới màn hình.
/// - Beat 1: Story_Memory_04_Reunion (Hội Ngộ Trong Vòng Tròn Thời Gian)
/// - Beat 2: Story_Memory_04b_Truth (Sự Thật Sau Giấc Mơ Thời Gian — Plot Twist GDD §4.1)
/// - Beat 3: Ending A (Standard Ending — Story_EndingA_ClockStops) hoặc Ending B (True Ending — Story_EndingB_BeyondTime).
/// </summary>
public class EndingController : MonoBehaviour
{
    public static EndingController Instance { get; private set; }
    public static bool IsAnyShowing => Instance != null && Instance.isShowingEnding;

    private const float FadeInDuration = 0.38f;
    private const float FadeOutDuration = 0.30f;
    private const float InputGraceDelay = 0.30f;

    private bool isShowingEnding;
    private bool continueClicked;
    private bool skipToFinalRequested;

    public static void TriggerGameEnding()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("EndingController");
            Instance = go.AddComponent<EndingController>();
            DontDestroyOnLoad(go);
        }
        Instance.ShowEndingOverlay();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        if (!isShowingEnding) return;
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            skipToFinalRequested = true;
        }
        else if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
        {
            continueClicked = true;
        }
    }

    public void ShowEndingOverlay()
    {
        if (isShowingEnding) return;
        isShowingEnding = true;
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

        bool isTrueEnding = SlumWorldState.QualifiesForTrueEnding;
        StartCoroutine(BuildAndShowEndingRoutine(isTrueEnding));
    }

    private IEnumerator BuildAndShowEndingRoutine(bool isTrueEnding)
    {
        yield return new WaitForSecondsRealtime(0.9f);
        Time.timeScale = 0f;
        SFXManager.Play("sfx_checkpoint_rest", 0.85f);

        TMP_FontAsset font = StoryCutsceneController.ResolveUiFont();

        GameObject canvasObj = new GameObject("EndingOverlayCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Nền đen đặc toàn màn hình
        GameObject bg = new GameObject("Backdrop");
        bg.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bg.AddComponent<RectTransform>();
        StretchFull(bgRt);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.02f, 0.024f, 0.045f, 1f);

        // 2. Tranh minh họa toàn màn hình (16:9 EnvelopeParent)
        GameObject artObj = new GameObject("EndingArtwork");
        artObj.transform.SetParent(bg.transform, false);
        RectTransform artRt = artObj.AddComponent<RectTransform>();
        StretchFull(artRt);
        Image artImg = artObj.AddComponent<Image>();
        artImg.color = Color.white;
        artImg.raycastTarget = false;
        AspectRatioFitter artFitter = artObj.AddComponent<AspectRatioFitter>();
        artFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        artFitter.aspectRatio = 16f / 9f;

        // 3. Lớp chuyển sắc tối phía dưới
        GameObject vignetteObj = new GameObject("BottomVignette");
        vignetteObj.transform.SetParent(bg.transform, false);
        RectTransform vigRt = vignetteObj.AddComponent<RectTransform>();
        vigRt.anchorMin = new Vector2(0f, 0f);
        vigRt.anchorMax = new Vector2(1f, 0.48f);
        vigRt.offsetMin = Vector2.zero;
        vigRt.offsetMax = Vector2.zero;
        Image vigImg = vignetteObj.AddComponent<Image>();
        vigImg.sprite = StoryCutsceneController.GetBottomGradientSprite();
        vigImg.color = new Color(0.02f, 0.024f, 0.05f, 0.88f);
        vigImg.raycastTarget = false;

        // 4. Lớp fade chuyển cảnh
        GameObject fadeObj = new GameObject("SlideFadeOverlay");
        fadeObj.transform.SetParent(bg.transform, false);
        RectTransform fadeRt = fadeObj.AddComponent<RectTransform>();
        StretchFull(fadeRt);
        Image fadeImg = fadeObj.AddComponent<Image>();
        fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 1f);
        fadeImg.raycastTarget = false;

        // 5. Khung kể chuyện chính giữa phía dưới màn hình
        GameObject storyBox = new GameObject("StoryNarrationBox");
        storyBox.transform.SetParent(bg.transform, false);
        RectTransform boxRt = storyBox.AddComponent<RectTransform>();
        boxRt.anchorMin = new Vector2(0.5f, 0f);
        boxRt.anchorMax = new Vector2(0.5f, 0f);
        boxRt.pivot = new Vector2(0.5f, 0f);
        boxRt.anchoredPosition = new Vector2(0f, 34f);
        boxRt.sizeDelta = new Vector2(1280f, 260f);

        Image boxBg = storyBox.AddComponent<Image>();
        boxBg.color = new Color(0.045f, 0.055f, 0.095f, 0.90f);
        Outline boxOutline = storyBox.AddComponent<Outline>();
        boxOutline.effectColor = new Color(0.36f, 0.84f, 0.90f, 0.55f);
        boxOutline.effectDistance = new Vector2(1.5f, -1.5f);
        Shadow boxShadow = storyBox.AddComponent<Shadow>();
        boxShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        boxShadow.effectDistance = new Vector2(0f, -6f);

        Button boxClickBtn = storyBox.AddComponent<Button>();
        boxClickBtn.transition = Selectable.Transition.None;
        boxClickBtn.onClick.AddListener(() => continueClicked = true);

        GameObject topAccentObj = new GameObject("TopAccentBar");
        topAccentObj.transform.SetParent(storyBox.transform, false);
        RectTransform topAccentRt = topAccentObj.AddComponent<RectTransform>();
        topAccentRt.anchorMin = new Vector2(0f, 1f);
        topAccentRt.anchorMax = new Vector2(1f, 1f);
        topAccentRt.pivot = new Vector2(0.5f, 1f);
        topAccentRt.anchoredPosition = Vector2.zero;
        topAccentRt.sizeDelta = new Vector2(0f, 3.5f);
        Image topAccentImg = topAccentObj.AddComponent<Image>();
        topAccentImg.color = new Color(0.36f, 0.84f, 0.90f, 1f);
        topAccentImg.raycastTarget = false;

        TextMeshProUGUI tagTxt = CreateAnchoredText(
            storyBox.transform, "TagText", font, "", 19, FontStyles.Bold,
            new Color(0.36f, 0.84f, 0.90f, 1f), TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 1f), new Vector2(0.65f, 1f), new Vector2(36f, -38f), new Vector2(0f, -10f));

        TextMeshProUGUI hintTxt = CreateAnchoredText(
            storyBox.transform, "HintText", font, "Tự động chuyển cảnh  ·  [SPACE] Tiếp", 16, FontStyles.Normal,
            new Color(0.66f, 0.72f, 0.82f, 0.85f), TextAlignmentOptions.MidlineRight,
            new Vector2(0.55f, 1f), new Vector2(1f, 1f), new Vector2(0f, -38f), new Vector2(-36f, -10f));

        TextMeshProUGUI titleTxt = CreateAnchoredText(
            storyBox.transform, "TitleText", font, "", 32, FontStyles.Bold,
            Color.white, TextAlignmentOptions.Center,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(40f, -82f), new Vector2(-40f, -40f));

        TextMeshProUGUI bodyTxt = CreateAnchoredText(
            storyBox.transform, "BodyText", font, "", 23, FontStyles.Normal,
            new Color(0.91f, 0.94f, 0.98f, 1f), TextAlignmentOptions.Center,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(44f, 52f), new Vector2(-44f, -84f));
        bodyTxt.enableAutoSizing = true;
        bodyTxt.fontSizeMin = 17;
        bodyTxt.fontSizeMax = 23;

        // Dòng thông số tổng kết ở chân khung kể chuyện
        TextMeshProUGUI statsTxt = CreateAnchoredText(
            storyBox.transform, "StatsText", font,
            $"Mảnh Ký Ức: {SlumWorldState.MemoryShardsCollected}/4  ·  Cấp độ: Lv.{SlumWorldState.PlayerLevel}  ·  Nhóm Vua2D — Đại học Thủy Lợi 2026",
            17, FontStyles.Normal,
            new Color(0.64f, 0.74f, 0.84f, 0.92f), TextAlignmentOptions.Center,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(36f, 12f), new Vector2(-36f, 44f));

        // Thanh tiến trình tự động chuyển cảnh
        GameObject progressTrack = new GameObject("AutoAdvanceTrack");
        progressTrack.transform.SetParent(storyBox.transform, false);
        RectTransform trackRt = progressTrack.AddComponent<RectTransform>();
        trackRt.anchorMin = new Vector2(0f, 0f);
        trackRt.anchorMax = new Vector2(1f, 0f);
        trackRt.pivot = new Vector2(0.5f, 0f);
        trackRt.anchoredPosition = Vector2.zero;
        trackRt.sizeDelta = new Vector2(0f, 5f);
        Image trackImg = progressTrack.AddComponent<Image>();
        trackImg.color = new Color(1f, 1f, 1f, 0.12f);
        trackImg.raycastTarget = false;

        GameObject progressFillObj = new GameObject("AutoAdvanceFill");
        progressFillObj.transform.SetParent(progressTrack.transform, false);
        RectTransform progressFillRt = progressFillObj.AddComponent<RectTransform>();
        progressFillRt.anchorMin = new Vector2(0f, 0f);
        progressFillRt.anchorMax = new Vector2(0f, 1f);
        progressFillRt.offsetMin = Vector2.zero;
        progressFillRt.offsetMax = Vector2.zero;
        Image progressFillImg = progressFillObj.AddComponent<Image>();
        progressFillImg.color = new Color(0.36f, 0.84f, 0.90f, 0.95f);
        progressFillImg.raycastTarget = false;

        // 6. Nút SKIP góc trên bên trái màn hình
        Button skipBtn = CreateTopLeftButton(bg.transform, font, "BỎ QUA  [ESC]", out TextMeshProUGUI skipLabel);
        skipBtn.onClick.AddListener(() => skipToFinalRequested = true);

        // Beat 1 & Beat 2: Tự động chuyển qua 2 tranh Mảnh Ký Ức Cuối (Hội Ngộ -> Sự Thật Giấc Mơ)
        skipToFinalRequested = false;
        StoryCutsceneController.StorySlide[] finalMemories = StoryCutsceneController.GetSlidesForBoss(SlumWorldState.BossId.NobleLord);
        if (finalMemories != null)
        {
            for (int i = 0; i < finalMemories.Length && !skipToFinalRequested; i++)
            {
                var slide = finalMemories[i];
                Sprite sp = StoryCutsceneController.LoadStorySprite(slide.ResourcePath);
                artImg.sprite = sp;
                if (sp != null && sp.rect.height > 0f) artFitter.aspectRatio = sp.rect.width / sp.rect.height;

                tagTxt.text = slide.Tag;
                tagTxt.color = slide.AccentColor;
                titleTxt.text = slide.Title;
                bodyTxt.text = slide.Body;
                topAccentImg.color = slide.AccentColor;
                boxOutline.effectColor = new Color(slide.AccentColor.r, slide.AccentColor.g, slide.AccentColor.b, 0.55f);
                progressFillImg.color = slide.AccentColor;
                progressFillRt.anchorMax = new Vector2(0f, 1f);

                if (i > 0) SFXManager.Play("sfx_ui_click", 0.75f);

                float t = 0f;
                while (t < FadeInDuration && !skipToFinalRequested)
                {
                    t += Time.unscaledDeltaTime;
                    fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 1f - Mathf.Clamp01(t / FadeInDuration));
                    yield return null;
                }
                fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 0f);
                if (skipToFinalRequested) break;

                float dur = StoryCutsceneController.ResolveSlideDuration(slide);
                float elapsed = 0f;
                continueClicked = false;
                while (elapsed < dur && !skipToFinalRequested)
                {
                    elapsed += Time.unscaledDeltaTime;
                    progressFillRt.anchorMax = new Vector2(Mathf.Clamp01(elapsed / dur), 1f);
                    if (continueClicked && elapsed >= InputGraceDelay) break;
                    yield return null;
                }
                if (skipToFinalRequested) break;

                t = 0f;
                while (t < FadeOutDuration && !skipToFinalRequested)
                {
                    t += Time.unscaledDeltaTime;
                    fadeImg.color = new Color(0.01f, 0.012f, 0.025f, Mathf.Clamp01(t / FadeOutDuration));
                    yield return null;
                }
            }
        }

        // Beat 3: Trang Kết cục chính thức (Standard Ending A hoặc True Ending B)
        SFXManager.Play("sfx_checkpoint_rest", 0.75f);
        Color endAccent = isTrueEnding ? new Color(0.95f, 0.80f, 0.35f, 1f) : new Color(0.72f, 0.78f, 0.88f, 1f);
        Sprite endSp = StoryCutsceneController.LoadStorySprite(
            isTrueEnding ? "Art/Story/Story_EndingB_BeyondTime" : "Art/Story/Story_EndingA_ClockStops");
        artImg.sprite = endSp;
        if (endSp != null && endSp.rect.height > 0f) artFitter.aspectRatio = endSp.rect.width / endSp.rect.height;

        tagTxt.text = isTrueEnding ? "TRUE ENDING — KẾT CỤC TRỌN VẸN" : "STANDARD ENDING — KẾT CỤC CHUẨN";
        tagTxt.color = endAccent;
        titleTxt.text = isTrueEnding ? "PHÍA BÊN KIA THỜI GIAN" : "KIM ĐỒNG HỒ NGỪNG QUAY";
        topAccentImg.color = endAccent;
        boxOutline.effectColor = new Color(endAccent.r, endAccent.g, endAccent.b, 0.65f);
        progressTrack.SetActive(false);
        hintTxt.text = "Nhấn [SPACE] hoặc góc trái để về Menu chính";

        bodyTxt.text = isTrueEnding
            ? "Những mảnh ký ức thời gian ghép lại thành vòng tròn ánh sáng rực rỡ. Giọng nói ấm áp của người cha vang vọng cùng tiếng sủa quen thuộc của chú chó nhỏ.\nThanh kiếm kim đồng hồ tan thành bụi sao bay lên trời cao — cậu bé sánh bước cùng người bạn duy nhất đi qua cổng bình minh hướng về tương lai tự do."
            : "Khung hình lặng lẽ trở về căn gác mái khu ổ chuột tuyết rơi. Chú chó nhỏ ngủ ngoan trên tấm thảm cũ, nhưng chiếc đồng hồ kỷ vật của cha trên bàn đã ngừng chạy đúng 12 giờ...\n(Gợi ý: Thu thập đủ 4/4 Mảnh Ký Ức gồm Cống Ngầm & Kỷ Vật Của Cha để mở khóa True Ending)";

        // Đổi nút góc trái thành nút Về Menu Chính (và cũng cho bấm Space/Enter)
        skipLabel.text = "VỀ MENU CHÍNH";
        void ReturnToMenu()
        {
            SFXManager.Play("sfx_ui_click", 0.75f);
            Time.timeScale = 1f;
            isShowingEnding = false;
            if (canvasObj != null) Destroy(canvasObj);
            SceneManager.LoadScene("MainMenu");
        }

        skipBtn.onClick.RemoveAllListeners();
        skipBtn.onClick.AddListener(ReturnToMenu);
        boxClickBtn.onClick.RemoveAllListeners();
        boxClickBtn.onClick.AddListener(ReturnToMenu);

        // Fade in trang kết cục
        float ft = 0f;
        while (ft < FadeInDuration)
        {
            ft += Time.unscaledDeltaTime;
            fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 1f - Mathf.Clamp01(ft / FadeInDuration));
            yield return null;
        }
        fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 0f);

        continueClicked = false;
        skipToFinalRequested = false;
        while (isShowingEnding)
        {
            if (continueClicked || skipToFinalRequested)
            {
                ReturnToMenu();
                yield break;
            }
            yield return null;
        }
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI CreateAnchoredText(
        Transform parent,
        string name,
        TMP_FontAsset font,
        string content,
        float fontSize,
        FontStyles style,
        Color color,
        TextAlignmentOptions alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateTopLeftButton(Transform parent, TMP_FontAsset font, string label, out TextMeshProUGUI labelOut)
    {
        GameObject btnObj = new GameObject("TopLeftActionButton");
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(36f, -32f);
        rt.sizeDelta = new Vector2(216f, 48f);

        Image bgImg = btnObj.AddComponent<Image>();
        bgImg.color = new Color(0.06f, 0.075f, 0.13f, 0.84f);

        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.92f, 0.72f, 0.25f, 0.65f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = bgImg;

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        StretchFull(trt);

        labelOut = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) labelOut.font = font;
        labelOut.text = label;
        labelOut.fontSize = 20;
        labelOut.fontStyle = FontStyles.Bold;
        labelOut.color = new Color(0.95f, 0.86f, 0.62f, 1f);
        labelOut.alignment = TextAlignmentOptions.Center;
        labelOut.raycastTarget = false;
        return btn;
    }
}
