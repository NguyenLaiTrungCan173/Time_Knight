using System.Collections;
using UnityEngine;

/// <summary>
/// Vùng làm chậm & ngưng đọng thời gian (Time Dilation / Stasis Zone) của Boss Baron Von Tempo ở Phase 2.
/// - Telegraph ngắn (0.65s) báo vùng đồng hồ vàng-tím trên sàn đấu.
/// - Duy trì trường làm chậm 50% tốc độ di chuyển trong 4.5s (buộc người chơi nhảy lên ban công/đèn chùm hoặc Dash thoát).
/// - Kết thúc bằng 1 xung nổ thời gian gây 1 tim sát thương nếu còn đứng bên trong.
/// </summary>
public class TemporalStasisZone : MonoBehaviour
{
    [SerializeField] private float warningDuration = 0.65f;
    [SerializeField] private float activeDuration = 4.5f;
    [SerializeField] private float zoneRadius = 7.0f;
    [SerializeField] private float slowMultiplier = 0.50f;
    [SerializeField] private int collapseHeartDamage = 1;

    private SpriteRenderer sr;
    private static Sprite cachedRingSprite;

    public void Initialize(float radius = 7.0f, float duration = 4.5f, float slow = 0.50f, int heartDamage = 1, Sprite customSprite = null, float warnTime = 0.65f)
    {
        zoneRadius = Mathf.Max(2f, radius);
        activeDuration = Mathf.Max(1f, duration);
        warningDuration = Mathf.Max(0.25f, warnTime);
        slowMultiplier = Mathf.Clamp(slow, 0.3f, 0.9f);
        collapseHeartDamage = Mathf.Clamp(heartDamage, 1, 2);

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = customSprite != null ? customSprite : GetOrCreateRingSprite();
        sr.sortingLayerName = "Object";
        sr.sortingOrder = 4;

        float diameter = zoneRadius * 2f;
        float spriteWidth = sr.sprite != null ? sr.sprite.bounds.size.x : 1f;
        float s = spriteWidth > 0.01f ? diameter / spriteWidth : diameter;
        transform.localScale = new Vector3(s, s * 0.45f, 1f);
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (sr == null) Initialize(zoneRadius, activeDuration, slowMultiplier, collapseHeartDamage);
        StartCoroutine(StasisFieldRoutine());
    }

    private IEnumerator StasisFieldRoutine()
    {
        // 1. Telegraph warning
        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.PingPong(elapsed * 8f, 1f);
            if (sr != null)
                sr.color = Color.Lerp(new Color(0.95f, 0.78f, 0.25f, 0.22f), new Color(0.65f, 0.35f, 0.98f, 0.55f), pulse);
            yield return null;
        }

        // 2. Active Time Dilation Slow Field
        elapsed = 0f;
        while (elapsed < activeDuration)
        {
            elapsed += Time.deltaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * 5.5f);
            bool nearCollapse = elapsed >= activeDuration - 0.85f;
            if (sr != null)
            {
                sr.color = nearCollapse
                    ? Color.Lerp(new Color(1f, 0.65f, 0.2f, 0.55f), new Color(1f, 0.22f, 0.28f, 0.85f), Mathf.PingPong(elapsed * 14f, 1f))
                    : Color.Lerp(new Color(0.45f, 0.25f, 0.85f, 0.38f), new Color(0.95f, 0.78f, 0.28f, 0.58f), pulse);
            }

            // Áp dụng làm chậm nếu Player đang ở trong bán kính trường thời gian
            Collider2D[] inside = Physics2D.OverlapCircleAll(transform.position, zoneRadius);
            foreach (Collider2D hit in inside)
            {
                if (hit == null || !hit.CompareTag("Player")) continue;
                PlayerController pc = hit.GetComponent<PlayerController>() ?? hit.GetComponentInParent<PlayerController>();
                if (pc != null)
                {
                    pc.ApplyTimeSlow(slowMultiplier, 0.22f);
                }
            }

            yield return null;
        }

        // 3. Final collapse pulse (1 tim sát thương nếu còn ở trong vùng)
        if (sr != null) sr.color = new Color(1f, 0.92f, 0.55f, 0.95f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, zoneRadius * 0.92f);
        foreach (Collider2D hit in hits)
        {
            if (hit == null || !hit.CompareTag("Player")) continue;
            HealthSystem hp = hit.GetComponent<HealthSystem>() ?? hit.GetComponentInParent<HealthSystem>();
            if (hp != null && !hp.IsDead)
            {
                hp.TakeDamage(collapseHeartDamage, transform.position);
            }
            break;
        }

        yield return new WaitForSeconds(0.18f);
        Destroy(gameObject);
    }

    private static Sprite GetOrCreateRingSprite()
    {
        if (cachedRingSprite != null) return cachedRingSprite;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - half) / half;
                float dy = (y + 0.5f - half) / half;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > 1f)
                {
                    tex.SetPixel(x, y, Color.clear);
                }
                else if (d >= 0.88f)
                {
                    tex.SetPixel(x, y, new Color(1f, 0.92f, 0.55f, 0.95f));
                }
                else if (d >= 0.78f && ((x + y) % 6 < 3))
                {
                    tex.SetPixel(x, y, new Color(0.75f, 0.55f, 1f, 0.72f));
                }
                else
                {
                    float alpha = Mathf.Lerp(0.42f, 0.16f, d);
                    tex.SetPixel(x, y, new Color(0.68f, 0.48f, 0.98f, alpha));
                }
            }
        }
        tex.Apply();
        cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
        return cachedRingSprite;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.75f, 0.45f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, zoneRadius);
    }
}
