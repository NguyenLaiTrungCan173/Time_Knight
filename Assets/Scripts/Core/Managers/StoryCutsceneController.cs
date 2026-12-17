using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Quản lý các đoạn cắt cảnh (Story Cutscenes) minh họa bằng tranh Pixel Art Aseprite toàn màn hình theo GDD Time Knight (Phần 4):
/// - Bao phủ 100% màn hình bằng tranh minh họa sắc nét + hiệu ứng chuyển cảnh mượt mà.
/// - Tự động chuyển cảnh theo thời lượng đọc kèm thanh tiến trình, hỗ trợ nhấn [SPACE]/[ENTER] hoặc click để qua nhanh.
/// - Nút Skip đặt tại góc trên bên trái màn hình (hỗ trợ click hoặc phím [ESC] không xung đột Pause Menu).
/// - Khung kể chuyện đặt ở chính giữa ngay phía bên dưới màn hình.
/// </summary>
public class StoryCutsceneController : MonoBehaviour
{
    public static StoryCutsceneController Instance { get; private set; }
    public static bool IsAnyPlaying => Instance != null && Instance.isPlayingCutscene;
    public static bool WasSkippedByEscapeThisFrame => Instance != null && Instance.skippedByEscapeFrame == Time.frameCount;

    public struct StorySlide
    {
        public string ResourcePath;
        public string Tag;
        public string Title;
        public string Body;
        public Color AccentColor;
        public float Duration; // <= 0 để tự tính theo độ dài lời thoại (5.5s - 8.5s)
    }

    private const float FadeInDuration = 0.35f;
    private const float FadeOutDuration = 0.28f;
    private const float InputGraceDelay = 0.25f;

    private static Sprite cachedGradientSprite;

    private readonly HashSet<SlumWorldState.BossId> suppressedAutoBosses = new HashSet<SlumWorldState.BossId>();
    private bool isPlayingCutscene;
    private bool advanceRequested;
    private bool skipRequested;
    private int skippedByEscapeFrame = -1;
    private GameObject activeCanvasObj;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBootstrap()
    {
        EnsureInstance();
    }

    public static StoryCutsceneController EnsureInstance()
    {
        if (Instance != null) return Instance;
        GameObject go = new GameObject("StoryCutsceneController");
        Instance = go.AddComponent<StoryCutsceneController>();
        DontDestroyOnLoad(go);
        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        BindWorldStateEvents();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SlumWorldState.OnBossFirstDefeated -= HandleBossFirstDefeated;
    }

    private void OnDestroy()
    {
        if (activeCanvasObj != null)
        {
            Destroy(activeCanvasObj);
            activeCanvasObj = null;
        }
        if (isPlayingCutscene)
        {
            isPlayingCutscene = false;
            Time.timeScale = 1f;
        }
        if (Instance == this) Instance = null;
    }

    private void BindWorldStateEvents()
    {
        SlumWorldState.OnBossFirstDefeated -= HandleBossFirstDefeated;
        SlumWorldState.OnBossFirstDefeated += HandleBossFirstDefeated;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindWorldStateEvents();

        if (!SlumWorldState.HasSeenIntroCutscene &&
            (scene.name == "Slum_Room_01" || scene.name == "Slums_Combined"))
        {
            SlumWorldState.MarkIntroCutsceneSeen();
            StartCoroutine(PlayIntroDelayedRoutine());
        }
    }

    /// <summary>
    /// Tạm hoãn tự động phát hồi ức khi Boss rơi pha lê MemoryFragmentItem vật lý (chờ người chơi tiến lại nhặt).
    /// </summary>
    public void SuppressNextAutoBossMemory(SlumWorldState.BossId boss)
    {
        suppressedAutoBosses.Add(boss);
    }

