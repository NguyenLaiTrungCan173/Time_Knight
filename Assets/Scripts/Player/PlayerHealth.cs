using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Hệ thống Máu của Player theo GDD Time Knight (Phần 3 & Phần 6):
/// - Lv1: 100 HP (5 tim, mỗi tim 20 HP), nâng cấp tối đa Lv10: 200 HP (10 tim) đồng bộ SlumWorldState.
/// - Khung bất tử (i-frames): 0.6s kể từ khi nhận sát thương.
/// - Giữ phím E: tiêu hao 4 mốc đồng hồ năng lượng để hồi 2 tim (40 HP).
///   Nếu bị đánh trong lúc đang tụ hồi máu -> hủy hồi máu, vẫn mất 4 mốc năng lượng và nhận sát thương bình thường.
/// - Vật phẩm bị động Chuông bảo hộ: miễn 1 đòn chí mạng, đẩy lùi kẻ địch xung quanh + 0.6s i-frames (reset tại Checkpoint).
/// - Hỗ trợ debuff Cấm hồi máu (Rắn cơ khí 5s), nhân sát thương nhận vào (Đồng hồ đếm ngược x2), cấp i-frames (Khăn choàng bóng ma).
/// - Khi hết máu: chết và hồi sinh tại Checkpoint gần nhất, hồi đầy máu và bắn sự kiện hồi sinh quái thường.
/// </summary>
[DisallowMultipleComponent]
public class PlayerHealth : MonoBehaviour
{
    public const float HpPerHeart = SlumWorldState.HpPerHeart; // 20 HP / tim

    [Header("Thông số Máu & Bất tử (GDD Phần 3)")]
    [Tooltip("Tự lấy MaxHP theo SlumWorldState.PlayerLevel (Lv1=100 .. Lv10=200).")]
    [SerializeField] private bool syncMaxHealthWithLevel = true;
    [SerializeField] private float fallbackMaxHealth = 100f;
    [Tooltip("Khung bất tử sau khi nhận sát thương (GDD: 1.0 giây).")]
    [SerializeField] private float invulnerabilityDuration = 1.0f;

    [Header("Hồi máu bằng Đồng hồ Năng lượng (Giữ E)")]
    [SerializeField] private Key healKey = Key.E;
    [Tooltip("Số mốc năng lượng tiêu hao cho 1 lần hồi máu (GDD: 4 mốc).")]
    [SerializeField] private float healEnergyCost = 4f;
    [Tooltip("Số tim hồi được mỗi lần tụ thành công (GDD: 2 tim = 40 HP).")]
    [SerializeField] private float healHeartsAmount = 2f;
    [Tooltip("Thời gian cần giữ phím E để hoàn tất hồi máu (giây).")]
    [SerializeField] private float healHoldDuration = 1.0f;
    [SerializeField] private bool requireGroundedToHeal = true;

    [Header("Đẩy lùi (Knockback) khi nhận đòn")]
    [SerializeField] private float knockbackHorizontal = 22f;
    [SerializeField] private float knockbackUp = 19f;
    [Tooltip("Khoảng thời gian ngắn khóa lực đẩy ngang để PlayerController không ghi đè ngay lập tức.")]
    [SerializeField] private float knockbackLockDuration = 0.30f;

    [Header("Chuông Bảo Hộ (Passive - Miễn 1 đòn chí mạng)")]
    [SerializeField] private bool hasGuardianBell;
    [SerializeField] private float guardianBellKnockbackRadius = 5.5f;
    [SerializeField] private float guardianBellPushSpeed = 16f;
    [SerializeField] private LayerMask enemyLayer = ~0;

    [Header("Hồi sinh (Respawn)")]
    [Tooltip("Khoảng lặng ngắn sau khi chạy hết 100% hoạt ảnh Death rồi mới hiện thông báo chết.")]
    [SerializeField] private float postDeathAnimHold = 0.25f;
    [Tooltip("Thời gian dự phòng tối đa chờ hoạt ảnh Death kết thúc (nếu không tìm thấy state Death trong Animator).")]
    [SerializeField] private float fallbackDeathAnimDuration = 1.15f;
    [SerializeField] private float respawnFadeDuration = 0.4f;

