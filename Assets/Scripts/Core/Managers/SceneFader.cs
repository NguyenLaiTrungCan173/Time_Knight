using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    private static SceneFader instance;
    public static SceneFader Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<SceneFader>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("SceneFader");
                    instance = obj.AddComponent<SceneFader>();
                }
            }
            return instance;
        }
    }

    [Header("Cài đặt hiệu ứng mờ")]
    public Color fadeColor = Color.black;
    public float defaultFadeDuration = 0.5f;

    private Image fadeImage;
    private bool isFading;
    private float lastFadeDuration = 0.5f;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureFadeCanvas();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void EnsureFadeCanvas()
    {
        if (fadeImage != null) return;

        Canvas canvas = GetComponentInChildren<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("FadeCanvas");
            canvasObj.transform.SetParent(transform, false);

            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            canvasObj.AddComponent<CanvasScaler>();
        }

        fadeImage = canvas.GetComponentInChildren<Image>();
        if (fadeImage == null)
        {
            GameObject imgObj = new GameObject("FadeImage");
            imgObj.transform.SetParent(canvas.transform, false);

            fadeImage = imgObj.AddComponent<Image>();
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
            fadeImage.raycastTarget = false;

            RectTransform rect = fadeImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureFadeCanvas();
        if (fadeImage.color.a > 0.01f)
        {
            float fadeInTime = lastFadeDuration > 0f ? lastFadeDuration : defaultFadeDuration;
            StartCoroutine(FadeRoutine(1f, 0f, fadeInTime));
        }
    }

    public void FadeToScene(string sceneName, float duration = -1f)
    {
        if (isFading) return;
        float fadeTime = duration > 0f ? duration : defaultFadeDuration;
        lastFadeDuration = fadeTime;
        StartCoroutine(FadeAndLoadRoutine(sceneName, fadeTime));
    }

    private IEnumerator FadeAndLoadRoutine(string sceneName, float duration)
    {
        isFading = true;
        yield return FadeRoutine(0f, 1f, duration);
        SceneManager.LoadScene(sceneName);
        isFading = false;
    }

    private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float duration)
    {
        EnsureFadeCanvas();
        float elapsed = 0f;
        Color color = fadeColor;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;
            yield return null;
        }

        color.a = endAlpha;
        fadeImage.color = color;
    }
}
