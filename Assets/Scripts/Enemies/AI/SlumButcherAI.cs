using System.Collections;
using UnityEngine;

/// <summary>
/// AI cho quái Elite Khu Ổ Chuột — Gã Đồ Tể (SlumButcher) theo GDD Phần 5:
/// - Máu: 170 HP | Sát thương: 1 tim | Phần thưởng: 45 Mảnh Thời Gian.
/// - Cơ chế đặc trưng: Đỡ đòn chém từ phía trước bằng khiên cửa lò, sau đó lập tức phản chém xẻng tầm xa về phía trước.
/// - Người chơi có thể đánh lén từ phía sau khiên hoặc tận dụng thời gian hồi chiêu đỡ đòn để gây sát thương.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class SlumButcherAI : MonoBehaviour
{
    [Header("Hướng & Tuần tra")]
    [SerializeField] private bool defaultSpriteFacesRight = true;
    [SerializeField] private LayerMask groundLayer = 1 << 8;
    [SerializeField] private float patrolRadius = 9f;
    [SerializeField] private float turnCooldown = 0.3f;
    [SerializeField] private float verticalDetectTolerance = 6.0f;

    [Header("Đỡ đòn (Khiên cửa lò) & Phản công (GDD)")]
    [Tooltip("Thời gian hồi trước khi Gã Đồ Tể có thể đỡ đòn thêm lần nữa.")]
    [SerializeField] private float blockCooldown = 3.2f;
    [Tooltip("Thời gian giữ thế đỡ đòn trước khi vung xẻng phản chém (khớp clip block ~0.55s).")]
    [SerializeField] private float blockHoldDuration = 0.48f;
    [Tooltip("Lực đẩy nhẹ lùi lại khi khiên nhận cú chém.")]
    [SerializeField] private float blockRecoilSpeed = 3.0f;
    [SerializeField] private Color blockFlashColor = new Color(0.95f, 0.84f, 0.60f, 1f);

    [Header("Tấn công xẻng tầm xa (Nhịp 3 pha: Gồng chậm -> Bổ nhanh -> Thu xẻng)")]
    [Tooltip("Thời gian giơ xẻng lấy đà trước khi trúng đòn (chậm để người chơi kịp phản xạ né).")]
    [SerializeField] private float attackWindupTime = 0.58f;
    [Tooltip("Tốc độ animation trong pha gồng lấy đà (càng nhỏ càng chậm rõ).")]
    [SerializeField] private float windupAnimSpeed = 0.45f;
    [Tooltip("Màu nháy nhẹ cảnh báo ở cuối pha lấy đà trước khi bổ xuống.")]
    [SerializeField] private Color windupTelegraphColor = new Color(1f, 0.86f, 0.55f, 1f);
    [Tooltip("Khoảng thời gian active hit khi bổ xẻng xuống.")]
    [SerializeField] private float attackActiveWindow = 0.13f;
    [Tooltip("Tốc độ animation trong pha bổ xẻng xuống (nhanh, dứt khoát).")]
    [SerializeField] private float activeAnimSpeed = 1.15f;
    [Tooltip("Thời gian thu xẻng sau khi chém (khoảng hở để phản công).")]
    [SerializeField] private float attackRecoveryTime = 0.45f;
    [Tooltip("Tốc độ animation trong pha thu xẻng.")]
    [SerializeField] private float recoveryAnimSpeed = 0.80f;
    [Tooltip("Lực lao nhẹ về phía trước khi vung xẻng.")]
    [SerializeField] private float attackLungeSpeed = 7.5f;
    [SerializeField] private Vector2 meleeHitboxOffset = new Vector2(3.6f, 2.2f);
    [SerializeField] private Vector2 meleeHitboxSize = new Vector2(5.4f, 3.4f);

    [Header("Âm thanh (Tùy chọn)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip blockClangSfx;
    [SerializeField] private AudioClip cleaveSfx;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private EnemyHealth health;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Transform playerTarget;

    private Color baseSpriteColor = Color.white;
    private Vector3 homePos;
    private int facingDir = 1;
    private float turnCooldownTimer;
    private float attackCooldownTimer;
    private float blockCooldownTimer;
    private bool isBusy;
    private bool isBlocking;
    private Coroutine actionCoroutine;
    private Coroutine cleaveCoroutine;
    private Coroutine blockFlashCoroutine;

    private bool hasParamSpeed;
    private bool hasParamAttack;
    private bool hasParamBlock;
    private bool hasParamAttackSpeedMult;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) baseSpriteColor = spriteRenderer.color;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        homePos = transform.position;
        CacheAnimatorParams();
        ApplyFacingVisual();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.DamageFilter = HandleIncomingDamage;
            health.OnRespawned += HandleRespawned;
            health.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            if (health.DamageFilter == HandleIncomingDamage) health.DamageFilter = null;
            health.OnRespawned -= HandleRespawned;
            health.OnDied -= HandleDied;
        }

        StopAllActionRoutines();
    }

    private void Start()
    {
        homePos = health != null ? health.HomePosition : transform.position;
        FindPlayer();
    }

    private void Update()
    {
        if (health.IsDead) return;

        if (turnCooldownTimer > 0f) turnCooldownTimer -= Time.deltaTime;
        if (attackCooldownTimer > 0f) attackCooldownTimer -= Time.deltaTime;
        if (blockCooldownTimer > 0f) blockCooldownTimer -= Time.deltaTime;

        if (playerTarget == null) FindPlayer();

        if (hasParamSpeed && anim != null)
        {
            anim.SetFloat("Speed", isBusy ? 0f : Mathf.Abs(rb.linearVelocity.x));
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead || health.IsStunned) return;
        if (isBusy) return;

        EnemyStatsSO stats = health.Stats;
        float patrolSpeed = stats != null ? stats.moveSpeed : 2.4f;
        float chaseSpeed = stats != null ? stats.chaseSpeed : 3.6f;
        float detectRange = stats != null ? stats.detectRange : 16f;
        float attackRange = stats != null ? stats.attackRange : 5.2f;

        if (TryGetValidPlayer(detectRange, out float dx, out float dist))
        {
            int dirToPlayer = dx >= 0f ? 1 : -1;
            if (dirToPlayer != facingDir)
            {
                facingDir = dirToPlayer;
                ApplyFacingVisual();
            }

            if (dist <= attackRange && attackCooldownTimer <= 0f)
            {
                actionCoroutine = StartCoroutine(AttackRoutine());
                return;
            }

            if (!IsWallAhead(facingDir) && HasGroundAhead(facingDir))
            {
                rb.linearVelocity = new Vector2(facingDir * chaseSpeed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }

        // Tuần tra quanh khu vực gác lửng
        bool hitWall = IsWallAhead(facingDir);
        bool noFloor = !HasGroundAhead(facingDir);
        bool outOfRange = (facingDir > 0 && transform.position.x > homePos.x + patrolRadius)
                       || (facingDir < 0 && transform.position.x < homePos.x - patrolRadius);

        if ((hitWall || noFloor || outOfRange) && turnCooldownTimer <= 0f)
        {
            facingDir = -facingDir;
            turnCooldownTimer = turnCooldown;
            ApplyFacingVisual();
        }

        rb.linearVelocity = new Vector2(facingDir * patrolSpeed, rb.linearVelocity.y);
    }

    /// <summary>
    /// Chặn đòn chém của người chơi bằng khiên cửa lò nếu người chơi chém từ phía trước mặt,
    /// sau đó lập tức phản công bằng một nhát chém xẻng tầm xa về phía trước.
    /// </summary>
    private bool HandleIncomingDamage(Vector2 attackerPosition)
    {
        if (health.IsDead) return false;

        // Đang trong trạng thái giơ khiên đỡ đòn -> tiếp tục chặn các đòn từ phía trước
        float dx = attackerPosition.x - transform.position.x;
        bool attackFromFront = (facingDir > 0 && dx >= -0.35f) || (facingDir < 0 && dx <= 0.35f);

        if (isBlocking && attackFromFront)
        {
            TriggerBlockFeedback();
            return false;
        }

        // Chỉ kích hoạt phản xạ đỡ đòn khi rảnh và hết hồi chiêu khiên
        if (!isBusy && blockCooldownTimer <= 0f && attackFromFront)
        {
            // Quay chắc về phía người tấn công và đỡ đòn -> phản chém ngay lập tức
            facingDir = dx >= 0f ? 1 : -1;
            ApplyFacingVisual();
            actionCoroutine = StartCoroutine(BlockThenCounterRoutine());
            return false;
        }

        return true;
    }

    private IEnumerator BlockThenCounterRoutine()
    {
        isBusy = true;
        isBlocking = true;
        if (health != null) health.HasSuperArmor = true;
        blockCooldownTimer = blockCooldown;

        if (hasParamBlock && anim != null)
        {
            anim.SetTrigger("Block");
        }

        TriggerBlockFeedback();
        rb.linearVelocity = new Vector2(-facingDir * blockRecoilSpeed, rb.linearVelocity.y);

        float elapsed = 0f;
        while (elapsed < blockHoldDuration)
        {
            if (health.IsDead)
            {
                isBlocking = false;
                isBusy = false;
                if (health != null) health.HasSuperArmor = false;
                yield break;
            }
            elapsed += Time.deltaTime;
            rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocity.x, 0f, 18f * Time.deltaTime), rb.linearVelocity.y);
            yield return null;
        }

        isBlocking = false;

        // GDD: sau khi đỡ đòn chém -> lập tức chém về phía trước!
        if (!health.IsDead)
        {
            cleaveCoroutine = StartCoroutine(ExecuteCleavePhase());
            yield return cleaveCoroutine;
            cleaveCoroutine = null;
        }

        EnemyStatsSO stats = health.Stats;
        attackCooldownTimer = stats != null ? stats.attackCooldown : 1.8f;
        if (health != null) health.HasSuperArmor = false;
        isBusy = false;
        actionCoroutine = null;
    }

    private IEnumerator AttackRoutine()
    {
        isBusy = true;
        if (health != null) health.HasSuperArmor = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        cleaveCoroutine = StartCoroutine(ExecuteCleavePhase());
        yield return cleaveCoroutine;
        cleaveCoroutine = null;

        EnemyStatsSO stats = health.Stats;
        attackCooldownTimer = stats != null ? stats.attackCooldown : 1.8f;
        if (health != null) health.HasSuperArmor = false;
        isBusy = false;
        actionCoroutine = null;
    }

    private IEnumerator ExecuteCleavePhase()
    {
        if (playerTarget != null)
        {
            float dx = playerTarget.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.2f)
            {
                facingDir = dx >= 0f ? 1 : -1;
                ApplyFacingVisual();
            }
        }

        if (hasParamAttack && anim != null)
        {
            SetAttackAnimSpeed(windupAnimSpeed);
            anim.SetTrigger("Attack");
        }

        // Pha 1: Gồng lấy đà chậm + nháy sáng cảnh báo ở nửa sau để người chơi kịp nhìn và Dash/nhảy né
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        float windupElapsed = 0f;
        while (windupElapsed < attackWindupTime)
        {
            if (health.IsDead) { SetAttackAnimSpeed(1f); yield break; }
            windupElapsed += Time.deltaTime;
            if (spriteRenderer != null && windupElapsed >= attackWindupTime * 0.55f)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(windupElapsed * 35f);
                spriteRenderer.color = Color.Lerp(baseSpriteColor, windupTelegraphColor, pulse * 0.65f);
            }
            yield return null;
        }

        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        if (health.IsDead) { SetAttackAnimSpeed(1f); yield break; }

        // Pha 2: Bổ xẻng xuống nhanh, nặng lực và dứt khoát
        SetAttackAnimSpeed(activeAnimSpeed);
        if (cleaveSfx != null && audioSource != null) audioSource.PlayOneShot(cleaveSfx);
        else SFXManager.Play("sfx_boss_cleave", 0.72f, 0.05f);
        if (!IsWallAhead(facingDir) && HasGroundAhead(facingDir))
        {
            rb.linearVelocity = new Vector2(facingDir * attackLungeSpeed, rb.linearVelocity.y);
        }

        bool hitLanded = false;
        float activeTimer = 0f;
        while (activeTimer < attackActiveWindow)
        {
            if (health.IsDead) { SetAttackAnimSpeed(1f); yield break; }
            if (!hitLanded)
            {
                hitLanded = PerformMeleeHitCheck();
            }
            activeTimer += Time.deltaTime;
            rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocity.x, 0f, 30f * Time.deltaTime), rb.linearVelocity.y);
            yield return null;
        }

        // Pha 3: Thu xẻng vừa phải, mở khoảng hở để phản công
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        SetAttackAnimSpeed(recoveryAnimSpeed);
        yield return new WaitForSeconds(attackRecoveryTime);
        SetAttackAnimSpeed(1f);
    }

    private void SetAttackAnimSpeed(float mult)
    {
        if (anim != null && hasParamAttackSpeedMult)
        {
            anim.SetFloat("AttackSpeedMultiplier", Mathf.Max(0.1f, mult));
        }
    }

    private bool PerformMeleeHitCheck()
    {
        Vector2 origin = bodyCollider != null
            ? new Vector2(bodyCollider.bounds.center.x + facingDir * meleeHitboxOffset.x, bodyCollider.bounds.center.y)
            : (Vector2)transform.position + new Vector2(facingDir * meleeHitboxOffset.x, meleeHitboxOffset.y);

        Collider2D[] hits = Physics2D.OverlapBoxAll(origin, meleeHitboxSize, 0f);
        float hearts = health.Stats != null ? health.Stats.attackHeartDamage : 1f;

        for (int i = 0; i < hits.Length; i++)
        {
            PlayerHealth ph = hits[i].GetComponent<PlayerHealth>();
            if (ph == null) ph = hits[i].GetComponentInParent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeHeartDamage(hearts, transform.position, applyKnockback: true);
                return true;
            }
        }
        return false;
    }

    private void TriggerBlockFeedback()
    {
        if (blockClangSfx != null && audioSource != null)
        {
            audioSource.PlayOneShot(blockClangSfx);
        }
        else
        {
            SFXManager.Play("sfx_shield_block", 0.85f, 0.06f);
        }

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (blockFlashCoroutine != null) StopCoroutine(blockFlashCoroutine);
            blockFlashCoroutine = StartCoroutine(BlockFlashRoutine());
        }
    }

    private IEnumerator BlockFlashRoutine()
    {
        spriteRenderer.color = blockFlashColor;
        yield return new WaitForSeconds(0.12f);
        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        blockFlashCoroutine = null;
    }

    private bool TryGetValidPlayer(float detectRange, out float dx, out float distance)
    {
        dx = 0f;
        distance = float.MaxValue;
        if (playerTarget == null) return false;

        PlayerHealth ph = playerTarget.GetComponent<PlayerHealth>();
        if (ph != null && ph.IsDead) return false;

        Vector2 delta = playerTarget.position - transform.position;
        if (Mathf.Abs(delta.y) > verticalDetectTolerance) return false;

        distance = delta.magnitude;
        if (distance > detectRange) return false;

        dx = delta.x;
        return true;
    }

    private bool IsWallAhead(int dir)
    {
        if (bodyCollider != null)
        {
            Bounds b = bodyCollider.bounds;
            Vector2 origin = new Vector2(b.center.x, b.center.y);
            float dist = b.extents.x + 0.5f;
            return Physics2D.Raycast(origin, new Vector2(dir, 0f), dist, groundLayer).collider != null;
        }
        return false;
    }

    private bool HasGroundAhead(int dir)
    {
        if (bodyCollider != null)
        {
            Bounds b = bodyCollider.bounds;
            Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + 0.5f), b.min.y + 0.4f);
            return Physics2D.Raycast(origin, Vector2.down, 1.6f, groundLayer).collider != null;
        }
        return true;
    }

    private void ApplyFacingVisual()
    {
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        bool shouldBePositive = defaultSpriteFacesRight ? (facingDir >= 0) : (facingDir < 0);
        s.x = shouldBePositive ? absX : -absX;
        transform.localScale = s;
    }

    private void HandleDied()
    {
        StopAllActionRoutines();
    }

    private void HandleRespawned()
    {
        StopAllActionRoutines();
        attackCooldownTimer = 0.6f;
        blockCooldownTimer = 0f;
        turnCooldownTimer = 0f;
        facingDir = 1;
        ApplyFacingVisual();
    }

    private void StopAllActionRoutines()
    {
        if (cleaveCoroutine != null)
        {
            StopCoroutine(cleaveCoroutine);
            cleaveCoroutine = null;
        }
        if (actionCoroutine != null)
        {
            StopCoroutine(actionCoroutine);
            actionCoroutine = null;
        }
        if (blockFlashCoroutine != null)
        {
            StopCoroutine(blockFlashCoroutine);
            blockFlashCoroutine = null;
        }
        if (health != null) health.HasSuperArmor = false;
        SetAttackAnimSpeed(1f);
        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        isBusy = false;
        isBlocking = false;
    }

    private void FindPlayer()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) playerTarget = pc.transform;
    }

    private void CacheAnimatorParams()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float) hasParamSpeed = true;
            else if (p.name == "Attack" && p.type == AnimatorControllerParameterType.Trigger) hasParamAttack = true;
            else if (p.name == "Block" && p.type == AnimatorControllerParameterType.Trigger) hasParamBlock = true;
            else if (p.name == "AttackSpeedMultiplier" && p.type == AnimatorControllerParameterType.Float) hasParamAttackSpeedMult = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = Application.isPlaying ? homePos : transform.position;
        Gizmos.DrawLine(origin + Vector3.left * patrolRadius, origin + Vector3.right * patrolRadius);

        Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.75f);
        Vector2 boxCenter = bodyCollider != null
            ? new Vector2(bodyCollider.bounds.center.x + facingDir * meleeHitboxOffset.x, bodyCollider.bounds.center.y)
            : (Vector2)transform.position + new Vector2(facingDir * meleeHitboxOffset.x, meleeHitboxOffset.y);
        Gizmos.DrawWireCube(boxCenter, new Vector3(meleeHitboxSize.x, meleeHitboxSize.y, 0.1f));
    }
}