    private IEnumerator PlayIntroDelayedRoutine()
    {
        yield return new WaitForSecondsRealtime(0.45f);
        PlaySlides(new[]
        {
            new StorySlide
            {
                ResourcePath = "Art/Story/Story_Intro_01_AtticWarmth",
                Tag = "CHƯƠNG MỞ ĐẦU · 1 / 3",
                Title = "GÁC MÁI MÙA ĐÔNG",
                Body = "Giữa mùa đông lạnh giá nơi khu ổ chuột, cậu bé mồ côi và chú chó nhỏ sưởi ấm bên nhau dưới ánh vàng dịu nhẹ từ chiếc đồng hồ kỷ vật của người cha.",
                AccentColor = new Color(0.92f, 0.72f, 0.25f, 1f)
            },
            new StorySlide
            {
                ResourcePath = "Art/Story/Story_Intro_02_BaronPact",
                Tag = "CHƯƠNG MỞ ĐẦU · 2 / 3",
                Title = "GIẤC MƠ THỜI GIAN",
                Body = "Khi chú chó nhỏ ngã bệnh, trong giấc mơ kỳ lạ, Đức Ông Quý Tộc hiện ra trước mặt đồng hồ khổng lồ và kéo mất người bạn duy nhất của cậu bằng xiềng xích thời gian.",
                AccentColor = new Color(0.36f, 0.84f, 0.90f, 1f)
            },
            new StorySlide
            {
                ResourcePath = "Art/Story/Story_Intro_03_ClockSwordAwakening",
                Tag = "CHƯƠNG MỞ ĐẦU · 3 / 3",
                Title = "THANH KIẾM KIM ĐỒNG HỒ",
                Body = "Tỉnh giấc trong căn gác trống vắng, chiếc đồng hồ của cha chợt rực sáng sắc lam. Từ luồng sáng ấy, Thanh Kiếm Kim Đồng Hồ xuất hiện — hành trình tìm lại chú chó nhỏ bắt đầu!",
                AccentColor = new Color(0.36f, 0.84f, 0.90f, 1f)
            }
        });
    }

    private void HandleBossFirstDefeated(SlumWorldState.BossId boss)
    {
        if (suppressedAutoBosses.Remove(boss)) return;
        if (boss == SlumWorldState.BossId.NobleLord) return;

        StorySlide[] slides = GetSlidesForBoss(boss);
        if (slides == null || slides.Length == 0) return;

        StartCoroutine(PlayMemoryDelayedRoutine(slides));
    }

    public void PlayBossMemory(SlumWorldState.BossId boss, Action onFinished = null)
    {
        StorySlide[] slides = GetSlidesForBoss(boss);
        if (slides == null || slides.Length == 0)
        {
            onFinished?.Invoke();
            return;
        }
        PlaySlides(slides, onFinished);
    }

    public static StorySlide[] GetSlidesForBoss(SlumWorldState.BossId boss)
    {
        switch (boss)
        {
            case SlumWorldState.BossId.SlumsGolem:
                return new[]
                {
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_01_Slums",
                        Tag = "MẢNH KÝ ỨC #1 (KHU Ổ CHUỘT) · 1 / 2",
                        Title = "NGÀY ĐẦU GẶP GỠ",
                        Body = "Dưới ánh đèn vàng ấm áp của căn nhà cũ, cha mỉm cười đặt chú chó nhỏ vào vòng tay cậu bé. Từ khoảnh khắc ấy, cậu không còn cô đơn nữa.",
                        AccentColor = new Color(0.92f, 0.72f, 0.25f, 1f)
                    },
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_01b_Slums",
                        Tag = "MẢNH KÝ ỨC #1 (KHU Ổ CHUỘT) · 2 / 2",
                        Title = "MẨU BÁNH TRÊN MÁI TÔN",
                        Body = "Sau biến cố mất đi cha mẹ, hai sinh linh nhỏ bé nương tựa nhau trên mái tôn khu ổ chuột, chia nhau từng mẩu bánh ấm giữa ánh đèn phố đêm.\n(Mở khóa: Nhảy Bám Tường & Cấp tối đa Lv.7)",
                        AccentColor = new Color(0.92f, 0.72f, 0.25f, 1f)
                    }
                };

