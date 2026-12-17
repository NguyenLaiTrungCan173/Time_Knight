using System.Collections;
using UnityEngine;

/// <summary>
/// AI cho quái thường di chuyển mặt đất tại Khu Ổ Chuột:
/// - PassiveCrawler (Bọ lon): bò tuần tra trên địa hình, quay đầu khi gặp tường/mép vực, không chủ động tấn công.
/// - MeleeChaser (Kẻ thu nhặt): tuần tra mặt sàn, thấy Player sẽ tiến chậm lại gần và chém 1 nhát gây 1 tim sát thương.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyPatrolAI : MonoBehaviour
{
    public enum BehaviorMode
    {
        PassiveCrawler, // Bọ lon: bò địa hình, không chủ động tấn công
        MeleeChaser     // Kẻ thu nhặt: tiến chậm đến chém một cái
    }

    [Header("Chế độ hành vi")]
    [SerializeField] private BehaviorMode mode = BehaviorMode.PassiveCrawler;
    [SerializeField] private bool defaultSpriteFacesRight = true;

    [Header("Tuần tra & Phát hiện địa hình")]
    [SerializeField] private LayerMask groundLayer = 1 << 8;
    [SerializeField] private float patrolRadius = 10f;
    [SerializeField] private float edgeLookAheadX = 1.1f;
    [SerializeField] private float ledgeRayDepth = 2.6f;
    [SerializeField] private float wallRayDistance = 1.2f;
    [SerializeField] private float wallRayHeight = 1.2f;
    [SerializeField] private float turnCooldown = 0.25f;

    [Header("Cận chiến & Lướt tấn công (dành cho Kẻ thu nhặt)")]
    [SerializeField] private float verticalDetectTolerance = 5.5f;
    [Tooltip("Thời gian lấy đà cảnh báo trước khi lướt đến chém.")]
    [SerializeField] private float meleeWindupTime = 0.48f;
    [Tooltip("Tốc độ lùi nhẹ tạo cảm giác co chân lấy đà (0 = đứng yên lấy đà).")]
    [SerializeField] private float windupBackstepSpeed = 2.0f;
    [SerializeField] private Color windupTelegraphColor = new Color(1f, 0.85f, 0.55f, 1f);
    [Tooltip("Tốc độ lướt về phía Player khi ra đòn (0 = chém tại chỗ không lướt).")]
    [SerializeField] private float lungeDashSpeed = 20.0f;
    [Tooltip("Thời gian lướt lao tới chém (giây).")]
    [SerializeField] private float lungeDashDuration = 0.24f;
    [SerializeField] private bool stopLungeAtEdge = true;
    [SerializeField] private float meleeRecoveryTime = 0.55f;
    [SerializeField] private Vector2 meleeHitboxOffset = new Vector2(2.6f, 1.8f);
    [SerializeField] private Vector2 meleeHitboxSize = new Vector2(3.6f, 3.0f);

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private EnemyHealth health;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Color baseSpriteColor = Color.white;
    private Transform playerTarget;

    private int facingDir = 1;
    public int FacingDir => facingDir;
    public bool DefaultSpriteFacesRight => defaultSpriteFacesRight;
    private float turnCooldownTimer;
    private float attackCooldownTimer;
    private bool isAttacking;
    private Vector3 homePos;
    private Coroutine attackCoroutine;

    private bool hasParamSpeed;
    private bool hasParamAttack;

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

        homePos = transform.position;
        CacheAnimatorParams();
        ApplyFacingVisual();
    }

    private void OnEnable()
    {
        if (health != null) health.OnRespawned += HandleRespawned;
    }

    private void OnDisable()
    {
        if (health != null) health.OnRespawned -= HandleRespawned;
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        isAttacking = false;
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

        if (playerTarget == null) FindPlayer();

        if (hasParamSpeed && anim != null)
        {
            anim.SetFloat("Speed", isAttacking ? 0f : Mathf.Abs(rb.linearVelocity.x));
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead || health.IsStunned) return;

        if (isAttacking) return;

        EnemyStatsSO stats = health.Stats;
        float patrolSpeed = stats != null ? stats.moveSpeed : 3.0f;
        float chaseSpeed = stats != null ? stats.chaseSpeed : 4.2f;
        float detectRange = stats != null ? stats.detectRange : 13f;
        float attackRange = stats != null ? stats.attackRange : 3.2f;

        if (mode == BehaviorMode.MeleeChaser && TryGetValidPlayer(detectRange, out float dx, out float dist))
        {
            int dirToPlayer = dx >= 0f ? 1 : -1;
            if (dirToPlayer != facingDir)
            {
                facingDir = dirToPlayer;
                ApplyFacingVisual();
            }

            if (dist <= attackRange && attackCooldownTimer <= 0f)
            {
                attackCoroutine = StartCoroutine(MeleeAttackRoutine());
                return;
            }

            // Chỉ tiến nếu phía trước còn mặt sàn và không có tường chắn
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

        // Tuần tra cơ bản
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

    private IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // Khóa hướng về phía Player trước khi lấy đà
        if (playerTarget != null)
        {
            float dx = playerTarget.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.15f)
            {
                facingDir = dx >= 0f ? 1 : -1;
                ApplyFacingVisual();
            }
        }

        // Pha 1: Lấy đà cảnh báo (lùi nhẹ 1 nhịp ngắn + nháy sáng vàng trước khi lướt)
        bool triggeredAttackAnim = false;
        float windupElapsed = 0f;
        float triggerAnimAt = Mathf.Max(0f, meleeWindupTime - 0.16f);

        while (windupElapsed < meleeWindupTime)
        {
            if (health.IsDead || health.IsStunned)
            {
                CleanupInterruptedAttack();
                yield break;
            }

            windupElapsed += Time.deltaTime;

            if (!triggeredAttackAnim && windupElapsed >= triggerAnimAt)
            {
                triggeredAttackAnim = true;
                if (hasParamAttack && anim != null) anim.SetTrigger("Attack");
            }

            // Lùi nhẹ trong 30% đầu pha lấy đà để tạo cảm giác co chân chuẩn bị phóng
            if (windupBackstepSpeed > 0f && windupElapsed < meleeWindupTime * 0.30f &&
                !IsWallAhead(-facingDir) && HasGroundAhead(-facingDir))
            {
                rb.linearVelocity = new Vector2(-facingDir * windupBackstepSpeed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }

            if (spriteRenderer != null && windupElapsed >= meleeWindupTime * 0.45f)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(windupElapsed * 38f);
                spriteRenderer.color = Color.Lerp(baseSpriteColor, windupTelegraphColor, pulse * 0.65f);
            }

            yield return null;
        }

        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        if (!triggeredAttackAnim && hasParamAttack && anim != null) anim.SetTrigger("Attack");

        // Pha 2: Lướt nhanh về phía Player và quét hitbox trong suốt cú lướt
        bool hitLanded = false;
        if (lungeDashSpeed > 0.01f && lungeDashDuration > 0.01f)
        {
            float lungeElapsed = 0f;
            while (lungeElapsed < lungeDashDuration)
            {
                if (health.IsDead || health.IsStunned)
                {
                    CleanupInterruptedAttack();
                    yield break;
                }

                lungeElapsed += Time.deltaTime;
                float t = Mathf.Clamp01(lungeElapsed / lungeDashDuration);
                bool blocked = IsWallAhead(facingDir) || (stopLungeAtEdge && !HasGroundAhead(facingDir));

                if (blocked)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                }
                else
                {
                    float speedFactor = Mathf.Lerp(1.0f, 0.35f, t * t);
                    rb.linearVelocity = new Vector2(facingDir * lungeDashSpeed * speedFactor, rb.linearVelocity.y);
                }

                if (!hitLanded)
                {
                    hitLanded = PerformMeleeHitCheck();
                }

                yield return null;
            }
        }
        else if (!health.IsDead && !health.IsStunned)
        {
            PerformMeleeHitCheck();
        }

        // Pha 3: Dừng lại & hồi chiêu sau cú lướt
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        float recElapsed = 0f;
        while (recElapsed < meleeRecoveryTime)
        {
            if (health.IsDead || health.IsStunned)
            {
                CleanupInterruptedAttack();
                yield break;
            }
            recElapsed += Time.deltaTime;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            yield return null;
        }

        EnemyStatsSO stats = health.Stats;
        attackCooldownTimer = stats != null ? stats.attackCooldown : 1.5f;
        isAttacking = false;
        attackCoroutine = null;
    }

    private void CleanupInterruptedAttack()
    {
        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        attackCooldownTimer = Mathf.Max(attackCooldownTimer, 0.85f);
        isAttacking = false;
        attackCoroutine = null;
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
            float dist = b.extents.x + 0.4f;
            return Physics2D.Raycast(origin, new Vector2(dir, 0f), dist, groundLayer).collider != null;
        }
        Vector2 fallback = (Vector2)transform.position + new Vector2(0f, wallRayHeight);
        return Physics2D.Raycast(fallback, new Vector2(dir, 0f), wallRayDistance, groundLayer).collider != null;
    }

    private bool HasGroundAhead(int dir)
    {
        if (bodyCollider != null)
        {
            Bounds b = bodyCollider.bounds;
            Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + 0.4f), b.min.y + 0.4f);
            return Physics2D.Raycast(origin, Vector2.down, 1.4f, groundLayer).collider != null;
        }
        Vector2 fallback = (Vector2)transform.position + new Vector2(dir * edgeLookAheadX, 0.5f);
        return Physics2D.Raycast(fallback, Vector2.down, ledgeRayDepth, groundLayer).collider != null;
    }

    private void ApplyFacingVisual()
    {
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        bool shouldBePositive = defaultSpriteFacesRight ? (facingDir >= 0) : (facingDir < 0);
        s.x = shouldBePositive ? absX : -absX;
        transform.localScale = s;
    }

    private void HandleRespawned()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        if (spriteRenderer != null) spriteRenderer.color = baseSpriteColor;
        isAttacking = false;
        attackCooldownTimer = 0.5f;
        turnCooldownTimer = 0f;
        facingDir = 1;
        ApplyFacingVisual();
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
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = Application.isPlaying ? homePos : transform.position;
        Gizmos.DrawLine(origin + Vector3.left * patrolRadius, origin + Vector3.right * patrolRadius);

        if (mode == BehaviorMode.MeleeChaser)
        {
            Gizmos.color = new Color(1f, 0.35f, 0.25f, 0.7f);
            Vector3 boxCenter = transform.position + new Vector3(facingDir * meleeHitboxOffset.x, meleeHitboxOffset.y, 0f);
            Gizmos.DrawWireCube(boxCenter, new Vector3(meleeHitboxSize.x, meleeHitboxSize.y, 0.1f));
        }
    }
}
