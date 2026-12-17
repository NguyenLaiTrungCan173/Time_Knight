using System.Collections;
using UnityEngine;

/// <summary>
/// Đá/gạch rơi từ trần đấu trường khi Boss Golem Phế Thải đập tay xuống đất (GDD Phần 5).
/// Hiển thị vết xám mờ báo trước vị trí rơi (vệt dọc mờ + bóng mờ trên sàn), rung cảnh báo trên trần rồi rơi xuống.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class GolemFallingRock : MonoBehaviour
{
    [Header("Thông số rơi & sát thương")]
    [SerializeField] private float warningDuration = 0.75f;
    [SerializeField] private float fallGravityScale = 3.8f;
    [SerializeField] private float heartDamage = 1f;
    [SerializeField] private float maxLifetime = 5.0f;
    [SerializeField] private LayerMask groundLayer = 1 << 8;

    [Header("Vết xám mờ báo vị trí rơi")]
    [SerializeField] private bool showWarningTelegraph = true;
    [SerializeField] private float telegraphWidth = 1.65f;
    [SerializeField] private Color beamWarningColor = new Color(0.72f, 0.72f, 0.76f, 0.18f);
    [SerializeField] private Color floorMarkColor = new Color(0.60f, 0.60f, 0.64f, 0.42f);
    [SerializeField] private int telegraphSortingOrder = 4;

    private static Sprite cachedSoftRectSprite;
    private static Sprite cachedSoftOvalSprite;
    private static Material cachedUnlitSpriteMaterial;

    private Rigidbody2D rb;
    private CircleCollider2D col;
    private SpriteRenderer rockSr;
    private bool isFalling;
    private float spawnTime;
    private float landingY;
    private bool hasExplicitFloorY;

    private GameObject warningRoot;
    private SpriteRenderer beamRenderer;
    private SpriteRenderer floorMarkRenderer;

    public void Initialize(float delayBeforeDrop = 0.75f, float hearts = 1f, float floorY = float.NaN)
    {
        warningDuration = Mathf.Max(0.25f, delayBeforeDrop);
        heartDamage = hearts;
        if (!float.IsNaN(floorY))
        {
            landingY = floorY;
            hasExplicitFloorY = true;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        rockSr = GetComponent<SpriteRenderer>();
        if (col != null) col.isTrigger = true;
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Start()
    {
        spawnTime = Time.time;
        ResolveLandingY();
        if (showWarningTelegraph)
        {
            CreateWarningTelegraph();
        }
        StartCoroutine(DropRoutine());
    }

    private void OnDestroy()
    {
        if (warningRoot != null)
        {
            Destroy(warningRoot);
        }
    }

    private void Update()
    {
        if (Time.time - spawnTime >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }

        UpdateWarningTelegraph();
    }

    private void ResolveLandingY()
    {
        if (hasExplicitFloorY) return;

        // Raycast xuống tìm mặt sàn nếu chưa được truyền floorY trực tiếp
        RaycastHit2D hit = Physics2D.Raycast(transform.position + Vector3.down * 1.5f, Vector2.down, 45f, groundLayer);
        landingY = hit.collider != null ? hit.point.y : transform.position.y - 26f;
    }

    private void CreateWarningTelegraph()
    {
        EnsureCachedTelegraphAssets();

        warningRoot = new GameObject("FallingRock_WarningTelegraph");
        warningRoot.transform.position = new Vector3(transform.position.x, landingY, 0f);

        int sortLayerId = rockSr != null ? rockSr.sortingLayerID : 0;
        float columnHeight = Mathf.Max(1.5f, transform.position.y - landingY);

        // 1. Vệt xám mờ thẳng đứng từ sàn lên trần để người chơi dễ thấy quỹ đạo rơi
        GameObject beamObj = new GameObject("WarningBeam");
        beamObj.transform.SetParent(warningRoot.transform, false);
        beamObj.transform.localPosition = new Vector3(0f, columnHeight * 0.5f, 0f);
        beamObj.transform.localScale = new Vector3(telegraphWidth, columnHeight, 1f);

        beamRenderer = beamObj.AddComponent<SpriteRenderer>();
        beamRenderer.sprite = cachedSoftRectSprite;
        if (cachedUnlitSpriteMaterial != null) beamRenderer.sharedMaterial = cachedUnlitSpriteMaterial;
        beamRenderer.color = beamWarningColor;
        beamRenderer.sortingLayerID = sortLayerId;
        beamRenderer.sortingOrder = telegraphSortingOrder;

        // 2. Vết xám mờ đậm hơn một chút ngay tại điểm tiếp đất trên mặt sàn
        GameObject floorObj = new GameObject("WarningFloorMark");
        floorObj.transform.SetParent(warningRoot.transform, false);
        floorObj.transform.localPosition = new Vector3(0f, 0.14f, 0f);
        floorObj.transform.localScale = new Vector3(telegraphWidth * 1.45f, 0.55f, 1f);

        floorMarkRenderer = floorObj.AddComponent<SpriteRenderer>();
        floorMarkRenderer.sprite = cachedSoftOvalSprite;
        if (cachedUnlitSpriteMaterial != null) floorMarkRenderer.sharedMaterial = cachedUnlitSpriteMaterial;
        floorMarkRenderer.color = floorMarkColor;
        floorMarkRenderer.sortingLayerID = sortLayerId;
        floorMarkRenderer.sortingOrder = telegraphSortingOrder + 1;
    }

    private void UpdateWarningTelegraph()
    {
        if (warningRoot == null) return;

        float elapsed = Time.time - spawnTime;
        float progress = Mathf.Clamp01(elapsed / Mathf.Max(0.05f, warningDuration));
        float pulse = 0.85f + 0.15f * Mathf.Sin(elapsed * 18f);

        if (beamRenderer != null)
        {
            Color c = beamWarningColor;
            // Nhấp nháy nhẹ rõ dần khi sắp rơi, giữ mờ đều lúc gạch đang lao xuống
            c.a = isFalling
                ? beamWarningColor.a * 0.85f
                : Mathf.Lerp(beamWarningColor.a * 0.65f, beamWarningColor.a * 1.45f, progress) * pulse;
            beamRenderer.color = c;
        }

        if (floorMarkRenderer != null)
        {
            Color c = floorMarkColor;
            c.a = isFalling
                ? Mathf.Min(0.65f, floorMarkColor.a * 1.35f)
                : Mathf.Lerp(floorMarkColor.a * 0.7f, floorMarkColor.a * 1.35f, progress) * pulse;
            floorMarkRenderer.color = c;

            float scaleBoost = isFalling ? 1.08f : Mathf.Lerp(0.85f, 1.05f, progress);
            floorMarkRenderer.transform.localScale = new Vector3(telegraphWidth * 1.45f * scaleBoost, 0.55f * scaleBoost, 1f);
        }
    }

    private static void EnsureCachedTelegraphAssets()
    {
        if (cachedUnlitSpriteMaterial == null)
        {
            Shader unlitShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (unlitShader == null) unlitShader = Shader.Find("Sprites/Default");
            if (unlitShader != null)
            {
                cachedUnlitSpriteMaterial = new Material(unlitShader);
            }
        }

        if (cachedSoftRectSprite == null)
        {
            const int w = 32;
            const int h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < h; y++)
            {
                // Mờ dần lên phía trên, rõ hơn ở gần mặt sàn
                float v = (float)y / (h - 1);
                float verticalFade = Mathf.Lerp(1f, 0.25f, v);
                for (int x = 0; x < w; x++)
                {
                    float u = Mathf.Abs(((float)x / (w - 1)) * 2f - 1f); // 0 ở tâm, 1 ở mép
                    float edgeFade = Mathf.Clamp01(1f - u * u);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, edgeFade * verticalFade));
                }
            }
            tex.Apply();
            cachedSoftRectSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w);
        }

        if (cachedSoftOvalSprite == null)
        {
            const int w = 48;
            const int h = 24;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < h; y++)
            {
                float ny = ((float)y / (h - 1)) * 2f - 1f;
                for (int x = 0; x < w; x++)
                {
                    float nx = ((float)x / (w - 1)) * 2f - 1f;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float alpha = Mathf.Clamp01(1f - d);
                    alpha = alpha * alpha * (3f - 2f * alpha); // smoothstep cho mép mờ tự nhiên
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            cachedSoftOvalSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w);
        }
    }

    private IEnumerator DropRoutine()
    {
        // Pha rung cảnh báo trên trần để Player kịp nhìn vết xám mờ và né
        Vector3 origin = transform.position;
        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            float shake = Mathf.Sin(elapsed * 45f) * 0.16f;
            transform.position = origin + new Vector3(shake, 0f, 0f);
            yield return null;
        }

        transform.position = origin;
        isFalling = true;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = fallGravityScale;
            rb.angularVelocity = Random.Range(-220f, 220f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFalling || other == null) return;

        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph == null) ph = other.GetComponentInParent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeHeartDamage(heartDamage, transform.position, applyKnockback: true);
            Destroy(gameObject);
            return;
        }

        // Chạm sàn / địa hình (chỉ vỡ sau khi đã rơi khỏi vùng trần ít nhất 0.2s)
        if (((1 << other.gameObject.layer) & groundLayer.value) != 0 && Time.time - spawnTime > warningDuration + 0.18f)
        {
            Destroy(gameObject);
        }
    }
}
