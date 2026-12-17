using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class FinalBossAI : MonoBehaviour
{
    [Header("1. Điểm gốc đo khoảng cách & Phát hiện")]
    [Tooltip("Kéo MeleeHitPoint hoặc điểm ở đầu/ngực Boss vào đây để đo khoảng cách chuẩn từ mặt trước Boss")]
    [SerializeField] private Transform rangeOrigin;
    [SerializeField] private float detectRange = 18f;
    [SerializeField] private float moveSpeed = 3.8f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("2. Ranh giới Cận chiến (Trong Vòng Đỏ)")]
    [SerializeField] private float meleeRange = 3.3f;
    [SerializeField] private Transform meleeHitPoint;
    [SerializeField] private Vector2 meleeBoxSize = new Vector2(2.5f, 4f);
    [SerializeField] private int meleeDamage = 25;
    [SerializeField] private float meleeKnockback = 9f;

    [Header("3. Ranh giới Tầm xa & Thời gian đứng nghỉ")]
    [SerializeField] private float maxRangedRange = 8f;
    [SerializeField] private Transform rangedFirePoint;
    [SerializeField] private GameObject darkSmokeProjectilePrefab;
    [SerializeField] private float rangedCooldown = 4.5f;
    [Tooltip("Thời gian Boss đứng im nghỉ ngơi (Idle) sau khi phun khói tầm xa")]
    [SerializeField] private float rangedRecoveryDuration = 1.5f;

    [Header("4. Nhịp độ, Phase 2 Bán Tàng Hình (CD 10s) & Layer")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float stealthCooldown = 10f;
    [SerializeField] private LayerMask playerLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private BossHealth bossHealth;

    private bool isFacingRight = true;
    private bool isAttacking = false;
    private bool isRangedAttack = false;
    private bool isStealthAmbushing = false;
    private bool isDead = false;

    private float nextAttackTime = 0f;
    private float nextRangedTime = 0f;
    private float nextStealthTime = 0f;
    private float attackFailsafeTimer = 0f;
    private float recoveryTimer = 0f;

    public bool IsAttacking => isAttacking || isStealthAmbushing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossHealth = GetComponent<BossHealth>();

        if (rangeOrigin == null) rangeOrigin = transform;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    private void Update()
    {
        if (isDead) return;
        if (player == null)
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
            return;
        }

        if (bossHealth != null && bossHealth.CurrentHealth <= 0)
        {
            isDead = true;
            StopHorizontalMove();
            return;
        }

        if (isStealthAmbushing) return;

        // Phase 2 (<50% HP): Kỹ năng Bán Tàng Hình áp sát đánh cận chiến (CD 10s theo GDD)
        if (!isAttacking && bossHealth != null && bossHealth.IsPhase2 && Time.time >= nextStealthTime)
        {
            nextStealthTime = Time.time + stealthCooldown;
            StartCoroutine(Phase2StealthAmbushRoutine());
            return;
        }

        // 1. Đang thực hiện animation tấn công
        if (isAttacking)
        {
            StopHorizontalMove();
            attackFailsafeTimer -= Time.deltaTime;
            if (attackFailsafeTimer <= 0f)
            {
                FinishCurrentAttack();
            }
            return;
        }

        // 2. Đang trong thời gian đứng im hồi sức sau đòn tầm xa
        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.deltaTime;
            StopHorizontalMove(); // Đứng im và giữ Animator ở trạng thái Idle
            return;
        }

        Vector2 originPos = rangeOrigin != null ? (Vector2)rangeOrigin.position : (Vector2)transform.position;
        float distanceX = Mathf.Abs(player.position.x - originPos.x);
        float distanceY = Mathf.Abs(player.position.y - originPos.y);

        if (distanceX > detectRange || distanceY > 18f)
        {
            StopHorizontalMove();
            return;
        }

        FacePlayer();

        // 3. Ở GẦN (<= meleeRange): Đánh cận chiến
        if (distanceX <= meleeRange)
        {
            StopHorizontalMove();
            if (Time.time >= nextAttackTime)
            {
                StartAttack("MeleeAttack", false);
            }
        }
        // 4. Ở XA (> meleeRange và <= maxRangedRange): Tấn công tầm xa
        else if (distanceX <= maxRangedRange)
        {
            if (Time.time >= nextRangedTime && Time.time >= nextAttackTime)
            {
                StopHorizontalMove();
                nextRangedTime = Time.time + rangedCooldown;
                StartAttack("RangedAttack", true);
            }
            else
            {
                MoveTowardsPlayer();
            }
        }
        // 5. QUÁ XA (> maxRangedRange): Bò tiến vào tầm bắn
        else
        {
            MoveTowardsPlayer();
        }
    }

    private void MoveTowardsPlayer()
    {
        bool hasGroundAhead = groundCheck == null || Physics2D.Raycast(groundCheck.position, Vector2.down, 1.4f, groundLayer);
        if (!hasGroundAhead)
        {
            StopHorizontalMove();
            return;
        }

        float dir = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
        animator.SetBool("IsMoving", true);
    }

    private void StopHorizontalMove()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        animator.SetBool("IsMoving", false);
    }

    private void FacePlayer()
    {
        bool shouldFaceRight = player.position.x > transform.position.x;
        if (shouldFaceRight != isFacingRight)
        {
            isFacingRight = shouldFaceRight;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1f : -1f);
            transform.localScale = scale;
        }
    }

    private void StartAttack(string triggerName, bool ranged)
    {
        isAttacking = true;
        isRangedAttack = ranged;
        attackFailsafeTimer = 2.0f;
        float cdScale = (bossHealth != null && bossHealth.IsPhase2) ? 0.72f : 1f;
        nextAttackTime = Time.time + attackCooldown * cdScale;
        animator.SetTrigger(triggerName);
    }

    private System.Collections.IEnumerator Phase2StealthAmbushRoutine()
    {
        isStealthAmbushing = true;
        Color baseCol = spriteRenderer != null ? spriteRenderer.color : Color.white;
        if (spriteRenderer != null) spriteRenderer.color = new Color(0.55f, 0.58f, 0.65f, 0.24f);

        float t = 0f;
        while (t < 1.1f && !isDead && player != null)
        {
            FacePlayer();
            float dir = isFacingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * moveSpeed * 2.1f, rb.linearVelocity.y);
            if (Mathf.Abs(player.position.x - transform.position.x) <= meleeRange * 0.9f) break;
            t += Time.deltaTime;
            yield return null;
        }

        StopHorizontalMove();
        if (spriteRenderer != null) spriteRenderer.color = baseCol;
        if (!isDead)
        {
            StartAttack("MeleeAttack", false);
            DealBossMeleeDamage();
        }
        yield return new WaitForSeconds(0.5f);
        isStealthAmbushing = false;
    }

    private void FinishCurrentAttack()
    {
        isAttacking = false;
        // Nếu vừa kết thúc đòn tầm xa -> kích hoạt bộ đếm đứng im
        if (isRangedAttack)
        {
            recoveryTimer = rangedRecoveryDuration;
            isRangedAttack = false;
        }
    }

    // === ANIMATION EVENT 1: Frame 4 của Boss_MeleeAttack ===
    public void DealBossMeleeDamage()
    {
        if (meleeHitPoint == null || isDead) return;

        Vector2 box = (bossHealth != null && bossHealth.IsPhase2) ? meleeBoxSize * 1.25f : meleeBoxSize;
        Collider2D[] hits = Physics2D.OverlapBoxAll(meleeHitPoint.position, box, 0f);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth ph = hit.GetComponent<PlayerHealth>() ?? hit.GetComponentInParent<PlayerHealth>();
            if (ph != null && !ph.IsDead)
            {
                ph.TakeHeartDamage(2f, transform.position);
                break;
            }
        }
    }

    // === ANIMATION EVENT 2: Frame 4 của Boss_RangedAttack ===
    public void FireDarkSmokeProjectile()
    {
        if (isDead || darkSmokeProjectilePrefab == null || rangedFirePoint == null) return;

        GameObject smoke = Instantiate(darkSmokeProjectilePrefab, rangedFirePoint.position, Quaternion.identity);
        smoke.SetActive(true);
        Vector3 sc = darkSmokeProjectilePrefab.transform.localScale;
        float absX = Mathf.Abs(sc.x) > 0.01f ? Mathf.Abs(sc.x) : 1f;
        float absY = Mathf.Abs(sc.y) > 0.01f ? Mathf.Abs(sc.y) : 1f;
        smoke.transform.localScale = new Vector3(isFacingRight ? absX : -absX, absY, 1f);
    }

    // === ANIMATION EVENT 3: Frame cuối của CẢ HAI clip Attack ===
    public void OnBossAttackFinished()
    {
        FinishCurrentAttack();
    }

    private void OnDrawGizmos()
    {
        Vector3 origin = rangeOrigin != null ? rangeOrigin.position : transform.position;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, meleeRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(origin, maxRangedRange);

        if (meleeHitPoint != null)
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.4f);
            Gizmos.DrawCube(meleeHitPoint.position, meleeBoxSize);
        }
    }
}