            case SlumWorldState.BossId.FactoryMech:
                return new[]
                {
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_02_Factory",
                        Tag = "MẢNH KÝ ỨC #2 (KHU NHÀ MÁY) · 1 / 2",
                        Title = "CƠN MƯA PHỐ THÁP ĐỒNG HỒ",
                        Body = "Chiều mưa bên phố tháp đồng hồ, cậu bé và chú chó nhỏ chạy đua dưới ánh đèn đường, cười vang quên cả cái đói và gió lạnh.",
                        AccentColor = new Color(0.94f, 0.56f, 0.22f, 1f)
                    },
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_02b_Factory",
                        Tag = "MẢNH KÝ ỨC #2 (KHU NHÀ MÁY) · 2 / 2",
                        Title = "NGỌN LỬA DƯỚI CHÂN ỐNG KHÓI",
                        Body = "Dưới bóng những ống khói và bánh răng khổng lồ lạnh lẽo, cậu nhóm thùng lửa nhỏ sưởi ấm bộ lông ướt cho chú chó — miễn còn nhau, mùa đông vẫn ấm áp.\n(Mở khóa: Nhảy Đôi, Thẻ Thang Máy Tầng 3 & Lv.10)",
                        AccentColor = new Color(0.94f, 0.56f, 0.22f, 1f)
                    }
                };

            case SlumWorldState.BossId.SewersDredger:
                return new[]
                {
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_03_Sewers",
                        Tag = "MẢNH KÝ ỨC #3 (CỐNG NGẦM BÍ MẬT)",
                        Title = "ĐÊM ĐÔNG GIỮ ẤM",
                        Body = "Đêm đông tuyết phủ, cậu bé lên cơn sốt cao mê man. Chú chó nhỏ chẳng rời nửa bước mà cuộn tròn trên tấm chăn đỏ, truyền hơi ấm giữ cậu bình an suốt đêm dài.\n(Mảnh ký ức ẩn — Mở khóa điều kiện True Ending)",
                        AccentColor = new Color(0.36f, 0.84f, 0.90f, 1f)
                    }
                };

            case SlumWorldState.BossId.NobleLord:
                return new[]
                {
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_04_Reunion",
                        Tag = "MẢNH KÝ ỨC CUỐI (KHU NHÀ GIÀU) · 1 / 2",
                        Title = "HỘI NGỘ TRONG VÒNG TRÒN THỜI GIAN",
                        Body = "Mặt đồng hồ khổng lồ quay ngược rực sáng ánh vàng-lam. Giữa vòng xoáy ký ức, chú chó nhỏ nhảy ùa vào vòng tay cậu bé sau biết bao đêm dài chờ đợi.",
                        AccentColor = new Color(0.36f, 0.84f, 0.90f, 1f)
                    },
                    new StorySlide
                    {
                        ResourcePath = "Art/Story/Story_Memory_04b_Truth",
                        Tag = "MẢNH KÝ ỨC CUỐI (KHU NHÀ GIÀU) · 2 / 2",
                        Title = "SỰ THẬT SAU GIẤC MƠ THỜI GIAN",
                        Body = "Tháp đồng hồ và dinh thự lộng lẫy dần tan thành bụi sao — cả hành trình kỳ ảo ấy chính là giấc mơ cuối cùng cậu bé dệt nên trong căn gác mái tuyết rơi để ôm người bạn duy nhất thêm một lần nữa.",
                        AccentColor = new Color(0.95f, 0.80f, 0.35f, 1f)
                    }
                };

            default:
                return null;
        }
    }

    private IEnumerator PlayMemoryDelayedRoutine(StorySlide[] slides)
    {
        yield return new WaitForSecondsRealtime(1.1f);
        PlaySlides(slides);
    }

    public void PlaySlides(StorySlide[] slides, Action onFinished = null)
    {
        if (slides == null || slides.Length == 0)
        {
            onFinished?.Invoke();
            return;
        }
        if (isPlayingCutscene) return;
        StartCoroutine(PlaySlidesRoutine(slides, onFinished));
    }

    public void RequestSkip()
    {
        if (!isPlayingCutscene) return;
        skipRequested = true;
    }

    private void Update()
    {
        if (!isPlayingCutscene) return;
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            skippedByEscapeFrame = Time.frameCount;
            skipRequested = true;
        }
        else if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
        {
            advanceRequested = true;
        }
    }

    private IEnumerator PlaySlidesRoutine(StorySlide[] slides, Action onFinished)
    {
        isPlayingCutscene = true;
        EnsureEventSystem();

        float prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        TMP_FontAsset font = ResolveUiFont();

        GameObject canvasObj = new GameObject("StoryCutsceneCanvas");
        activeCanvasObj = canvasObj;
        DontDestroyOnLoad(canvasObj);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 480;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Nền đen đặc 100% bao phủ toàn bộ màn hình (che kín hoàn toàn HUD & thế giới phía sau)
        GameObject bgObj = new GameObject("Backdrop");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bgObj.AddComponent<RectTransform>();
        StretchFull(bgRt);
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.02f, 0.024f, 0.045f, 1f);

        // 2. Tranh minh họa bao phủ toàn bộ màn hình (giữ đúng tỉ lệ 16:9 bằng EnvelopeParent)
        GameObject artObj = new GameObject("StoryArtwork");
        artObj.transform.SetParent(bgObj.transform, false);
        RectTransform artRt = artObj.AddComponent<RectTransform>();
        StretchFull(artRt);
        Image artImg = artObj.AddComponent<Image>();
        artImg.color = Color.white;
        artImg.raycastTarget = false;
        AspectRatioFitter artFitter = artObj.AddComponent<AspectRatioFitter>();
        artFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        artFitter.aspectRatio = 16f / 9f;

        // 3. Lớp chuyển sắc tối nhẹ ở mép dưới giúp khung kể chuyện nổi bật mà không che tranh
        GameObject vignetteObj = new GameObject("BottomVignette");
        vignetteObj.transform.SetParent(bgObj.transform, false);
        RectTransform vigRt = vignetteObj.AddComponent<RectTransform>();
        vigRt.anchorMin = new Vector2(0f, 0f);
        vigRt.anchorMax = new Vector2(1f, 0.44f);
        vigRt.offsetMin = Vector2.zero;
        vigRt.offsetMax = Vector2.zero;
        Image vigImg = vignetteObj.AddComponent<Image>();
        vigImg.sprite = GetBottomGradientSprite();
        vigImg.color = new Color(0.02f, 0.024f, 0.05f, 0.86f);
        vigImg.raycastTarget = false;

        // 4. Lớp phủ làm mờ chuyển cảnh (Fade) giữa các slide
        GameObject fadeObj = new GameObject("SlideFadeOverlay");
        fadeObj.transform.SetParent(bgObj.transform, false);
        RectTransform fadeRt = fadeObj.AddComponent<RectTransform>();
        StretchFull(fadeRt);
        Image fadeImg = fadeObj.AddComponent<Image>();
        fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 1f);
        fadeImg.raycastTarget = false;

        // 5. Khung kể chuyện đặt ở CHÍNH GIỮA ngay phía bên DƯỚI màn hình
        GameObject storyBox = new GameObject("StoryNarrationBox");
        storyBox.transform.SetParent(bgObj.transform, false);
        RectTransform boxRt = storyBox.AddComponent<RectTransform>();
        boxRt.anchorMin = new Vector2(0.5f, 0f);
        boxRt.anchorMax = new Vector2(0.5f, 0f);
        boxRt.pivot = new Vector2(0.5f, 0f);
        boxRt.anchoredPosition = new Vector2(0f, 34f);
        boxRt.sizeDelta = new Vector2(1260f, 224f);

        Image boxBg = storyBox.AddComponent<Image>();
        boxBg.color = new Color(0.045f, 0.055f, 0.095f, 0.90f);
        Outline boxOutline = storyBox.AddComponent<Outline>();
        boxOutline.effectColor = new Color(0.84f, 0.64f, 0.24f, 0.45f);
        boxOutline.effectDistance = new Vector2(1.5f, -1.5f);
        Shadow boxShadow = storyBox.AddComponent<Shadow>();
        boxShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        boxShadow.effectDistance = new Vector2(0f, -6f);

        // Cho phép click vào khung kể chuyện để chuyển nhanh sang cảnh tiếp theo nếu đọc xong sớm
        Button boxAdvanceBtn = storyBox.AddComponent<Button>();
        boxAdvanceBtn.transition = Selectable.Transition.None;
        boxAdvanceBtn.onClick.AddListener(() => advanceRequested = true);

        // Thanh viền sáng mảnh trên đỉnh khung kể chuyện
        GameObject topAccentObj = new GameObject("TopAccentBar");
        topAccentObj.transform.SetParent(storyBox.transform, false);
        RectTransform topAccentRt = topAccentObj.AddComponent<RectTransform>();
        topAccentRt.anchorMin = new Vector2(0f, 1f);
        topAccentRt.anchorMax = new Vector2(1f, 1f);
        topAccentRt.pivot = new Vector2(0.5f, 1f);
        topAccentRt.anchoredPosition = Vector2.zero;
        topAccentRt.sizeDelta = new Vector2(0f, 3.5f);
        Image topAccentImg = topAccentObj.AddComponent<Image>();
        topAccentImg.color = new Color(0.92f, 0.72f, 0.25f, 1f);
        topAccentImg.raycastTarget = false;

        // Nhãn chương / số trang (góc trái trên của khung kể chuyện)
        TextMeshProUGUI tagTxt = CreateAnchoredText(
            storyBox.transform, "TagText", font, "", 19, FontStyles.Bold,
            new Color(0.92f, 0.72f, 0.25f, 1f), TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 1f), new Vector2(0.65f, 1f), new Vector2(36f, -40f), new Vector2(0f, -12f));

        // Gợi ý nhỏ góc phải trên của khung kể chuyện
        TextMeshProUGUI hintTxt = CreateAnchoredText(
            storyBox.transform, "HintText", font, "Tự động chuyển cảnh  ·  [SPACE] Tiếp", 16, FontStyles.Normal,
            new Color(0.66f, 0.72f, 0.82f, 0.85f), TextAlignmentOptions.MidlineRight,
            new Vector2(0.55f, 1f), new Vector2(1f, 1f), new Vector2(0f, -40f), new Vector2(-36f, -12f));

        // Tiêu đề cảnh (chính giữa)
        TextMeshProUGUI titleTxt = CreateAnchoredText(
            storyBox.transform, "TitleText", font, "", 30, FontStyles.Bold,
            Color.white, TextAlignmentOptions.Center,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(40f, -84f), new Vector2(-40f, -42f));

        // Lời kể chuyện (chính giữa khung)
        TextMeshProUGUI bodyTxt = CreateAnchoredText(
            storyBox.transform, "BodyText", font, "", 24, FontStyles.Normal,
            new Color(0.91f, 0.94f, 0.98f, 1f), TextAlignmentOptions.Center,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(44f, 20f), new Vector2(-44f, -86f));
        bodyTxt.enableAutoSizing = true;
        bodyTxt.fontSizeMin = 18;
        bodyTxt.fontSizeMax = 24;

        // Thanh tiến trình tự động chuyển cảnh nằm sát mép dưới khung kể chuyện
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
        progressFillImg.color = new Color(0.92f, 0.72f, 0.25f, 0.95f);
        progressFillImg.raycastTarget = false;

        // 6. Nút SKIP nằm ở GÓC TRÊN BÊN TRÁI màn hình
        Button skipBtn = CreateCornerSkipButton(bgObj.transform, font, out Image skipBgImg);
        skipBtn.onClick.AddListener(() =>
        {
            skipRequested = true;
        });

        // Chạy tuần tự từng cảnh với hiệu ứng fade & tự động chuyển cảnh
        for (int i = 0; i < slides.Length; i++)
        {
            StorySlide s = slides[i];
            Sprite sp = LoadStorySprite(s.ResourcePath);
            artImg.sprite = sp;
            if (sp != null && sp.rect.height > 0f)
            {
                artFitter.aspectRatio = sp.rect.width / sp.rect.height;
            }

            tagTxt.text = s.Tag;
            tagTxt.color = s.AccentColor;
            titleTxt.text = s.Title;
            bodyTxt.text = s.Body;
            topAccentImg.color = s.AccentColor;
            boxOutline.effectColor = new Color(s.AccentColor.r, s.AccentColor.g, s.AccentColor.b, 0.55f);
            progressFillImg.color = s.AccentColor;
            hintTxt.text = (i == slides.Length - 1)
                ? "Tự động hoàn tất  ·  [SPACE] Kết thúc"
                : "Tự động chuyển cảnh  ·  [SPACE] Tiếp";

            progressFillRt.anchorMax = new Vector2(0f, 1f);

            SFXManager.Play(i == 0 ? "sfx_area_banner" : "sfx_ui_click", 0.72f);

            advanceRequested = false;
            skipRequested = false;

            // Fade in bức tranh mới
            float t = 0f;
            while (t < FadeInDuration && !skipRequested)
            {
                t += Time.unscaledDeltaTime;
                float a = 1f - Mathf.Clamp01(t / FadeInDuration);
                fadeImg.color = new Color(0.01f, 0.012f, 0.025f, a);
                yield return null;
            }
            fadeImg.color = new Color(0.01f, 0.012f, 0.025f, 0f);
            if (skipRequested) break;

            // Tự động đếm thời gian đọc và chuyển cảnh (vẫn cho phép Space/Click qua nhanh hoặc ESC/Skip bỏ qua)
            float slideDuration = ResolveSlideDuration(s);
            float elapsed = 0f;
            advanceRequested = false;

            while (elapsed < slideDuration && !skipRequested)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / slideDuration);
                progressFillRt.anchorMax = new Vector2(progress, 1f);

                if (advanceRequested && elapsed >= InputGraceDelay)
                {
                    break;
                }
                yield return null;
            }

            if (skipRequested)
            {
                SFXManager.Play("sfx_ui_click", 0.65f);
                break;
            }

            // Fade out mượt sang cảnh kế tiếp (hoặc kết thúc)
            t = 0f;
            while (t < FadeOutDuration && !skipRequested)
            {
                t += Time.unscaledDeltaTime;
                float a = Mathf.Clamp01(t / FadeOutDuration);
                fadeImg.color = new Color(0.01f, 0.012f, 0.025f, a);
                yield return null;
            }

            if (skipRequested)
            {
                SFXManager.Play("sfx_ui_click", 0.65f);
                break;
            }
        }

        SFXManager.Play("sfx_ui_click", 0.65f);
        if (canvasObj != null) Destroy(canvasObj);
        activeCanvasObj = null;
        Time.timeScale = prevTimeScale <= 0f ? 1f : prevTimeScale;
        isPlayingCutscene = false;
        onFinished?.Invoke();
    }

    public static float ResolveSlideDuration(StorySlide slide)
    {
        if (slide.Duration > 0.5f) return slide.Duration;
        int len = string.IsNullOrEmpty(slide.Body) ? 0 : slide.Body.Length;
        return Mathf.Clamp(4.0f + len * 0.030f, 5.5f, 8.5f);
    }

    public static Sprite LoadStorySprite(string resourcePath)
    {
        if (string.IsNullOrEmpty(resourcePath)) return null;

        Sprite sp = Resources.Load<Sprite>(resourcePath);
        if (sp != null) return sp;

        Texture2D tex = Resources.Load<Texture2D>(resourcePath);
        if (tex != null)
        {
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
        }
        return null;
    }

    public static TMP_FontAsset ResolveUiFont()
    {
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/SegoeUI SDF");
        return font != null ? font : TMP_Settings.defaultFontAsset;
    }

    public static Sprite GetBottomGradientSprite()
    {
        if (cachedGradientSprite != null) return cachedGradientSprite;

        const int height = 64;
        Texture2D tex = new Texture2D(1, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < height; y++)
        {
            float t = 1f - (float)y / (height - 1); // 1 ở đáy, 0 ở đỉnh
            float alpha = t * t;
            tex.SetPixel(0, y, new Color(1f, 1f, 1f, alpha));
        }
        tex.Apply();
        cachedGradientSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, height), new Vector2(0.5f, 0.5f), 1f);
        return cachedGradientSprite;
    }

    private static void EnsureEventSystem()
    {
        EventSystem existing = EventSystem.current != null
            ? EventSystem.current
            : FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include);

        if (existing == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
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

    private static Button CreateCornerSkipButton(Transform parent, TMP_FontAsset font, out Image bgImg)
    {
        GameObject btnObj = new GameObject("SkipCutsceneButton");
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(36f, -32f);
        rt.sizeDelta = new Vector2(204f, 48f);

        bgImg = btnObj.AddComponent<Image>();
        bgImg.color = new Color(0.06f, 0.075f, 0.13f, 0.84f);

        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.92f, 0.72f, 0.25f, 0.65f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = bgImg;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.18f, 1.12f, 0.96f, 1f);
        cb.pressedColor = new Color(0.82f, 0.78f, 0.70f, 1f);
        btn.colors = cb;

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        StretchFull(trt);

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = "BỎ QUA  [ESC]";
        tmp.fontSize = 20;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(0.95f, 0.86f, 0.62f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        return btn;
    }
}
