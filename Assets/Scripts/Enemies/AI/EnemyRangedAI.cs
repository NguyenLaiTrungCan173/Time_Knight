using System.Collections;
using UnityEngine;

/// <summary>
/// AI cho quái đánh xa Khu Ổ Chuột — Chuột chũi đống rác (Rubble Lobber):
/// - Đi tuần tra ngắn trên bục cao bằng animation đi bộ.
/// - Khi phát hiện Player trong tầm sẽ dừng lại, quay mặt về phía Player, chạy animation ném và phóng viên gạch vòng cung gây 1 tim sát thương.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyRangedAI : MonoBehaviour
{
    [Header("Tuần tra ngắn trên bục")]
    [SerializeField] private bool defaultSpriteFacesRight = true;
    [SerializeField] private LayerMask groundLayer = 1 << 8;
    [SerializeField] private float patrolRadius = 5f;
    [SerializeField] private float edgeLookAheadX = 1.2f;
    [SerializeField] private float ledgeRayDepth = 2.6f;
    [SerializeField] private float wallRayDistance = 1.2f;

    [Header("Ném gạch vòng cung (GDD: Chuột chũi đống rác)")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Vector2 throwOffset = new Vector2(0.8f, 3.0f);
    [SerializeField] private float throwWindupTime = 0.45f;
    [SerializeField] private float throwRecoveryTime = 0.55f;
    [SerializeField] private float projectileFlightTime = 0.78f;
    [SerializeField] private float projectileGravityScale = 2.6f;
    [SerializeField] private float maxThrowSpeedX = 18f;
    [SerializeField] private float verticalDetectTolerance = 10f;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private EnemyHealth health;
    private Animator anim;
    private Transform playerTarget;

    private Vector3 homePos;
    private int facingDir = 1;
    private float turnCooldownTimer;
    private float attackCooldownTimer;
    private bool isThrowing;
    private Coroutine throwCoroutine;

    private bool hasParamSpeed;
    private bool hasParamThrow;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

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
        if (throwCoroutine != null)
        {
            StopCoroutine(throwCoroutine);
            throwCoroutine = null;
        }
        isThrowing = false;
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
            anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead || health.IsStunned) return;

        if (isThrowing)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        EnemyStatsSO stats = health.Stats;
        float moveSpeed = stats != null ? stats.moveSpeed : 2.2f;
        float detectRange = stats != null ? stats.detectRange : 18f;

        if (TryGetValidPlayer(detectRange, out Vector2 playerPos))
        {
            facingDir = playerPos.x >= transform.position.x ? 1 : -1;
            ApplyFacingVisual();
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (attackCooldownTimer <= 0f)
            {
                throwCoroutine = StartCoroutine(ThrowBrickRoutine());
            }
            return;
        }

        // Tuần tra chậm trong phạm vi bục
        bool hitWall;
        bool noFloor;
        if (bodyCollider != null)
        {
            Bounds b = bodyCollider.bounds;
            hitWall = Physics2D.Raycast(new Vector2(b.center.x, b.center.y), new Vector2(facingDir, 0f), b.extents.x + 0.4f, groundLayer).collider != null;
            noFloor = Physics2D.Raycast(new Vector2(b.center.x + facingDir * (b.extents.x + 0.4f), b.min.y + 0.4f), Vector2.down, 1.4f, groundLayer).collider == null;
        }
        else
        {
            hitWall = Physics2D.Raycast((Vector2)transform.position + Vector2.up * 1.2f, new Vector2(facingDir, 0f), wallRayDistance, groundLayer).collider != null;
            noFloor = Physics2D.Raycast((Vector2)transform.position + new Vector2(facingDir * edgeLookAheadX, 0.5f), Vector2.down, ledgeRayDepth, groundLayer).collider == null;
        }
        bool outOfRange = (facingDir > 0 && transform.position.x > homePos.x + patrolRadius)
                       || (facingDir < 0 && transform.position.x < homePos.x - patrolRadius);

        if ((hitWall || noFloor || outOfRange) && turnCooldownTimer <= 0f)
        {
            facingDir = -facingDir;
            turnCooldownTimer = 0.3f;
            ApplyFacingVisual();
        }

        rb.linearVelocity = new Vector2(facingDir * moveSpeed, rb.linearVelocity.y);
    }

    private IEnumerator ThrowBrickRoutine()
    {
        isThrowing = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (hasParamThrow && anim != null)
        {
            anim.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(throwWindupTime);

        if (!health.IsDead && !health.IsStunned && projectilePrefab != null)
        {
            SpawnBrick();
        }

        yield return new WaitForSeconds(throwRecoveryTime);

        EnemyStatsSO stats = health.Stats;
        attackCooldownTimer = stats != null ? stats.attackCooldown : 2.2f;
        isThrowing = false;
        throwCoroutine = null;
    }

    private void SpawnBrick()
    {
        Vector2 spawnPos = bodyCollider != null
            ? new Vector2(bodyCollider.bounds.center.x + facingDir * throwOffset.x, bodyCollider.bounds.max.y - 0.2f)
            : (Vector2)transform.position + new Vector2(facingDir * throwOffset.x, throwOffset.y);
        Vector2 targetPos = playerTarget != null
            ? (Vector2)playerTarget.position + new Vector2(0f, 1.8f)
            : spawnPos + new Vector2(facingDir * 8f, 0f);

        float flightT = Mathf.Clamp(Vector2.Distance(spawnPos, targetPos) / 14f, 0.5f, 1.05f) * (projectileFlightTime / 0.78f);
        float gravity = Mathf.Abs(Physics2D.gravity.y) * projectileGravityScale;

        float vx = Mathf.Clamp((targetPos.x - spawnPos.x) / flightT, -maxThrowSpeedX, maxThrowSpeedX);
        float vy = ((targetPos.y - spawnPos.y) + 0.5f * gravity * flightT * flightT) / flightT;
        vy = Mathf.Clamp(vy, 6f, 24f);

        GameObject projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        EnemyBrickProjectile proj = projObj.GetComponent<EnemyBrickProjectile>();
        if (proj != null)
        {
            float hearts = health.Stats != null ? health.Stats.attackHeartDamage : 1f;
            proj.Launch(new Vector2(vx, vy), projectileGravityScale, hearts, groundLayer);
        }
    }

    private bool TryGetValidPlayer(float detectRange, out Vector2 playerPos)
    {
        playerPos = Vector2.zero;
        if (playerTarget == null) return false;

        PlayerHealth ph = playerTarget.GetComponent<PlayerHealth>();
        if (ph != null && ph.IsDead) return false;

        Vector2 delta = playerTarget.position - transform.position;
        if (Mathf.Abs(delta.y) > verticalDetectTolerance) return false;
        if (delta.magnitude > detectRange) return false;

        playerPos = playerTarget.position;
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

    private void HandleRespawned()
    {
        if (throwCoroutine != null)
        {
            StopCoroutine(throwCoroutine);
            throwCoroutine = null;
        }
        isThrowing = false;
        attackCooldownTimer = 0.8f;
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
            else if (p.name == "Attack" && p.type == AnimatorControllerParameterType.Trigger) hasParamThrow = true;
        }
    }
}