    [Header("Phản hồi Hình ảnh & Âm thanh")]
    [SerializeField] private OneShotSpriteVFX respawnBeamVfxPrefab;
    [SerializeField] private Color hurtFlashColor = new Color(1f, 0.32f, 0.32f, 1f);
    [SerializeField] private Color healChannelTint = new Color(0.65f, 1f, 0.92f, 1f);
    [SerializeField] private Color guardianBellFlashColor = new Color(1f, 0.88f, 0.35f, 1f);
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip hurtSfx;
    [SerializeField] private AudioClip healSfx;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField] private AudioClip guardianBellSfx;

    [Header("Sự kiện Unity (Inspector)")]
    public UnityEvent onDamaged;
    public UnityEvent onHealed;
    public UnityEvent onDied;
    public UnityEvent onRespawned;
    public UnityEvent onGuardianBellTriggered;

    // C# Events cho các hệ thống khác subscribe
    public event Action<float, float> OnHealthChanged;
    public event Action<float> OnDamaged;
    public event Action<float> OnHealed;
    public event Action OnDied;
    public event Action OnRespawned;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator anim;
    private PlayerController controller;
    private PlayerClockEnergy clockEnergy;

    private Color baseSpriteColor = Color.white;
    private Vector3 initialSpawnPosition;

    private float maxHealth = 100f;
    private float currentHealth = 100f;
    private float invulnerabilityTimer;
    private float knockbackLockTimer;
    private float healBlockTimer;
    private float damageTakenMultiplier = 1f;

    private bool isDead;
    private bool isChannelingHeal;
    private float healChannelTimer;

    private Coroutine visualRoutine;
    private Coroutine respawnRoutine;

    private bool hasAnimHurt;
    private bool hasAnimDie;
    private bool hasAnimIsDead;
    private bool hasAnimIsHealing;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float CurrentHearts => currentHealth / HpPerHeart;
    public float MaxHearts => maxHealth / HpPerHeart;
    public bool IsDead => isDead;
    public bool IsInvulnerable => invulnerabilityTimer > 0f;
    public bool IsKnockbackLocked => knockbackLockTimer > 0f;
    public bool IsChannelingHeal => isChannelingHeal;
    public float HealChannelProgress => healHoldDuration > 0.01f ? Mathf.Clamp01(healChannelTimer / healHoldDuration) : 0f;
    public bool IsHealBlocked => healBlockTimer > 0f;
    public float DamageTakenMultiplier => damageTakenMultiplier;
    public bool HasGuardianBell => hasGuardianBell;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
        clockEnergy = GetComponent<PlayerClockEnergy>();
        if (sfxSource == null) sfxSource = GetComponent<AudioSource>();

        if (spriteRenderer != null)
        {
            baseSpriteColor = spriteRenderer.color;
        }

        CacheAnimatorParameters();

        if (hurtSfx == null) hurtSfx = SFXManager.GetClip("sfx_player_hurt");
        if (healSfx == null) healSfx = SFXManager.GetClip("sfx_heal_complete");
        if (deathSfx == null) deathSfx = SFXManager.GetClip("sfx_player_death");
        if (guardianBellSfx == null) guardianBellSfx = SFXManager.GetClip("sfx_guardian_bell");

        maxHealth = ResolveMaxHealth();
        if (SlumWorldState.HasSavedHealth && SlumWorldState.SavedCurrentHealth > 0f)
        {
            currentHealth = Mathf.Clamp(SlumWorldState.SavedCurrentHealth, 1f, maxHealth);
        }
        else
        {
            currentHealth = maxHealth;
        }
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += HandleWorldStateChanged;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;
    }

    private void Start()
    {
        // Lưu vị trí ban đầu sau khi RoomSpawnPoint.Awake() đã đặt Player
        initialSpawnPosition = transform.position;
        SyncStateAndHud(animate: false);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        UpdateTimers();
        HandleHealChannelInput();
    }

    private void UpdateTimers()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer = Mathf.Max(0f, invulnerabilityTimer - Time.deltaTime);
        }

        if (knockbackLockTimer > 0f)
        {
            knockbackLockTimer = Mathf.Max(0f, knockbackLockTimer - Time.deltaTime);
        }

        if (healBlockTimer > 0f)
        {
            healBlockTimer = Mathf.Max(0f, healBlockTimer - Time.deltaTime);
        }
    }

    private void HandleHealChannelInput()
    {
        if (isDead)
        {
            CancelHealChannel(spendEnergy: false);
            return;
        }

        bool holdingHeal = Keyboard.current != null && Keyboard.current[healKey].isPressed;

        if (!isChannelingHeal)
        {
            if (holdingHeal && CanStartHealChannel())
            {
                isChannelingHeal = true;
                healChannelTimer = 0f;
                SetAnimatorBoolIfPresent(hasAnimIsHealing, "IsHealing", true);
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                }
            }
            return;
        }

        // Đang tụ hồi máu: nếu nhả E sớm, bị cấm hồi máu, rời mặt đất, ngồi ghế hoặc đầy máu -> hủy không mất năng lượng
        bool stillValid = holdingHeal
            && !IsHealBlocked
            && currentHealth < maxHealth - 0.01f
            && (controller == null || (!controller.IsSitting && (!requireGroundedToHeal || controller.IsGrounded)))
            && clockEnergy != null
            && clockEnergy.CanSpend(healEnergyCost);

        if (!stillValid)
        {
            CancelHealChannel(spendEnergy: false);
            return;
        }

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        healChannelTimer += Time.deltaTime;
        UpdateHealChannelVisual();

        if (healChannelTimer >= healHoldDuration)
        {
            CompleteHealChannel();
        }
    }

    private bool CanStartHealChannel()
    {
        if (isDead || IsHealBlocked) return false;
        if (currentHealth >= maxHealth - 0.01f) return false;
        if (clockEnergy == null || !clockEnergy.CanSpend(healEnergyCost)) return false;

        if (controller != null)
        {
            if (controller.IsSitting) return false;
            if (requireGroundedToHeal && !controller.IsGrounded) return false;
        }

        return true;
    }

    private void CompleteHealChannel()
    {
        isChannelingHeal = false;
        healChannelTimer = 0f;
        SetAnimatorBoolIfPresent(hasAnimIsHealing, "IsHealing", false);
        RestoreSpriteColorIfNotBlinking();

        if (clockEnergy != null && !clockEnergy.TrySpend(healEnergyCost))
        {
            return;
        }

        HealHearts(healHeartsAmount);
    }

    private void CancelHealChannel(bool spendEnergy)
    {
        if (!isChannelingHeal) return;

        isChannelingHeal = false;
        healChannelTimer = 0f;
        SetAnimatorBoolIfPresent(hasAnimIsHealing, "IsHealing", false);
        RestoreSpriteColorIfNotBlinking();

        if (spendEnergy && clockEnergy != null)
        {
            // GDD: bị đánh trong lúc đang giữ E hồi máu -> hủy hồi máu và mất năng lượng
            clockEnergy.ForceSpend(healEnergyCost);
        }
    }

    private void UpdateHealChannelVisual()
    {
        if (spriteRenderer == null || visualRoutine != null) return;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 16f);
        spriteRenderer.color = Color.Lerp(baseSpriteColor, healChannelTint, 0.35f + 0.45f * pulse);
    }

    /// <summary>
    /// Overload 1 tham số cho SendMessage("TakeDamage", int hearts) từ quái/bẫy phân khu Nhà Máy.
    /// </summary>
    public void TakeDamage(int hearts)
    {
        TakeHeartDamage(Mathf.Max(1, hearts));
    }

    /// <summary>
    /// Gây sát thương theo số tim (1 tim = 20 HP, 2 tim = 40 HP theo bảng quái GDD).
    /// </summary>
    public bool TakeHeartDamage(
        float hearts,
        Vector2? sourcePosition = null,
        bool applyKnockback = true,
        bool ignoreInvulnerability = false)
    {
        return TakeDamage(hearts * HpPerHeart, sourcePosition, applyKnockback, ignoreInvulnerability);
    }

    /// <summary>
    /// Gây sát thương trực tiếp theo HP. Trả về true nếu đòn đánh thực sự trúng (hoặc kích hoạt Chuông bảo hộ).
    /// </summary>
    public bool TakeDamage(
        float damageHp,
        Vector2? sourcePosition = null,
        bool applyKnockback = true,
        bool ignoreInvulnerability = false)
    {
        if (isDead || damageHp <= 0f) return false;
        if (IsInvulnerable && !ignoreInvulnerability) return false;

        // Kiểm tra Phản đòn Thời gian (Time Parry — 2 mốc năng lượng)
        if (controller != null && controller.TryConsumeParry(sourcePosition))
        {
            return false;
        }

        // Kiểm tra Gương Phản Chiếu (Reflect Mirror) nếu là đòn tầm xa / không phải bỏ qua
        PlayerRelicSystem relicSys = GetComponent<PlayerRelicSystem>();
        if (relicSys != null && relicSys.IsMirrorReflectActive && !ignoreInvulnerability)
        {
            relicSys.OnMirrorBlockedHit(sourcePosition);
            return false;
        }

        // GDD: bị đánh trong quá trình giữ E hồi máu -> hủy không hồi máu, mất năng lượng và dính sát thương như bình thường
        if (isChannelingHeal)
        {
            CancelHealChannel(spendEnergy: true);
        }

        // Đứng dậy nếu đang ngồi ghế mà bị dính đòn
        if (controller != null && controller.IsSitting)
        {
            controller.SetSitting(false);
        }

        float finalDamage = damageHp * Mathf.Max(0f, damageTakenMultiplier);

        // Kiểm tra vật phẩm bị động Chuông bảo hộ (miễn 1 đòn chí mạng + đẩy lùi quái + 0.6s i-frames)
        if (hasGuardianBell && !SlumWorldState.GuardianBellUsed && currentHealth - finalDamage <= 0f)
        {
            TriggerGuardianBell();
            return true;
        }

        currentHealth = Mathf.Clamp(currentHealth - finalDamage, 0f, maxHealth);
        SyncStateAndHud(animate: true);

        OnDamaged?.Invoke(finalDamage);
        onDamaged?.Invoke();

        if (currentHealth <= 0f)
        {
            Die();
            return true;
        }

        GrantInvulnerability(invulnerabilityDuration);

        if (applyKnockback && rb != null)
        {
            ApplyKnockback(sourcePosition);
        }

        PlaySfx(hurtSfx);
        SetAnimatorTriggerIfPresent(hasAnimHurt, "Hurt");
        StartVisualFeedback(hurtFlashColor, invulnerabilityDuration);

        return true;
    }

    /// <summary>
    /// Kết liễu ngay lập tức (dùng cho Đồng hồ đếm ngược hết 10s không gây sát thương, hoặc hố tử thần).
    /// </summary>
    public void KillInstant(bool bypassGuardianBell = true)
    {
        if (isDead) return;

        CancelHealChannel(spendEnergy: false);

        if (!bypassGuardianBell && hasGuardianBell && !SlumWorldState.GuardianBellUsed)
        {
            TriggerGuardianBell();
            return;
        }

        currentHealth = 0f;
        SyncStateAndHud(animate: true);
        Die();
    }

    public bool HealHearts(float hearts, bool bypassHealBlock = false)
    {
        return Heal(hearts * HpPerHeart, bypassHealBlock);
    }

    public bool Heal(float amountHp, bool bypassHealBlock = false)
    {
        if (isDead || amountHp <= 0f) return false;
        if (!bypassHealBlock && IsHealBlocked) return false;
        if (currentHealth >= maxHealth - 0.01f) return false;

        float before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amountHp, 0f, maxHealth);
        float actualHealed = currentHealth - before;
        if (actualHealed <= 0f) return false;

        SyncStateAndHud(animate: true);
        PlaySfx(healSfx);
        OnHealed?.Invoke(actualHealed);
        onHealed?.Invoke();

        return true;
    }

    /// <summary>
    /// Hồi đầy máu (dùng khi ngồi ghế Checkpoint hoặc khi hồi sinh). Xóa cấm hồi máu và nạp lại Chuông bảo hộ.
    /// </summary>
    public void HealFull()
    {
        if (isDead) return;

        CancelHealChannel(spendEnergy: false);
        healBlockTimer = 0f;
        SlumWorldState.SetGuardianBellUsed(false);

        if (hurtSfx == null) hurtSfx = SFXManager.GetClip("sfx_player_hurt");
        if (healSfx == null) healSfx = SFXManager.GetClip("sfx_heal_complete");
        if (deathSfx == null) deathSfx = SFXManager.GetClip("sfx_player_death");
        if (guardianBellSfx == null) guardianBellSfx = SFXManager.GetClip("sfx_guardian_bell");

        maxHealth = ResolveMaxHealth();
        float delta = Mathf.Max(0f, maxHealth - currentHealth);
        currentHealth = maxHealth;
        SyncStateAndHud(animate: true);

        if (delta > 0f)
        {
            PlaySfx(healSfx);
            OnHealed?.Invoke(delta);
            onHealed?.Invoke();
        }
    }

    /// <summary>
    /// Cấp khung bất tử (i-frames) — dùng sau khi bị đánh (0.6s), Khăn choàng bóng ma khi Dash, hoặc Parry.
    /// </summary>
    public void GrantInvulnerability(float duration)
    {
        if (duration <= 0f) return;
        invulnerabilityTimer = Mathf.Max(invulnerabilityTimer, duration);
    }

    /// <summary>
    /// Khóa hồi máu trong một khoảng thời gian (GDD: Rắn cơ khí ngăn hồi máu trong 5s).
    /// </summary>
    public void ApplyHealBlock(float duration)
    {
        if (duration <= 0f) return;
        healBlockTimer = Mathf.Max(healBlockTimer, duration);
        if (isChannelingHeal)
        {
            CancelHealChannel(spendEnergy: false);
        }
    }

    /// <summary>
    /// Điều chỉnh hệ số sát thương nhận vào (GDD: Đồng hồ đếm ngược đặt = 2f, hết hiệu lực đặt lại = 1f).
    /// </summary>
    public void SetDamageTakenMultiplier(float multiplier)
    {
        damageTakenMultiplier = Mathf.Max(0f, multiplier);
    }

    public void SetGuardianBellOwned(bool owned)
    {
        hasGuardianBell = owned;
    }

    private void TriggerGuardianBell()
    {
        SlumWorldState.SetGuardianBellUsed(true);
        GrantInvulnerability(invulnerabilityDuration);
        PlaySfx(guardianBellSfx != null ? guardianBellSfx : hurtSfx);
        StartVisualFeedback(guardianBellFlashColor, invulnerabilityDuration);

        // Đẩy lùi toàn bộ kẻ địch xung quanh
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, guardianBellKnockbackRadius, enemyLayer);
        for (int i = 0; i < nearby.Length; i++)
        {
            Collider2D col = nearby[i];
            if (col == null || col.transform.IsChildOf(transform) || col.gameObject == gameObject) continue;

            Rigidbody2D enemyRb = col.attachedRigidbody;
            if (enemyRb != null && enemyRb.bodyType == RigidbodyType2D.Dynamic)
            {
                Vector2 pushDir = ((Vector2)enemyRb.position - (Vector2)transform.position).normalized;
                if (pushDir.sqrMagnitude < 0.01f) pushDir = Vector2.right;
                enemyRb.linearVelocity = new Vector2(pushDir.x * guardianBellPushSpeed, Mathf.Max(enemyRb.linearVelocity.y, 6f));
            }
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification("CHUÔNG BẢO HỘ KÍCH HOẠT", "Miễn 1 đòn chí mạng · Đẩy lùi kẻ địch xung quanh");
        }

        onGuardianBellTriggered?.Invoke();
    }

    private void ApplyKnockback(Vector2? sourcePosition)
    {
        float dir;
        if (sourcePosition.HasValue)
        {
            dir = transform.position.x >= sourcePosition.Value.x ? 1f : -1f;
        }
        else
        {
            // Bật ngược lại hướng mặt đang nhìn
            dir = transform.localScale.x >= 0f ? -1f : 1f;
        }

        knockbackLockTimer = knockbackLockDuration;
        rb.linearVelocity = new Vector2(dir * knockbackHorizontal, knockbackUp);
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        CancelHealChannel(spendEnergy: false);
        invulnerabilityTimer = 0f;
        knockbackLockTimer = 0f;
        healBlockTimer = 0f;

        if (rb != null)
        {
            // Giữ trọng lực rơi xuống sàn nếu chết trên không, dừng trượt ngang
            rb.linearVelocity = new Vector2(0f, Mathf.Min(0f, rb.linearVelocity.y));
        }

        PlaySfx(deathSfx != null ? deathSfx : hurtSfx);
        SetAnimatorBoolIfPresent(hasAnimIsDead, "IsDead", true);
        SetAnimatorTriggerIfPresent(hasAnimDie, "Die");

        if (visualRoutine != null)
        {
            StopCoroutine(visualRoutine);
            visualRoutine = null;
        }

        // Chỉ chớp đỏ ngắn rồi trả lại màu gốc để hoạt ảnh Death hiển thị rõ nét hoàn toàn
        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            visualRoutine = StartCoroutine(DeathImpactFlashRoutine());
        }

        OnDied?.Invoke();
        onDied?.Invoke();

        if (respawnRoutine != null) StopCoroutine(respawnRoutine);
        respawnRoutine = StartCoroutine(DeathSequenceRoutine());
    }

    private IEnumerator DeathImpactFlashRoutine()
    {
        if (spriteRenderer != null) spriteRenderer.color = hurtFlashColor;
        yield return new WaitForSeconds(0.10f);
        RestoreSpriteColor();
        visualRoutine = null;
    }

    private IEnumerator DeathSequenceRoutine()
    {
        // 1. Chờ hoạt ảnh Death chạy HẾT HOÀN TOÀN (100% clip) trước khi hiện thông báo
        if (anim != null && hasAnimDie)
        {
            float waitEnterTimeout = 0.5f;
            float elapsed = 0f;
            while (elapsed < waitEnterTimeout)
            {
                if (anim.GetCurrentAnimatorStateInfo(0).IsName("Death")) break;
                elapsed += Time.deltaTime;
                yield return null;
            }

            float waitFinishTimeout = 2.4f;
            elapsed = 0f;
            while (elapsed < waitFinishTimeout)
            {
                AnimatorStateInfo st = anim.GetCurrentAnimatorStateInfo(0);
                if (st.IsName("Death") && st.normalizedTime >= 0.99f)
                {
                    break;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(fallbackDeathAnimDuration);
        }

        // Khoảng lặng ngắn ở frame gục cuối cùng trước khi hiện thông báo
        if (postDeathAnimHold > 0f)
        {
            yield return new WaitForSeconds(postDeathAnimHold);
        }

        // 2. Hiện thông báo chết (DeathScreenUIController); chỉ hồi sinh khi người chơi bấm xác nhận
        if (DeathScreenUIController.Instance != null)
        {
            DeathScreenUIController.Instance.Show(ExecuteRespawn);
        }
        else
        {
            // Fallback nếu Scene không có DeathScreenUIController
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowNotification("BẠN ĐÃ GỤC NGÃ", "Đang quay ngược thời gian về Checkpoint gần nhất...");
            }
            yield return new WaitForSeconds(1.8f);
            ExecuteRespawn();
        }

        respawnRoutine = null;
    }

    /// <summary>
    /// Thực thi hồi sinh về Checkpoint gần nhất (được gọi khi bấm nút trên thông báo chết).
    /// </summary>
    public void ExecuteRespawn()
    {
        // GDD: mỗi khi hồi sinh, toàn bộ quái thường (ngoại trừ Boss / Mini-boss) sẽ hồi sinh
        SlumWorldState.NotifyCheckpointRested();

        if (hurtSfx == null) hurtSfx = SFXManager.GetClip("sfx_player_hurt");
        if (healSfx == null) healSfx = SFXManager.GetClip("sfx_heal_complete");
        if (deathSfx == null) deathSfx = SFXManager.GetClip("sfx_player_death");
        if (guardianBellSfx == null) guardianBellSfx = SFXManager.GetClip("sfx_guardian_bell");

        maxHealth = ResolveMaxHealth();
        currentHealth = maxHealth;
        SlumWorldState.SavePlayerHealth(currentHealth);

        string currentScene = SceneManager.GetActiveScene().name;
        if (SlumWorldState.HasCheckpoint && SlumWorldState.CheckpointSceneName != currentScene)
        {
            SlumWorldState.RequestCheckpointRespawn();
            SceneFader.Instance.FadeToScene(SlumWorldState.CheckpointSceneName, respawnFadeDuration);
            return;
        }

        Vector3 targetPos = SlumWorldState.HasCheckpoint ? SlumWorldState.CheckpointPosition : initialSpawnPosition;
        transform.position = targetPos;
        if (rb != null)
        {
            rb.position = new Vector2(targetPos.x, targetPos.y);
            rb.linearVelocity = Vector2.zero;
        }

        isDead = false;
        SetAnimatorBoolIfPresent(hasAnimIsDead, "IsDead", false);
        GrantInvulnerability(invulnerabilityDuration);
        RestoreSpriteColor();
        SpawnRespawnBeamVfx();
        SyncStateAndHud(animate: true);

        OnRespawned?.Invoke();
        onRespawned?.Invoke();
    }

    public void SpawnRespawnBeamVfx()
    {
        if (respawnBeamVfxPrefab == null) return;
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        float footY = col != null ? col.bounds.min.y : transform.position.y + 0.25f;
        Vector3 spawnPos = new Vector3(transform.position.x, footY, 0f);
        Instantiate(respawnBeamVfxPrefab, spawnPos, Quaternion.identity);
    }

    private void HandleWorldStateChanged()
    {
        if (!syncMaxHealthWithLevel) return;

        float targetMax = ResolveMaxHealth();
        if (Mathf.Approximately(targetMax, maxHealth)) return;

        float gainedMax = targetMax - maxHealth;
        maxHealth = targetMax;
        if (gainedMax > 0f && !isDead)
        {
            // Khi lên cấp tăng thêm tim tối đa -> cộng thêm lượng HP vừa mở khóa
            currentHealth = Mathf.Clamp(currentHealth + gainedMax, 0f, maxHealth);
        }
        else
        {
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        }

        SyncStateAndHud(animate: true);
    }

    private float ResolveMaxHealth()
    {
        if (syncMaxHealthWithLevel)
        {
            return SlumWorldState.GetMaxHealthForLevel(SlumWorldState.PlayerLevel);
        }
        return Mathf.Clamp(fallbackMaxHealth, HpPerHeart, 200f);
    }

    private void SyncStateAndHud(bool animate)
    {
        SlumWorldState.SavePlayerHealth(currentHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHealth(currentHealth, maxHealth, animate);
        }
    }

    private void StartVisualFeedback(Color flashColor, float duration)
    {
        if (spriteRenderer == null || !gameObject.activeInHierarchy) return;
        if (visualRoutine != null) StopCoroutine(visualRoutine);
        visualRoutine = StartCoroutine(HurtBlinkRoutine(flashColor, duration));
    }

    private IEnumerator HurtBlinkRoutine(Color flashColor, float duration)
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(Mathf.Min(0.1f, duration));

        float elapsed = 0.1f;
        bool dim = false;
        while (elapsed < duration && !isDead)
        {
            dim = !dim;
            spriteRenderer.color = new Color(baseSpriteColor.r, baseSpriteColor.g, baseSpriteColor.b, dim ? 0.35f : baseSpriteColor.a);
            float step = 0.08f;
            yield return new WaitForSeconds(step);
            elapsed += step;
        }

        if (!isDead)
        {
            RestoreSpriteColor();
        }
        visualRoutine = null;
    }

    private void RestoreSpriteColorIfNotBlinking()
    {
        if (visualRoutine == null)
        {
            RestoreSpriteColor();
        }
    }

    private void RestoreSpriteColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = baseSpriteColor;
        }
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null) return;
        if (sfxSource != null) sfxSource.PlayOneShot(clip, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(clip);
    }

    private void CacheAnimatorParameters()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Hurt" && p.type == AnimatorControllerParameterType.Trigger) hasAnimHurt = true;
            else if (p.name == "Die" && p.type == AnimatorControllerParameterType.Trigger) hasAnimDie = true;
            else if (p.name == "IsDead" && p.type == AnimatorControllerParameterType.Bool) hasAnimIsDead = true;
            else if (p.name == "IsHealing" && p.type == AnimatorControllerParameterType.Bool) hasAnimIsHealing = true;
        }
    }

    private void SetAnimatorTriggerIfPresent(bool present, string paramName)
    {
        if (present && anim != null) anim.SetTrigger(paramName);
    }

    private void SetAnimatorBoolIfPresent(bool present, string paramName, bool value)
    {
        if (present && anim != null) anim.SetBool(paramName, value);
    }

    [ContextMenu("Test: Take 1 Heart Damage (20 HP)")]
    private void DebugTakeOneHeart()
    {
        TakeHeartDamage(1f);
    }

    [ContextMenu("Test: Take 2 Hearts Damage (40 HP)")]
    private void DebugTakeTwoHearts()
    {
        TakeHeartDamage(2f);
    }

    [ContextMenu("Test: Heal Full")]
    private void DebugHealFull()
    {
        HealFull();
    }

    [ContextMenu("Test: Level Up (+1 Lv)")]
    private void DebugLevelUp()
    {
        SlumWorldState.SetPlayerLevel(SlumWorldState.PlayerLevel + 1);
    }
}
