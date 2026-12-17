using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý máu, hiệu ứng trúng đòn, knockback, thưởng Mảnh Thời Gian khi chết
/// và tự hồi sinh tại vị trí gốc khi Player nghỉ tại Checkpoint (ngoại trừ Boss / Mini-Boss theo GDD).
/// </summary>
[DisallowMultipleComponent]
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Cấu hình chỉ số")]
    [SerializeField] private EnemyStatsSO stats;
    [SerializeField] private int fallbackMaxHp = 35;
    [SerializeField] private int fallbackTimeShards = 5;

    [Header("Phản hồi thị giác")]
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.42f, 0.36f, 1f);
    [SerializeField] private float hitFlashDuration = 0.11f;
    [SerializeField] private float deathFadeDuration = 0.25f;
    [SerializeField] private bool playDeathAnimBeforeHide = false;
    [SerializeField] private float deathAnimDuration = 1.0f;
    [SerializeField] private bool keepCorpseVisibleAfterDeath = false;
    [SerializeField] private bool showMiniHealthBar = false;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0f, 4.2f, 0f);

    [Header("Âm thanh (Tùy chọn)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hurtSfx;
    [SerializeField] private AudioClip deathSfx;

    private Rigidbody2D rb;
    private Animator anim;
    private bool hasAnimHurt;
    private bool hasAnimDie;
    private bool hasAnimIsDead;
    private SpriteRenderer[] spriteRenderers;
    private Color[] baseColors;
    private Collider2D[] allColliders;
    private MonoBehaviour[] aiScripts;

    private Vector3 homePosition;
    private Vector3 homeScale;

    private int maxHp;
    private int currentHp;
    private float knockbackTimer;
    private bool isDead;

    private Coroutine flashRoutine;
    private Coroutine deathRoutine;

    // Lightweight world-space mini HP bar (shown only while damaged)
    private GameObject healthBarRoot;
    private Transform healthBarFill;
    private float healthBarBaseWidth = 2.2f;

    public EnemyStatsSO Stats => stats;
    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;
    public bool IsDead => isDead;
    public bool IsStunned => knockbackTimer > 0f;
    public bool DeferDeathFade { get; set; }
    public Vector3 HomePosition => homePosition;

    public event Action OnDamaged;
    public event Action OnDied;
    public event Action OnRespawned;

    /// <summary>
    /// Khi bật (VD: quái Elite / Boss đang trong hoạt ảnh ra đòn), kẻ địch vẫn nhận sát thương & nháy đỏ
    /// nhưng KHÔNG bị ngắt animation bởi trigger Hurt và không bị bật knockback ngang làm lệch đòn đánh.
    /// </summary>
    public bool HasSuperArmor { get; set; }

    /// <summary>
    /// Tùy chọn lọc sát thương đầu vào (VD: Gã đồ tể đỡ đòn chém từ phía trước bằng khiên).
    /// Trả về false để chặn hoàn toàn đòn đánh.
    /// </summary>
    public Func<Vector2, bool> DamageFilter;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        CacheAnimatorParams();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        homePosition = transform.position;
        homeScale = transform.localScale;

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        baseColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            baseColors[i] = spriteRenderers[i] != null ? spriteRenderers[i].color : Color.white;
        }

        allColliders = GetComponentsInChildren<Collider2D>(true);

        // Cache sibling AI MonoBehaviours to disable cleanly on death and re-enable on respawn
        MonoBehaviour[] allScripts = GetComponents<MonoBehaviour>();
        var aiList = new System.Collections.Generic.List<MonoBehaviour>();
        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] != null && allScripts[i] != this && !(allScripts[i] is EnemyContactDamage) && !(allScripts[i] is SewersEnemySpecial))
            {
                aiList.Add(allScripts[i]);
            }
        }
        aiScripts = aiList.ToArray();

        if (hurtSfx == null) hurtSfx = SFXManager.GetClip("sfx_enemy_hurt");
        if (deathSfx == null) deathSfx = SFXManager.GetClip("sfx_enemy_death");

        maxHp = stats != null ? Mathf.Max(1, stats.maxHp) : Mathf.Max(1, fallbackMaxHp);
        currentHp = maxHp;

        if (showMiniHealthBar)
        {
            BuildMiniHealthBar();
        }
    }

    private void OnEnable()
    {
        SlumWorldState.OnCheckpointRested += HandleCheckpointRested;
    }

    private void OnDisable()
    {
        SlumWorldState.OnCheckpointRested -= HandleCheckpointRested;
    }

    private void Update()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer = Mathf.Max(0f, knockbackTimer - Time.deltaTime);
        }

        // Keep mini health bar upright regardless of localScale.x flip
        if (healthBarRoot != null && healthBarRoot.activeSelf)
        {
            float signX = transform.localScale.x < 0f ? -1f : 1f;
            Vector3 s = healthBarRoot.transform.localScale;
            s.x = Mathf.Abs(s.x) * signX;
            healthBarRoot.transform.localScale = s;
        }
    }

    public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
    {
        if (isDead || amount <= 0) return false;
        if (DamageFilter != null && !DamageFilter(attackerPosition)) return false;

        currentHp = Mathf.Max(0, currentHp - amount);
        UpdateMiniHealthBar();
        OnDamaged?.Invoke();

        if (!HasSuperArmor && rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            float pushDir = transform.position.x >= attackerPosition.x ? 1f : -1f;
            float speed = stats != null ? stats.knockbackSpeed : knockbackForce;
            float dur = stats != null ? stats.knockbackDuration : 0.16f;
            knockbackTimer = dur;

            float upVel = rb.gravityScale > 0.01f ? Mathf.Max(rb.linearVelocity.y, 4.5f) : 1.5f;
            rb.linearVelocity = new Vector2(pushDir * speed, upVel);
        }

        if (currentHp <= 0)
        {
            Die();
            return true;
        }

        PlaySfx(hurtSfx);
        if (!HasSuperArmor && hasAnimHurt && anim != null) anim.SetTrigger("Hurt");
        if (gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        return true;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        int reward = stats != null ? stats.timeShardsReward : fallbackTimeShards;
        if (reward > 0)
        {
            SlumWorldState.AddTimeShards(reward);
        }

        PlaySfx(deathSfx != null ? deathSfx : hurtSfx);

        if (healthBarRoot != null) healthBarRoot.SetActive(false);
        SetCombatActive(false);

        if (hasAnimIsDead && anim != null) anim.SetBool("IsDead", true);
        if (hasAnimDie && anim != null) anim.SetTrigger("Die");

        OnDied?.Invoke();

        if (DeferDeathFade)
        {
            if (spriteRenderers != null)
            {
                for (int i = 0; i < spriteRenderers.Length; i++)
                {
                    if (spriteRenderers[i] != null) spriteRenderers[i].enabled = true;
                }
            }
            return;
        }

        if (gameObject.activeInHierarchy)
        {
            if (deathRoutine != null) StopCoroutine(deathRoutine);
            deathRoutine = StartCoroutine(DeathFadeRoutine());
        }
    }

    public void FinishDeferredDeathHide()
    {
        if (spriteRenderers != null)
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null) spriteRenderers[i].enabled = false;
            }
        }
    }

    private void HandleCheckpointRested()
    {
        // GDD:
        // - Quái thường: luôn hồi sinh & hồi đầy máu khi ngồi Checkpoint hoặc khi Player chết/hồi sinh.
        // - Quái Elite / Boss: đã bị tiêu diệt thì KHÔNG hồi sinh; nếu CHƯA bị tiêu diệt thì hồi đầy máu & reset vị trí.
        if (stats != null && stats.isBossOrMiniBoss)
        {
            if (isDead) return;
            RespawnAtHome();
            return;
        }

        RespawnAtHome();
    }

    public void RespawnAtHome()
    {
        if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
        if (deathRoutine != null) { StopCoroutine(deathRoutine); deathRoutine = null; }

        isDead = false;
        knockbackTimer = 0f;
        if (hasAnimIsDead && anim != null) anim.SetBool("IsDead", false);
        if (hurtSfx == null) hurtSfx = SFXManager.GetClip("sfx_enemy_hurt");
        if (deathSfx == null) deathSfx = SFXManager.GetClip("sfx_enemy_death");

        maxHp = stats != null ? Mathf.Max(1, stats.maxHp) : Mathf.Max(1, fallbackMaxHp);
        currentHp = maxHp;

        transform.position = homePosition;
        transform.localScale = homeScale;

        if (rb != null)
        {
            rb.simulated = true;
            rb.position = new Vector2(homePosition.x, homePosition.y);
            rb.linearVelocity = Vector2.zero;
        }

        RestoreBaseColors();
        SetCombatActive(true);
        UpdateMiniHealthBar();

        OnRespawned?.Invoke();
    }

    private void SetCombatActive(bool active)
    {
        if (allColliders != null)
        {
            for (int i = 0; i < allColliders.Length; i++)
            {
                if (allColliders[i] != null) allColliders[i].enabled = active;
            }
        }

        if (aiScripts != null)
        {
            for (int i = 0; i < aiScripts.Length; i++)
            {
                if (aiScripts[i] != null) aiScripts[i].enabled = active;
            }
        }

        if (rb != null)
        {
            if (!active) rb.linearVelocity = Vector2.zero;
            rb.simulated = active;
        }

        if (spriteRenderers != null)
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null) spriteRenderers[i].enabled = active;
            }
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].color = hitFlashColor;
        }

        yield return new WaitForSeconds(hitFlashDuration);

        if (!isDead) RestoreBaseColors();
        flashRoutine = null;
    }

    private IEnumerator DeathFadeRoutine()
    {
        // Keep sprite visible during death animation / fade-out
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].enabled = true;
        }

        if (playDeathAnimBeforeHide && deathAnimDuration > 0f)
        {
            RestoreBaseColors();
            yield return new WaitForSeconds(deathAnimDuration);
            if (keepCorpseVisibleAfterDeath)
            {
                deathRoutine = null;
                yield break;
            }
        }

        float elapsed = 0f;
        while (elapsed < deathFadeDuration)
        {
            elapsed += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsed / deathFadeDuration));
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null)
                {
                    Color c = playDeathAnimBeforeHide ? baseColors[i] : hitFlashColor;
                    spriteRenderers[i].color = new Color(c.r, c.g, c.b, a);
                }
            }
            yield return null;
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].enabled = false;
        }

        deathRoutine = null;
    }

    private void CacheAnimatorParams()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Hurt" && p.type == AnimatorControllerParameterType.Trigger) hasAnimHurt = true;
            else if (p.name == "Die" && p.type == AnimatorControllerParameterType.Trigger) hasAnimDie = true;
            else if (p.name == "IsDead" && p.type == AnimatorControllerParameterType.Bool) hasAnimIsDead = true;
        }
    }

    private void RestoreBaseColors()
    {
        if (spriteRenderers == null || baseColors == null) return;
        for (int i = 0; i < spriteRenderers.Length && i < baseColors.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].color = baseColors[i];
        }
    }

    private void BuildMiniHealthBar()
    {
        Sprite pixel = GetWhitePixelSprite();
        healthBarRoot = new GameObject("MiniHealthBar");
        healthBarRoot.transform.SetParent(transform, false);
        healthBarRoot.transform.localPosition = healthBarOffset;

        // Compensate for root scale so bar stays uniform size in world space
        float invScaleX = Mathf.Abs(transform.localScale.x) > 0.01f ? 1f / Mathf.Abs(transform.localScale.x) : 1f;
        float invScaleY = Mathf.Abs(transform.localScale.y) > 0.01f ? 1f / Mathf.Abs(transform.localScale.y) : 1f;
        healthBarRoot.transform.localScale = new Vector3(invScaleX, invScaleY, 1f);

        GameObject bgObj = new GameObject("Bg");
        bgObj.transform.SetParent(healthBarRoot.transform, false);
        bgObj.transform.localScale = new Vector3(healthBarBaseWidth + 0.14f, 0.34f, 1f);
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = pixel;
        bgSr.color = new Color(0.06f, 0.07f, 0.1f, 0.88f);
        bgSr.sortingLayerName = "Player";
        bgSr.sortingOrder = 10;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(healthBarRoot.transform, false);
        healthBarFill = fillObj.transform;
        SpriteRenderer fillSr = fillObj.AddComponent<SpriteRenderer>();
        fillSr.sprite = pixel;
        fillSr.color = new Color(0.86f, 0.24f, 0.22f, 1f);
        fillSr.sortingLayerName = "Player";
        fillSr.sortingOrder = 11;

        healthBarRoot.SetActive(false);
    }

    private void UpdateMiniHealthBar()
    {
        if (healthBarRoot == null || healthBarFill == null) return;

        bool shouldShow = !isDead && currentHp > 0 && currentHp < maxHp;
        healthBarRoot.SetActive(shouldShow);
        if (!shouldShow) return;

        float ratio = Mathf.Clamp01((float)currentHp / Mathf.Max(1, maxHp));
        float w = healthBarBaseWidth * ratio;
        healthBarFill.localScale = new Vector3(w, 0.2f, 1f);
        healthBarFill.localPosition = new Vector3(-(healthBarBaseWidth - w) * 0.5f, 0f, 0f);
    }

    private static Sprite cachedWhitePixel;
    private static Sprite GetWhitePixelSprite()
    {
        if (cachedWhitePixel == null)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            cachedWhitePixel = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        return cachedWhitePixel;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null) return;
        if (audioSource != null) audioSource.PlayOneShot(clip, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(clip, 0.85f, 0.08f);
    }

    public void Configure(EnemyStatsSO enemyStats, Vector3 barOffset)
    {
        stats = enemyStats;
        healthBarOffset = barOffset;
    }
}
