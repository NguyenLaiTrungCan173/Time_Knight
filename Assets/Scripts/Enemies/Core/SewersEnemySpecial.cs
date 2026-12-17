using System.Collections;
using UnityEngine;

/// <summary>
/// Hành vi đặc thù của quái Cống Ngầm theo GDD (Phần 6.3):
/// - Muỗi Nước Thải (Muckfly) & Bọ Axit (AcidBug): phát nổ khi chết gây 2 tim sát thương (hỗ trợ delay + cảnh báo phồng/nhấp nháy trước khi nổ).
/// - Sên Bánh Răng (CogSnail): chỉ nhận sát thương khi đánh vào phần đầu phía trước; đánh vào vỏ (phía sau / trên đỉnh vỏ) bị chặn hoàn toàn + hiệu ứng tóe lửa kim loại.
/// </summary>
public class SewersEnemySpecial : MonoBehaviour
{
    public enum SpecialType
    {
        ExplodeOnDeath_2Hearts,
        FrontHeadOnlyArmor
    }

    [SerializeField] private SpecialType specialType = SpecialType.ExplodeOnDeath_2Hearts;
    [SerializeField] private float explosionRadius = 3.8f;

    [Header("Delay & Cảnh báo trước khi nổ")]
    [Tooltip("Thời gian trễ (giây) từ lúc chết tới khi phát nổ. 0 = nổ ngay lập tức.")]
    [SerializeField] private float explosionDelay = 0f;
    [SerializeField] private float explosionHeartDamage = 2f;
    [SerializeField] private float telegraphSwellMultiplier = 1.28f;
    [SerializeField] private float telegraphJitterAmplitude = 0.08f;
    [SerializeField] private Color telegraphPulseColor = new Color(0.62f, 1f, 0.22f, 1f);
    [SerializeField] private Color blastFlashColor = new Color(0.45f, 1f, 0.18f, 0.85f);

    [Header("Giáp vỏ Sên Bánh Răng (Chỉ nhận sát thương ở đầu)")]
    [SerializeField] private Color shellClangFlashColor = new Color(0.75f, 0.90f, 1f, 1f);

    private static Sprite cachedCircleSprite;
    private static Sprite cachedRingSprite;

