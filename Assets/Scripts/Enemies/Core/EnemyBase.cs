using UnityEngine;

public enum EnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Hurt,
    Dead
}

/// <summary>
/// Base class cho toàn bộ quái vật (Normal & Elite) trong Time Knight.
/// Quản lý State Machine: Idle, Patrol, Chase, Attack, Hurt, Dead.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(KnockbackSystem))]
public class EnemyBase : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] protected EnemyData data;

    [Header("References")]
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Animator animator;
    [SerializeField] protected LayerMask playerLayer;

    // Components
    protected Rigidbody2D rb;
    protected BoxCollider2D bodyCol;
    protected HealthSystem health;
    protected KnockbackSystem knockback;
    protected Transform playerTarget;

    // FSM State
    protected EnemyState currentState = EnemyState.Idle;
    protected float stateTimer = 0f;
    protected float lastAttackTime = -99f;
    protected bool facingRight = false;
    protected Vector3 spawnPosition;
    protected int patrolDirection = 1;

    protected static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
    protected static readonly int AnimAttack = Animator.StringToHash("Attack");
    protected static readonly int AnimHurt = Animator.StringToHash("Hurt");
    protected static readonly int AnimDead = Animator.StringToHash("Dead");

    // Properties
    public EnemyState CurrentState => currentState;
    public EnemyData Data => data;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCol = GetComponent<BoxCollider2D>();
        health = GetComponent<HealthSystem>();
        knockback = GetComponent<KnockbackSystem>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        spawnPosition = transform.position;

        if (data != null)
        {
            health.Initialize(data.maxHealth);
            // 0.08s đủ chống double-hit cùng 1 nhát chém nhưng không nuốt đòn đánh nhanh (0.35s / Overdrive 0.23s)
            knockback.Configure(5f * (1f - data.knockbackResistance), 0.16f, 0.08f);
        }
    }

    protected virtual void OnEnable()
    {
        SlumWorldState.OnCheckpointRested += HandleCheckpointRested;
    }

    protected virtual void OnDisable()
    {
        SlumWorldState.OnCheckpointRested -= HandleCheckpointRested;
    }

    protected virtual void Start()
    {
        // Find player
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) playerTarget = p.transform;
        else
        {
            var pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTarget = pc.transform;
        }

        // Bảo vệ runtime: luôn đảm bảo playerLayer chứa đúng layer thực tế của Player (kể cả layer 9 "Player ")
        EnsurePlayerLayerMask();

        // Subscriptions
        health.OnDamageTaken.AddListener(OnTakeDamage);
        health.OnDeath.AddListener(OnDeath);

        SetState(EnemyState.Idle);
    }

    protected void EnsurePlayerLayerMask()
    {
        if (playerTarget != null)
        {
            playerLayer |= (1 << playerTarget.gameObject.layer);
        }
        int pTrim = LayerMask.NameToLayer("Player");
        int pSpace = LayerMask.NameToLayer("Player ");
        if (pTrim >= 0) playerLayer |= (1 << pTrim);
        if (pSpace >= 0) playerLayer |= (1 << pSpace);
    }

    protected virtual void Update()
    {
        if (currentState == EnemyState.Dead) return;

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdleState();
                break;
            case EnemyState.Patrol:
                HandlePatrolState();
                break;
            case EnemyState.Chase:
                HandleChaseState();
                break;
            case EnemyState.Attack:
                HandleAttackState();
                break;
            case EnemyState.Hurt:
                HandleHurtState();
                break;
        }

        UpdateAnimator();
    }

    protected virtual void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat(AnimMoveSpeed, Mathf.Abs(rb.linearVelocity.x));
    }

    // ─────────────────────────────────────────────────────
    #region State Logic
    // ─────────────────────────────────────────────────────

    protected virtual void HandleIdleState()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if (CanSeePlayer())
        {
            SetState(EnemyState.Chase);
            return;
        }

        if (stateTimer <= 0f)
        {
            patrolDirection = Random.value > 0.5f ? 1 : -1;
            SetState(EnemyState.Patrol);
        }
    }

    protected virtual void HandlePatrolState()
    {
        if (CanSeePlayer())
        {
            SetState(EnemyState.Chase);
            return;
        }

        float speed = data != null ? data.moveSpeed : 2f;

        // Kiểm tra mép vực & tường phía trước để quái đứng trên ban công không tự rơi xuống vực
        if (!HasGroundAhead(patrolDirection) || HasWallAhead(patrolDirection))
        {
            patrolDirection = -patrolDirection;
            FaceDirection(patrolDirection > 0);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            SetState(EnemyState.Idle);
            return;
        }

        rb.linearVelocity = new Vector2(patrolDirection * speed, rb.linearVelocity.y);

        // Turn around after patrol timer or distance
        if (Mathf.Abs(transform.position.x - spawnPosition.x) > 8.5f || stateTimer <= 0f)
        {
            patrolDirection = -patrolDirection;
            SetState(EnemyState.Idle);
        }

        FaceDirection(patrolDirection > 0);
    }

    protected bool HasGroundAhead(float dir)
    {
        int groundMask = LayerMask.GetMask("Ground ", "Ground", "WallJumpable");
        if (groundMask == 0) groundMask = 1 << 8;
        float probeX = bodyCol != null
            ? (dir > 0f ? bodyCol.bounds.max.x + 0.45f : bodyCol.bounds.min.x - 0.45f)
            : (transform.position.x + dir * 1.2f);
        float probeY = bodyCol != null ? bodyCol.bounds.min.y + 0.35f : transform.position.y;
        return Physics2D.Raycast(new Vector2(probeX, probeY), Vector2.down, 1.8f, groundMask).collider != null;
    }

    protected bool HasWallAhead(float dir)
    {
        int groundMask = LayerMask.GetMask("Ground ", "Ground", "WallJumpable");
        if (groundMask == 0) groundMask = 1 << 8;
        Vector2 origin = bodyCol != null
            ? new Vector2(dir > 0f ? bodyCol.bounds.max.x + 0.05f : bodyCol.bounds.min.x - 0.05f, bodyCol.bounds.center.y)
            : (Vector2)transform.position;
        return Physics2D.Raycast(origin, dir > 0f ? Vector2.right : Vector2.left, 0.55f, groundMask).collider != null;
    }

    protected virtual void HandleChaseState()
    {
        if (playerTarget == null) { SetState(EnemyState.Idle); return; }

        float distance = Vector2.Distance(transform.position, playerTarget.position);

        if (distance > (data != null ? data.detectionRange * 1.5f : 12f))
        {
            SetState(EnemyState.Idle);
            return;
        }

        float dirX = Mathf.Sign(playerTarget.position.x - transform.position.x);
        FaceDirection(dirX > 0);

        float attackRange = data != null ? data.attackRange : 1.6f;
        if (distance <= attackRange)
        {
            if (Time.time - lastAttackTime >= (data != null ? data.attackCooldown : 1.8f))
            {
                SetState(EnemyState.Attack);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
            return;
        }

        if (!HasGroundAhead(dirX) || HasWallAhead(dirX))
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float speed = data != null ? data.chaseSpeed : 3.5f;
        rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);
    }

    protected virtual void HandleAttackState()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (stateTimer <= 0f)
        {
            SetState(EnemyState.Chase);
        }
    }

    protected virtual void HandleHurtState()
    {
        if (stateTimer <= 0f)
        {
            SetState(EnemyState.Chase);
        }
    }
    #endregion

    // ─────────────────────────────────────────────────────
    #region Public / Protected Actions
    // ─────────────────────────────────────────────────────

    public virtual void SetState(EnemyState newState)
    {
        currentState = newState;
        switch (newState)
        {
            case EnemyState.Idle:
                stateTimer = Random.Range(1f, 2.5f);
                break;
            case EnemyState.Patrol:
                stateTimer = Random.Range(2f, 4f);
                break;
            case EnemyState.Attack:
                stateTimer = 0.8f;
                lastAttackTime = Time.time;
                if (animator != null) animator.SetTrigger(AnimAttack);
                ExecuteAttack();
                break;
            case EnemyState.Hurt:
                stateTimer = 0.35f;
                if (animator != null) animator.SetTrigger(AnimHurt);
                break;
            case EnemyState.Dead:
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
                foreach (var col in GetComponents<Collider2D>()) col.enabled = false;
                if (animator != null)
                {
                    animator.SetFloat(AnimMoveSpeed, 0f);
                    animator.SetBool(AnimDead, true);
                }
                break;
        }
    }

    protected virtual void ExecuteAttack()
    {
        Vector2 origin = attackPoint != null ? (Vector2)attackPoint.position : (Vector2)transform.position + (facingRight ? Vector2.right : Vector2.left) * 1.2f;
        float radius = data != null ? data.attackRange : 1.6f;
        int damage = data != null ? data.attackDamage : 20;

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, radius, playerLayer);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                var pHealth = hit.GetComponent<HealthSystem>();
                if (pHealth != null && !pHealth.IsDead && pHealth.TakeDamage(damage, origin))
                {
                    var pKnock = hit.GetComponent<KnockbackSystem>();
                    if (pKnock != null)
                    {
                        pKnock.ApplyKnockback(transform.position, 6f);
                    }
                }
                break;
            }
        }
    }

    protected virtual void OnTakeDamage(int amount, Vector2 hitPoint)
    {
        SFXManager.Play("sfx_enemy_hurt", 0.78f, 0.09f);
        if (currentState != EnemyState.Dead)
        {
            SetState(EnemyState.Hurt);
        }
    }

    protected virtual void OnDeath()
    {
        SFXManager.Play("sfx_enemy_death", 0.88f, 0.07f);
        SetState(EnemyState.Dead);

        // Award time fragments (luôn đồng bộ vào SlumWorldState ngay cả khi scene không có TimeFragmentSystem)
        if (data != null)
        {
            int reward = Random.Range(data.rewardFragmentsMin, data.rewardFragmentsMax + 1);
            if (reward > 0)
            {
                if (TimeFragmentSystem.Instance != null)
                    TimeFragmentSystem.Instance.AddFragments(reward);
                else
                    SlumWorldState.AddTimeShards(reward);
            }
        }

        // Handle death explosion if elite guardian
        if (data != null && data.explodeOnDeath)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, data.explosionRadius, playerLayer);
            foreach (var h in hits)
            {
                var ph = h.GetComponent<HealthSystem>();
                if (ph != null) ph.TakeDamage(data.explosionDamage, transform.position);
            }
        }

        if (hideAfterDeathRoutine != null) StopCoroutine(hideAfterDeathRoutine);
        hideAfterDeathRoutine = StartCoroutine(HideAfterDeathRoutine());
    }

    private Coroutine hideAfterDeathRoutine;

    private System.Collections.IEnumerator HideAfterDeathRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        if (currentState == EnemyState.Dead && spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        hideAfterDeathRoutine = null;
    }

    protected virtual void HandleCheckpointRested()
    {
        if (hideAfterDeathRoutine != null)
        {
            StopCoroutine(hideAfterDeathRoutine);
            hideAfterDeathRoutine = null;
        }

        transform.position = spawnPosition;
        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
        }
        foreach (var col in GetComponents<Collider2D>()) col.enabled = true;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (animator != null)
        {
            animator.SetBool(AnimDead, false);
            animator.SetFloat(AnimMoveSpeed, 0f);
        }
        if (health != null) health.Revive();
        lastAttackTime = -99f;
        SetState(EnemyState.Idle);
    }

    protected bool CanSeePlayer()
    {
        if (playerTarget == null) return false;
        if (Mathf.Abs(playerTarget.position.y - transform.position.y) > 8.5f) return false;
        float dist = Vector2.Distance(transform.position, playerTarget.position);
        float range = data != null ? data.detectionRange : 14f;
        return dist <= range;
    }

    protected void FaceDirection(bool right)
    {
        facingRight = right;
        float absX = Mathf.Max(0.01f, Mathf.Abs(transform.localScale.x));
        transform.localScale = new Vector3(facingRight ? absX : -absX, transform.localScale.y, transform.localScale.z);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (data != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, data.detectionRange);

            Vector2 origin = attackPoint != null ? (Vector2)attackPoint.position : (Vector2)transform.position + (facingRight ? Vector2.right : Vector2.left) * 1.2f;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(origin, data.attackRange);
        }
    }

    #endregion
}
