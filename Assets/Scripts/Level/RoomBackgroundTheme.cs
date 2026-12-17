using UnityEngine;

/// <summary>
/// Holds a multi-layer dynamic Parallax background theme for one or more rooms
/// and handles smooth alpha crossfading driven by SlumRoomCameraManager.
/// Inactive themes automatically disable themselves at alpha 0 to save draw calls.
/// </summary>
public class RoomBackgroundTheme : MonoBehaviour
{
    [Header("Theme Info")]
    public string themeName = "SlumsDefault";

    [Tooltip("Sorting order threshold at or below which layers are treated as opaque base backdrops (held underneath during crossfade to prevent dark dips).")]
    [SerializeField] private int baseBackdropMaxOrder = -25;

    private SpriteRenderer[] renderers;
    private float[] baseAlphas;
    private int[] baseSortingOrders;
    private bool[] isBaseBackdrop;
    private ParallaxLayer[] parallaxLayers;
    private bool cached;

    private float currentAlpha = 1f;
    private float targetAlpha = 1f;
    private float fadeSpeed = 2f;
    private bool holdBaseBackdropUntilDeactivate;

    public float CurrentAlpha => currentAlpha;
    public bool IsFadingOut => targetAlpha <= 0.001f && currentAlpha > 0.001f;

    private void Awake()
    {
        CacheComponents();
    }

    public void CacheComponents()
    {
        if (cached) return;

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        baseAlphas = new float[renderers.Length];
        baseSortingOrders = new int[renderers.Length];
        isBaseBackdrop = new bool[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            baseAlphas[i] = renderers[i].color.a;
            baseSortingOrders[i] = renderers[i].sortingOrder;
            isBaseBackdrop[i] = renderers[i].sortingOrder <= baseBackdropMaxOrder;
        }

        parallaxLayers = GetComponentsInChildren<ParallaxLayer>(true);
        cached = true;
    }

    public void SnapLayersToCamera(Transform cam = null)
    {
        CacheComponents();
        for (int i = 0; i < parallaxLayers.Length; i++)
        {
            if (parallaxLayers[i] != null)
            {
                parallaxLayers[i].SnapToCamera(cam);
            }
        }
    }

    public void SetImmediate(bool visible, Transform cam = null)
    {
        CacheComponents();
        currentAlpha = visible ? 1f : 0f;
        targetAlpha = currentAlpha;
        holdBaseBackdropUntilDeactivate = false;

        if (visible)
        {
            gameObject.SetActive(true);
            SnapLayersToCamera(cam);
            ApplySortingBoost(0);
            ApplyAlpha(1f, holdBase: false);
        }
        else
        {
            ApplySortingBoost(0);
            ApplyAlpha(0f, holdBase: false);
            gameObject.SetActive(false);
        }
    }

    public void FadeIn(float duration, Transform cam = null, bool renderAboveOutgoing = true)
    {
        CacheComponents();
        bool wasInactive = !gameObject.activeSelf || currentAlpha <= 0.001f;

        gameObject.SetActive(true);
        if (wasInactive)
        {
            currentAlpha = 0f;
            SnapLayersToCamera(cam);
        }

        holdBaseBackdropUntilDeactivate = false;
        ApplySortingBoost(renderAboveOutgoing ? 1 : 0);
        targetAlpha = 1f;
        fadeSpeed = duration > 0.01f ? (1f / duration) : 100f;
        ApplyAlpha(currentAlpha, holdBase: false);
    }

    public void FadeOut(float duration, bool holdOpaqueBaseUnderIncoming = true)
    {
        CacheComponents();
        if (!gameObject.activeSelf)
        {
            currentAlpha = 0f;
            targetAlpha = 0f;
            return;
        }

        holdBaseBackdropUntilDeactivate = holdOpaqueBaseUnderIncoming;
        ApplySortingBoost(0);
        targetAlpha = 0f;
        fadeSpeed = duration > 0.01f ? (1f / duration) : 100f;
    }

    private void Update()
    {
        if (!cached) CacheComponents();
        if (Mathf.Approximately(currentAlpha, targetAlpha)) return;

        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, fadeSpeed * Time.unscaledDeltaTime);
        ApplyAlpha(currentAlpha, holdBaseBackdropUntilDeactivate);

        if (targetAlpha <= 0.001f && currentAlpha <= 0.001f)
        {
            holdBaseBackdropUntilDeactivate = false;
            ApplySortingBoost(0);
            ApplyAlpha(0f, holdBase: false);
            gameObject.SetActive(false);
        }
        else if (targetAlpha >= 0.999f && currentAlpha >= 0.999f)
        {
            ApplySortingBoost(0);
            ApplyAlpha(1f, holdBase: false);
        }
    }

    private void ApplySortingBoost(int boost)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].sortingOrder = baseSortingOrders[i] + boost;
            }
        }
    }

    private void ApplyAlpha(float normalizedAlpha, bool holdBase)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            float factor = (holdBase && isBaseBackdrop[i]) ? 1f : normalizedAlpha;
            Color c = renderers[i].color;
            c.a = baseAlphas[i] * factor;
            renderers[i].color = c;
        }
    }
}