    private EnemyHealth health;
    private EnemyPatrolAI patrolAI;
    private BoxCollider2D bodyBox;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Coroutine explodeRoutine;
    private Coroutine shellFlashRoutine;
    private GameObject activeTelegraphRing;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
        patrolAI = GetComponent<EnemyPatrolAI>();
        bodyBox = GetComponent<BoxCollider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i] != null ? renderers[i].color : Color.white;
        }

        if (health != null)
        {
            if (specialType == SpecialType.ExplodeOnDeath_2Hearts)
            {
                if (explosionDelay > 0.01f)
                {
                    health.DeferDeathFade = true;
                }
                health.OnDied += HandleExplodeDeath;
                health.OnRespawned += HandleRespawned;
            }
            else if (specialType == SpecialType.FrontHeadOnlyArmor)
            {
                health.DamageFilter = CheckHitFromFront;
                health.OnRespawned += HandleRespawned;
            }
        }
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDied -= HandleExplodeDeath;
            health.OnRespawned -= HandleRespawned;
        }
        CleanupTelegraph();
    }

    private void HandleRespawned()
    {
        if (explodeRoutine != null)
        {
            StopCoroutine(explodeRoutine);
            explodeRoutine = null;
        }
        if (shellFlashRoutine != null)
        {
            StopCoroutine(shellFlashRoutine);
            shellFlashRoutine = null;
        }
        CleanupTelegraph();
    }

    private int GetHeadFacingDirection()
    {
        if (patrolAI != null)
        {
            return patrolAI.FacingDir >= 0 ? 1 : -1;
        }
        // Fallback nếu không có EnemyPatrolAI: sprite CogSnail mặc định quay đầu sang trái
        return transform.localScale.x >= 0f ? -1 : 1;
    }

    private bool CheckHitFromFront(Vector2 attackerPos)
    {
        int headDir = GetHeadFacingDirection();

        Vector2 center;
        float halfWidth;
        float bottomY;
        float height;

        if (bodyBox != null)
        {
            Bounds b = bodyBox.bounds;
            center = b.center;
            halfWidth = Mathf.Max(0.25f, b.extents.x);
            bottomY = b.min.y;
            height = Mathf.Max(0.5f, b.size.y);
        }
        else
        {
            center = transform.position;
            halfWidth = 1.0f;
            bottomY = transform.position.y;
            height = 1.8f;
        }

        // relX > 0: phía trước đầu ốc sên; relX <= 0: phần thân giữa & vỏ phía sau
        float relX = (attackerPos.x - center.x) * headDir;
        float relY = attackerPos.y - bottomY;

        // 1. Đánh từ phía sau hoặc ngang giữa thân -> trúng vỏ cứng -> chặn sát thương
        bool hitFromBehindShell = relX <= halfWidth * 0.15f;

        // 2. Nhảy lên trên đỉnh vỏ chém xuống (pogo lên vỏ) -> trúng vỏ cứng -> chặn sát thương
        bool hitTopOfShell = relY > height * 0.85f && relX < halfWidth * 1.15f;

        if (hitFromBehindShell || hitTopOfShell)
        {
            PlayShellBlockFeedback(center, headDir, halfWidth, height);
            return false;
        }

        // Chỉ cho phép gây sát thương khi đòn đánh hướng thẳng vào phần đầu phía trước
        return true;
    }

    private void PlayShellBlockFeedback(Vector2 bodyCenter, int headDir, float halfWidth, float height)
    {
        SFXManager.Play("sfx_shield_block", 0.80f, 0.07f);
        Vector3 sparkPos = new Vector3(
            bodyCenter.x - headDir * (halfWidth * 0.35f),
            bodyCenter.y + height * 0.15f,
            0f);
        SpawnShellClangVfx(sparkPos);

        if (gameObject.activeInHierarchy)
        {
            if (shellFlashRoutine != null) StopCoroutine(shellFlashRoutine);
            shellFlashRoutine = StartCoroutine(ShellClangFlashRoutine());
        }
    }

    private IEnumerator ShellClangFlashRoutine()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null) renderers[i].color = shellClangFlashColor;
        }
        yield return new WaitForSeconds(0.10f);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null) renderers[i].color = originalColors[i];
        }
        shellFlashRoutine = null;
    }

    private void SpawnShellClangVfx(Vector3 pos)
    {
        EnsureVfxSprites();
        GameObject obj = new GameObject("ShellClangVFX");
        obj.transform.position = pos;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedRingSprite;
        sr.color = shellClangFlashColor;
        sr.sortingLayerName = renderers != null && renderers.Length > 0 && renderers[0] != null
            ? renderers[0].sortingLayerName
            : "Default";
        sr.sortingOrder = (renderers != null && renderers.Length > 0 && renderers[0] != null ? renderers[0].sortingOrder : 2) + 6;

        AcidBlastBurstAnim animComp = obj.AddComponent<AcidBlastBurstAnim>();
        animComp.Initialize(1.35f, shellClangFlashColor, 0.16f);
    }

    private void HandleExplodeDeath()
    {
        if (explodeRoutine != null)
        {
            StopCoroutine(explodeRoutine);
            explodeRoutine = null;
        }

        if (explosionDelay > 0.01f && gameObject.activeInHierarchy)
        {
            explodeRoutine = StartCoroutine(DelayedExplodeRoutine());
        }
        else
        {
            Detonate(GetBlastCenter());
        }
    }

    private IEnumerator DelayedExplodeRoutine()
    {
        Vector3 basePos = transform.position;
        Vector3 baseScale = transform.localScale;
        Vector3 blastCenter = GetBlastCenter();

        // Vòng tròn cảnh báo bán kính nổ giúp người chơi dễ né trong lúc delay
        activeTelegraphRing = CreateRingVisual(blastCenter, explosionRadius, new Color(telegraphPulseColor.r, telegraphPulseColor.g, telegraphPulseColor.b, 0.42f));
        SpriteRenderer ringSr = activeTelegraphRing != null ? activeTelegraphRing.GetComponent<SpriteRenderer>() : null;

        float elapsed = 0f;
        while (elapsed < explosionDelay)
        {
            if (health != null && !health.IsDead)
            {
                CleanupTelegraph();
                explodeRoutine = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / explosionDelay);

            float freq = Mathf.Lerp(10f, 34f, t * t);
            float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * freq);
            Color flashCol = Color.Lerp(telegraphPulseColor, Color.white, t * 0.45f);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = true;
                    renderers[i].color = Color.Lerp(originalColors[i], flashCol, 0.35f + 0.65f * pulse);
                }
            }

            float swell = Mathf.Lerp(1f, telegraphSwellMultiplier, t * t) + 0.05f * pulse * t;
            transform.localScale = new Vector3(
                Mathf.Sign(baseScale.x) * Mathf.Abs(baseScale.x) * swell,
                baseScale.y * swell,
                baseScale.z);

            float jitter = telegraphJitterAmplitude * t;
            transform.position = basePos + new Vector3(
                Random.Range(-jitter, jitter),
                Random.Range(-jitter * 0.5f, jitter * 0.5f),
                0f);

            if (ringSr != null)
            {
                float ringAlpha = Mathf.Lerp(0.22f, 0.72f, t) * (0.7f + 0.3f * pulse);
                ringSr.color = new Color(telegraphPulseColor.r, telegraphPulseColor.g, telegraphPulseColor.b, ringAlpha);
            }

            yield return null;
        }

        transform.position = basePos;
        transform.localScale = baseScale;
        CleanupTelegraph();

        Detonate(blastCenter);

        if (health != null)
        {
            health.FinishDeferredDeathHide();
        }
        explodeRoutine = null;
    }

    private Vector3 GetBlastCenter()
    {
        if (bodyBox != null)
        {
            return transform.TransformPoint(bodyBox.offset);
        }
        return transform.position;
    }

    private void Detonate(Vector3 center)
    {
        SFXManager.Play("sfx_acid_explode", 0.88f, 0.06f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, explosionRadius);
        foreach (Collider2D h in hits)
        {
            PlayerHealth ph = h.GetComponent<PlayerHealth>() ?? h.GetComponentInParent<PlayerHealth>();
            if (ph != null && !ph.IsDead)
            {
                ph.TakeHeartDamage(explosionHeartDamage, center);
                break;
            }
        }

        SpawnAcidBlastVfx(center, explosionRadius);
    }

    private void CleanupTelegraph()
    {
        if (activeTelegraphRing != null)
        {
            Destroy(activeTelegraphRing);
            activeTelegraphRing = null;
        }
    }

    private GameObject CreateRingVisual(Vector3 center, float radius, Color color)
    {
        EnsureVfxSprites();
        GameObject obj = new GameObject("AcidExplosionTelegraph");
        obj.transform.position = center;
        float diameter = radius * 2f;
        obj.transform.localScale = new Vector3(diameter, diameter, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedRingSprite;
        sr.color = color;
        sr.sortingLayerName = renderers != null && renderers.Length > 0 && renderers[0] != null
            ? renderers[0].sortingLayerName
            : "Default";
        sr.sortingOrder = (renderers != null && renderers.Length > 0 && renderers[0] != null ? renderers[0].sortingOrder : 2) + 5;
        return obj;
    }

    private void SpawnAcidBlastVfx(Vector3 center, float radius)
    {
        EnsureVfxSprites();
        GameObject obj = new GameObject("AcidExplosionBurstVFX");
        obj.transform.position = center;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedCircleSprite;
        sr.color = blastFlashColor;
        sr.sortingLayerName = renderers != null && renderers.Length > 0 && renderers[0] != null
            ? renderers[0].sortingLayerName
            : "Default";
        sr.sortingOrder = (renderers != null && renderers.Length > 0 && renderers[0] != null ? renderers[0].sortingOrder : 2) + 6;

        AcidBlastBurstAnim animComp = obj.AddComponent<AcidBlastBurstAnim>();
        animComp.Initialize(radius * 2f, blastFlashColor, 0.30f);
    }

    private static void EnsureVfxSprites()
    {
        if (cachedCircleSprite == null)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                    float a = d <= 1f ? Mathf.Clamp01(1f - d * d * 0.75f) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        if (cachedRingSprite == null)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                    bool inRing = d <= 1f && d >= 0.88f;
                    bool inInnerFill = d < 0.88f;
                    float a = inRing ? 1f : (inInnerFill ? 0.14f : 0f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }

    public void Configure(SpecialType type) => specialType = type;

    public void ConfigureExplosion(float delay, float radius, float heartDamage = 2f)
    {
        specialType = SpecialType.ExplodeOnDeath_2Hearts;
        explosionDelay = Mathf.Max(0f, delay);
        explosionRadius = Mathf.Max(0.5f, radius);
        explosionHeartDamage = Mathf.Max(0.5f, heartDamage);
    }

    private class AcidBlastBurstAnim : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float targetDiameter;
        private Color baseColor;
        private float duration;
        private float elapsed;

        public void Initialize(float diameter, Color color, float dur)
        {
            sr = GetComponent<SpriteRenderer>();
            targetDiameter = diameter;
            baseColor = color;
            duration = Mathf.Max(0.05f, dur);
            transform.localScale = Vector3.one * (targetDiameter * 0.25f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = Mathf.Lerp(targetDiameter * 0.25f, targetDiameter * 1.12f, 1f - (1f - t) * (1f - t));
            transform.localScale = new Vector3(scale, scale, 1f);
            if (sr != null)
            {
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - t));
            }
            if (elapsed >= duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
