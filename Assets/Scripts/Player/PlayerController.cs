using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển ngang")]
    public float moveSpeed = 18f;
    public float groundAcceleration = 140f;
    public float airAcceleration = 90f;

    [Header("Nhảy kiểu Celeste")]
    public float jumpForce = 32f;
    [Range(0.1f, 1f)]
    public float jumpCutMultiplier = 0.5f;

    [Header("Trọng lực & Cảm giác trên không")]
    public float baseGravityScale = 6.4f;
    public float fallGravityMultiplier = 1.8f;
    public float apexGravityMultiplier = 0.5f;
    public float apexVelocityThreshold = 4f;
    public float maxFallSpeed = 40f;

    [Header("Hỗ trợ điều khiển (Forgiveness)")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float checkRadius = 0.4f;
    public LayerMask groundLayer;

    [Header("Nhảy Bám Tường & Nhảy Đôi (GDD Phần 5.2)")]
    public bool allowWallJumpWithoutBoss = false;
    public bool allowDoubleJumpWithoutBoss = false;
    public float wallSlideSpeed = 4.5f;
    public Vector2 wallJumpForce = new Vector2(20f, 30f);
    public float wallJumpLockDuration = 0.14f;
    public float wallCoyoteTime = 0.15f;
    public float doubleJumpMultiplier = 0.94f;
    public float barClimbSpeed = 10f;
    public float dropThroughDuration = 0.22f;

    [Header("Tấn công (Đánh ngang / Lên / Đâm xuống Pogo)")]
    public float attackDuration = 0.32f;
    public float attackCooldown = 0.35f;
    public float attackHitActiveDuration = 0.18f;
    public float attackBufferTime = 0.12f;
    public float attackRange = 3.2f;
    public Vector2 attackBoxSize = new Vector2(3.7f, 3.8f);
    public float attackHitRecoilSpeed = 12f;
    public float attackHitRecoilDuration = 0.10f;
    public Vector2 downAttackOffset = new Vector2(0f, -0.6f);
    public Vector2 downAttackBoxSize = new Vector2(3.6f, 3.4f);
    public float pogoBounceVelocity = 27f;

    [Header("Đánh lên (Up Attack: W + Đánh)")]
    public Vector2 upAttackOffset = new Vector2(0.8f, 5.2f);
    public Vector2 upAttackBoxSize = new Vector2(4.4f, 4.6f);

    [Header("Phản đòn (Parry: Chuột phải / L) & Quá tải Thời gian (Overdrive: Q)")]
    public float parryWindowDuration = 0.24f;
    public float parryCooldown = 0.55f;
    public float parryEnergyCost = 2f;
    public float parryTimeFreezeDuration = 0.4f;
    public float parryDamageMultiplier = 2.0f;
    public float overdriveDuration = 12f;
    public float overdriveDamageMultiplier = 1.6f;
    public float overdriveCooldownMultiplier = 0.65f;

    [Header("Hiệu ứng VFX (pixelfx)")]
    public OneShotSpriteVFX swordSlashVfxPrefab;
    public OneShotSpriteVFX hitSparkVfxPrefab;
    public Vector2 swordSlashOffset = new Vector2(0.25f, 0.25f);
    public Vector2 upSlashOffset = new Vector2(0.35f, 3.0f);

    [Header("Lướt (Dash: Shift / K)")]
    public float dashSpeed = 38f;
    public float dashDuration = 0.20f;
    public float dashCooldown = 2.0f;
    public bool allowAirDash = true;
    public bool dashGrantsInvulnerability = false;
    public float ghostCloakCooldown = 3.0f;
    public OneShotSpriteVFX dashBurstVfxPrefab;
    public Material dashGhostMaterial;
    public float dashGhostInterval = 0.038f;
    public float dashGhostLifetime = 0.22f;
    public Color dashGhostStartColor = new Color(0.32f, 0.92f, 0.90f, 0.72f);
    public Color dashGhostEndColor = new Color(0.10f, 0.35f, 0.65f, 0f);

    private enum AttackDirection { Normal, Up, Down }

    private float attackCooldownCounter;
    private float attackBufferCounter;
    private float attackTimer;
    private float attackHitTimer;
    private float attackRecoilTimer;
    private float attackRecoilDir;
    private bool isAttacking;
    private bool isDashing;
    public bool IsDashing => isDashing;
    private bool currentDashHasGhostCloak;
    private int dashIgnoredEnemyLayer = -1;
    private float dashTimer;
    private float dashCooldownCounter;
    private float ghostCloakTimer;
    private float dashGhostTimer;
    private int dashDir = 1;
    private bool hasAirDash = true;
    private bool hasDoubleJumpCharge = true;

    private bool isTouchingWall;
    private bool isWallSliding;
    private int wallDir;
    private float wallCoyoteCounter;
    private float wallJumpLockTimer;
    private bool isGrabbingBar;
    private float barRegrabTimer;
    private float steamPushTimer;
    private float steamPushVelocityX;
    private ConveyorSlab activeConveyorSlab;
    private float conveyorCarryVelocityX;

    private bool isParrying;
    private float parryWindowTimer;
    private float parryCooldownTimer;
    private bool nextAttackParryEmpowered;
    private Coroutine parryFreezeCoroutine;

    private bool isOverdriveActive;
    private float overdriveTimer;
    public bool IsOverdriveActive => isOverdriveActive;
    public bool IsParrying => isParrying;
    public bool IsWallSliding => isWallSliding;

    private AttackDirection currentAttackDir;
    private bool currentSwingGainedEnergy;
    private bool currentSwingAppliedRecoil;
    private bool currentSwingPogoed;
    private readonly HashSet<IDamageable> currentSwingHitDamageables = new HashSet<IDamageable>();
    private readonly HashSet<DestructibleWall> currentSwingHitWalls = new HashSet<DestructibleWall>();
    [Header("Ladder")]
    [SerializeField] private float ladderClimbSpeed = 4f;
    private readonly HashSet<LadderClimbZone> ladderZones = new HashSet<LadderClimbZone>();
    private bool isClimbingLadder;
    public bool IsClimbing => isClimbingLadder || isGrabbingBar;

    private bool isSitting;
    public bool IsSitting => isSitting;

    private float timeSlowMultiplier = 1f;
    private float timeSlowTimer;
    public bool IsTimeSlowed => timeSlowTimer > 0f;

    public void ApplyTimeSlow(float multiplier, float duration)
    {
        timeSlowMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);
        timeSlowTimer = Mathf.Max(timeSlowTimer, duration);
    }

    private Rigidbody2D rb;
    private BoxCollider2D boxCol;
    private SpriteRenderer spriteRenderer;
    private PlayerHealth playerHealth;
    private PlayerClockEnergy clockEnergy;
    private PlayerRelicSystem relicSystem;
    private float moveX;
    private float moveY;
    private bool isGrounded;
    public bool IsGrounded => isGrounded;

    private Animator anim;
    private bool hasParamIsDashing;
    private bool hasParamDash;
    private bool hasParamIsWallSliding;
    private ContactFilter2D groundContactFilter;
    private readonly ContactPoint2D[] contactBuffer = new ContactPoint2D[8];
    private LayerMask wallJumpableLayerMask;
    private LayerMask ironBarLayerMask;

    private bool wasGroundedLastFrame;
    private float footstepTimer;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private float jumpCooldownCounter;

    private bool HasWallJumpUnlocked => allowWallJumpWithoutBoss || SlumWorldState.HasWallJump;
    private bool HasDoubleJumpUnlocked => allowDoubleJumpWithoutBoss || SlumWorldState.HasDoubleJump;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerHealth = GetComponent<PlayerHealth>();
        clockEnergy = GetComponent<PlayerClockEnergy>();
        relicSystem = GetComponent<PlayerRelicSystem>();
        if (relicSystem == null) relicSystem = gameObject.AddComponent<PlayerRelicSystem>();

        rb.gravityScale = baseGravityScale;
        anim = GetComponent<Animator>();
        CacheDashAnimatorParams();

        if (!CompareTag("Player"))
        {
            try { gameObject.tag = "Player"; } catch { }
        }

        groundContactFilter = new ContactFilter2D();
        groundContactFilter.useLayerMask = true;
        groundContactFilter.layerMask = groundLayer;
        groundContactFilter.useNormalAngle = true;
        groundContactFilter.minNormalAngle = 45f;
        groundContactFilter.maxNormalAngle = 135f;

        // Cho phép Wall Jump bám được lên MỌI tường rắn thuộc bất kỳ layer địa hình/tường nào
        // (Default, Ground, WallJumpable, Piston, v.v.), chỉ loại trừ Player, quái, đạn, bẫy, vật phẩm, thanh sắt, vùng camera & UI.
        int excludedWallMask = 0;
        string[] nonWallLayers =
        {
            "TransparentFX", "Ignore Raycast", "Water", "UI",
            "Player", "Player ", "Enemy", "EnemyProjectile", "EnemyHitbox",
            "IronBar", "Hazard", "Items", "CameraBound"
        };
        for (int i = 0; i < nonWallLayers.Length; i++)
        {
            int idx = LayerMask.NameToLayer(nonWallLayers[i]);
            if (idx >= 0) excludedWallMask |= (1 << idx);
        }
        excludedWallMask |= (1 << gameObject.layer);
        wallJumpableLayerMask = ~excludedWallMask;

        int barLayerIdx = LayerMask.NameToLayer("IronBar");
        ironBarLayerMask = barLayerIdx >= 0 ? (1 << barLayerIdx) : 0;
    }

    void Update()
    {
        ReadInput();
        UpdateTimers();
        HandleOverdrive();
        HandleParry();
        HandleIronBar();
        HandleDash();
        HandleJump();
        HandleAttack();
        FlipSprite();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        CheckGround();
        CheckWall();
        ApplyHorizontalMovement();
        ApplyCelesteGravity();
    }

    /// <summary>Hỗ trợ đẩy ngang từ van xả hơi Nhà Máy (SteamValve.cs).</summary>
    public void ApplySteamPush(float pushVelocityX, float duration)
    {
        steamPushVelocityX = pushVelocityX;
        steamPushTimer = Mathf.Max(steamPushTimer, duration);
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(pushVelocityX, rb.linearVelocity.y);
        }
    }

    /// <summary>Ghi nhận vận tốc cuốn ngang từ tấm băng chuyền (ConveyorSlab.cs) không làm méo scale Player.</summary>
    public void SetConveyorVelocity(ConveyorSlab slab, float velocityX)
    {
        activeConveyorSlab = slab;
        conveyorCarryVelocityX = velocityX;
    }

    public void ClearConveyorVelocity(ConveyorSlab slab)
    {
        if (activeConveyorSlab == slab)
        {
            activeConveyorSlab = null;
            conveyorCarryVelocityX = 0f;
        }
    }

    private void ReadInput()
    {
        moveX = 0f;
        moveY = 0f;
        if (Time.timeScale <= 0f || Keyboard.current == null) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal)) return;

        if (isSitting)
        {
            if (InventoryUIController.IsAnyOpen) return;

            if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame ||
                Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                SetSitting(false);
            }
            return;
        }

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY -= 1f;

        // Tụt qua bục One-Way (S / ↓ + Space)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (moveY < -0.5f && isGrounded && TryDropThroughOneWay())
            {
                return;
            }
            jumpBufferCounter = jumpBufferTime;
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0f && !isGrabbingBar && !isClimbingLadder)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    private bool TryDropThroughOneWay()
    {
        Collider2D[] footHits = GetFootOverlaps(0.18f);
        var effectors = new List<Collider2D>();
        foreach (Collider2D c in footHits)
        {
            if (c != null && c.GetComponent<PlatformEffector2D>() != null)
            {
                effectors.Add(c);
            }
        }
        if (effectors.Count == 0) return false;
        StartCoroutine(DropThroughRoutine(effectors));
        return true;
    }

    private IEnumerator DropThroughRoutine(List<Collider2D> platforms)
    {
        if (boxCol == null) yield break;
        foreach (Collider2D p in platforms)
        {
            if (p != null) Physics2D.IgnoreCollision(boxCol, p, true);
        }
        if (rb != null) rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Min(rb.linearVelocity.y, -4f));
        yield return new WaitForSeconds(dropThroughDuration);
        foreach (Collider2D p in platforms)
        {
            if (p != null) Physics2D.IgnoreCollision(boxCol, p, false);
        }
    }

    private void UpdateTimers()
    {
        float dt = Time.deltaTime;
        if (jumpCooldownCounter > 0f) jumpCooldownCounter -= dt;

        if (isGrounded && jumpCooldownCounter <= 0f)
        {
            coyoteCounter = coyoteTime;
            hasDoubleJumpCharge = true;
        }
        else
        {
            coyoteCounter -= dt;
        }

        if (jumpBufferCounter > 0f) jumpBufferCounter -= dt;
        if (attackCooldownCounter > 0f) attackCooldownCounter -= dt;
        if (attackBufferCounter > 0f) attackBufferCounter -= dt;
        if (attackRecoilTimer > 0f) attackRecoilTimer -= dt;
        if (dashCooldownCounter > 0f) dashCooldownCounter -= dt;
        if (ghostCloakTimer > 0f) ghostCloakTimer -= dt;
        if (wallCoyoteCounter > 0f) wallCoyoteCounter -= dt;
        if (wallJumpLockTimer > 0f) wallJumpLockTimer -= dt;
        if (barRegrabTimer > 0f) barRegrabTimer -= dt;
        if (steamPushTimer > 0f) steamPushTimer -= dt;
        if (parryCooldownTimer > 0f) parryCooldownTimer -= dt;
        if (timeSlowTimer > 0f)
        {
            timeSlowTimer -= dt;
            if (timeSlowTimer <= 0f) timeSlowMultiplier = 1f;
        }

        if (isParrying)
        {
            parryWindowTimer -= dt;
            if (parryWindowTimer <= 0f)
            {
                isParrying = false;
            }
        }

        if (isOverdriveActive)
        {
            overdriveTimer -= dt;
            if (clockEnergy != null)
            {
                float ratio = Mathf.Clamp01(overdriveTimer / Mathf.Max(0.01f, overdriveDuration));
                clockEnergy.SetTicks(ratio * clockEnergy.MaxTicks);
            }
            if (overdriveTimer <= 0f)
            {
                EndOverdrive();
            }
        }

        if (isDashing)
        {
            dashTimer -= dt;
            dashGhostTimer -= dt;
            if (dashGhostTimer <= 0f)
            {
                dashGhostTimer = Mathf.Max(0.015f, dashGhostInterval);
                SpawnDashGhost();
            }
            if (dashTimer <= 0f)
            {
                EndDash(keepMomentum: true);
            }
        }

        if (isAttacking)
        {
            attackTimer -= dt;
            if (attackHitTimer > 0f) attackHitTimer -= dt;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                attackHitTimer = 0f;
            }
        }
    }

    private void HandleOverdrive()
    {
        if (isSitting || isOverdriveActive || Time.timeScale <= 0f || Keyboard.current == null) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal)) return;

        if (Keyboard.current.qKey.wasPressedThisFrame && clockEnergy != null && clockEnergy.IsFull)
        {
            isOverdriveActive = true;
            overdriveTimer = overdriveDuration;
            clockEnergy.SetOverdriveVisual(true);
            SFXManager.Play("sfx_overdrive_activate", 0.95f);
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowNotification("QUÁ TẢI THỜI GIAN", "+60% Sát thương · +35% Tốc độ đánh trong 12 giây");
            }
        }
    }

    private void EndOverdrive()
    {
        isOverdriveActive = false;
        overdriveTimer = 0f;
        if (clockEnergy != null)
        {
            clockEnergy.SetTicks(0f);
            clockEnergy.SetOverdriveVisual(false);
        }
    }

    private void HandleParry()
    {
        if (isSitting || isDashing || Time.timeScale <= 0f) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal)) return;
        if (isParrying || parryCooldownTimer > 0f) return;

        bool parryPressed =
            (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);

        if (!parryPressed) return;
        if (clockEnergy == null || !clockEnergy.CanSpend(parryEnergyCost)) return;

        isParrying = true;
        parryWindowTimer = parryWindowDuration;
        parryCooldownTimer = parryCooldown;
    }

    /// <summary>Được gọi bởi PlayerHealth.TakeDamage khi kẻ địch đánh trúng trong khung Parry.</summary>
    public bool TryConsumeParry(Vector2? sourcePosition)
    {
        if (!isParrying || clockEnergy == null || !clockEnergy.TrySpend(parryEnergyCost))
            return false;

        isParrying = false;
        parryWindowTimer = 0f;
        nextAttackParryEmpowered = true;

        if (playerHealth != null)
        {
            playerHealth.GrantInvulnerability(parryTimeFreezeDuration + 0.25f);
        }

        if (hitSparkVfxPrefab != null)
        {
            int dir = transform.localScale.x >= 0f ? 1 : -1;
            Vector3 p = sourcePosition.HasValue ? Vector3.Lerp(transform.position, sourcePosition.Value, 0.5f) : transform.position + Vector3.up * 1.8f;
            OneShotSpriteVFX vfx = Instantiate(hitSparkVfxPrefab, p, Quaternion.identity);
            vfx.Setup(dir, 0f);
        }

        SFXManager.Play("sfx_parry_clang", 1.0f);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification("PHẢN ĐÒN THỜI GIAN!", "Đóng băng 0.4s · Đòn chém tiếp theo gây 200% sát thương");
        }

        if (parryFreezeCoroutine != null) StopCoroutine(parryFreezeCoroutine);
        parryFreezeCoroutine = StartCoroutine(ParryTimeFreezeRoutine());
        return true;
    }

    private IEnumerator ParryTimeFreezeRoutine()
    {
        float prevScale = Time.timeScale;
        Time.timeScale = 0.08f;
        yield return new WaitForSecondsRealtime(parryTimeFreezeDuration);
        if (PauseMenuController.Instance == null || !PauseMenuController.Instance.IsPaused)
        {
            Time.timeScale = prevScale > 0f ? prevScale : 1f;
        }
        parryFreezeCoroutine = null;
    }

    private void HandleIronBar()
    {
        if (ironBarLayerMask == 0 || boxCol == null) return;
        if (playerHealth != null && playerHealth.IsDead) { isGrabbingBar = false; return; }

        if (!isGrabbingBar && barRegrabTimer <= 0f && Mathf.Abs(moveY) > 0.2f)
        {
            Collider2D bar = Physics2D.OverlapBox(boxCol.bounds.center, boxCol.bounds.size * 0.85f, 0f, ironBarLayerMask);
            if (bar != null)
            {
                isGrabbingBar = true;
                hasAirDash = true;
                hasDoubleJumpCharge = true;
                if (isDashing) EndDash(keepMomentum: false);
            }
        }

        if (isGrabbingBar)
        {
            Collider2D bar = Physics2D.OverlapBox(boxCol.bounds.center, boxCol.bounds.size * 0.95f, 0f, ironBarLayerMask);
            if (bar == null)
            {
                isGrabbingBar = false;
                return;
            }
            if (jumpBufferCounter > 0f)
            {
                isGrabbingBar = false;
                barRegrabTimer = 0.22f;
                rb.linearVelocity = new Vector2(moveX * moveSpeed, jumpForce * 0.92f);
                jumpBufferCounter = 0f;
            }
        }
    }

    private void HandleJump()
    {
        if (isDashing || isGrabbingBar) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal)) return;
        if (jumpBufferCounter <= 0f || jumpCooldownCounter > 0f) return;

        if (isClimbingLadder)
        {
            isClimbingLadder = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            jumpCooldownCounter = 0.1f;
            return;
        }

        // 1. Nhảy mặt đất (có Coyote Time)
        if (coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            jumpCooldownCounter = 0.1f;
            SFXManager.Play("sfx_player_jump", 0.78f, 0.06f);
            return;
        }

        // 2. Nhảy bật tường (Wall Jump — mở sau Boss 1)
        if (HasWallJumpUnlocked && (isWallSliding || wallCoyoteCounter > 0f))
        {
            int pushDir = -wallDir;
            if (pushDir == 0) pushDir = transform.localScale.x >= 0f ? -1 : 1;
            rb.linearVelocity = new Vector2(pushDir * wallJumpForce.x, wallJumpForce.y);
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * pushDir;
            transform.localScale = s;

            wallJumpLockTimer = wallJumpLockDuration;
            wallCoyoteCounter = 0f;
            isTouchingWall = false;
            isWallSliding = false;
            hasDoubleJumpCharge = true;
            hasAirDash = true;
            jumpBufferCounter = 0f;
            jumpCooldownCounter = 0.12f;
            SpawnDashBurstVfx();
            SFXManager.Play("sfx_player_wall_jump", 0.82f, 0.06f);
            return;
        }

        // 3. Nhảy đôi trên không (Double Jump — mở sau Boss 2)
        if (HasDoubleJumpUnlocked && hasDoubleJumpCharge)
        {
            hasDoubleJumpCharge = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * doubleJumpMultiplier);
            jumpBufferCounter = 0f;
            jumpCooldownCounter = 0.1f;
            SpawnDashBurstVfx();
            SFXManager.Play("sfx_player_double_jump", 0.86f, 0.05f);
        }
    }

    private void CheckGround()
    {
        if (jumpCooldownCounter > 0f)
        {
            isGrounded = false;
            return;
        }

        if (boxCol != null)
        {
            if (boxCol.GetContacts(groundContactFilter, contactBuffer) > 0)
            {
                isGrounded = true;
                if (!isDashing) hasAirDash = true;
                return;
            }

            if (rb.linearVelocity.y <= 0.1f)
            {
                Bounds b = boxCol.bounds;
                Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.04f);
                Vector2 boxSize = new Vector2(Mathf.Max(0.1f, b.size.x - 0.06f), 0.12f);
                isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer) != null;
                if (isGrounded && !isDashing) hasAirDash = true;
                return;
            }

            isGrounded = false;
            return;
        }

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
            if (isGrounded && !isDashing) hasAirDash = true;
        }
    }

    private void CheckWall()
    {
        if (!HasWallJumpUnlocked || isGrounded || isDashing || isGrabbingBar || isClimbingLadder || isSitting || wallJumpLockTimer > 0f || boxCol == null)
        {
            isTouchingWall = false;
            isWallSliding = false;
            return;
        }

        Bounds b = boxCol.bounds;
        Vector2 checkSize = new Vector2(0.28f, b.size.y * 0.72f);
        bool hitRight = HasClimbableWallAt(new Vector2(b.max.x + 0.14f, b.center.y), checkSize);
        bool hitLeft = HasClimbableWallAt(new Vector2(b.min.x - 0.14f, b.center.y), checkSize);

        if (hitRight && hitLeft)
        {
            isTouchingWall = true;
            if (moveX > 0.1f) wallDir = 1;
            else if (moveX < -0.1f) wallDir = -1;
            else if (wallDir == 0) wallDir = transform.localScale.x >= 0f ? 1 : -1;
            wallCoyoteCounter = wallCoyoteTime;
        }
        else if (hitRight) { isTouchingWall = true; wallDir = 1; wallCoyoteCounter = wallCoyoteTime; }
        else if (hitLeft) { isTouchingWall = true; wallDir = -1; wallCoyoteCounter = wallCoyoteTime; }
        else { isTouchingWall = false; }

        bool pressingTowardWall = (wallDir == 1 && moveX > 0.1f) || (wallDir == -1 && moveX < -0.1f);
        bool pressingAwayFromWall = (wallDir == 1 && moveX < -0.1f) || (wallDir == -1 && moveX > 0.1f);
        isWallSliding = isTouchingWall && !pressingAwayFromWall &&
            ((pressingTowardWall && rb.linearVelocity.y <= 5.0f) || rb.linearVelocity.y <= 0.15f);

        if (isWallSliding)
        {
            wallCoyoteCounter = wallCoyoteTime;
            // Sprite player_wall_cling.aseprite có tay & chân bám về phía bên phải khi localScale.x > 0
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * wallDir;
            transform.localScale = s;
        }
    }

    private bool HasClimbableWallAt(Vector2 center, Vector2 size)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, wallJumpableLayerMask);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i];
            if (col == null || col.isTrigger) continue;
            if (col.gameObject == gameObject || col.transform.IsChildOf(transform)) continue;
            if (col.usedByEffector || col.GetComponentInParent<PlatformEffector2D>() != null) continue;
            if (col.GetComponentInParent<EnemyHealth>() != null || col.GetComponentInParent<HealthSystem>() != null) continue;
            if (col.GetComponentInParent<HazardSpikes>() != null
                || col.GetComponentInParent<SpikeHazard>() != null
                || col.GetComponentInParent<AcidWaterHazard>() != null
                || col.GetComponentInParent<LavaHazard>() != null
                || col.GetComponentInParent<DamageZone>() != null
                || col.GetComponentInParent<SinkingBarrelPlatform>() != null)
            {
                continue;
            }
            return true;
        }
        return false;
    }

    public Collider2D[] GetFootOverlaps(float extraHeight = 0.1f)
    {
        if (boxCol != null)
        {
            Bounds b = boxCol.bounds;
            Vector2 boxCenter = new Vector2(b.center.x, b.min.y - extraHeight * 0.5f);
            Vector2 boxSize = new Vector2(b.size.x, 0.2f + extraHeight);
            return Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, groundLayer);
        }

        if (groundCheck != null)
        {
            return Physics2D.OverlapCircleAll(groundCheck.position, checkRadius + extraHeight, groundLayer);
        }

        return System.Array.Empty<Collider2D>();
    }

    private void ApplyHorizontalMovement()
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            isClimbingLadder = false;
            if (isDashing) EndDash(keepMomentum: false);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (playerHealth != null && playerHealth.IsKnockbackLocked)
        {
            isClimbingLadder = false;
            if (isDashing) EndDash(keepMomentum: false);
            attackRecoilTimer = 0f;
            return;
        }

        if (!isClimbingLadder && ladderZones.Count > 0 && Mathf.Abs(moveY) > 0.1f && !isDashing && !isGrabbingBar)
        {
            isClimbingLadder = true;
            hasAirDash = true;
            hasDoubleJumpCharge = true;
        }

        if (isClimbingLadder)
        {
            rb.linearVelocity = new Vector2(moveX * moveSpeed, moveY * ladderClimbSpeed);
            return;
        }

        if (isGrabbingBar)
        {
            rb.linearVelocity = new Vector2(moveX * barClimbSpeed * 0.6f, moveY * barClimbSpeed);
            return;
        }

        if (steamPushTimer > 0f)
        {
            rb.linearVelocity = new Vector2(steamPushVelocityX, rb.linearVelocity.y);
            return;
        }

        if (isDashing)
        {
            rb.linearVelocity = new Vector2(dashDir * dashSpeed, 0f);
            return;
        }

        if (wallJumpLockTimer > 0f)
        {
            return;
        }

        if (attackRecoilTimer > 0f)
        {
            float recoilFactor = Mathf.Clamp01(attackRecoilTimer / Mathf.Max(0.01f, attackHitRecoilDuration));
            rb.linearVelocity = new Vector2(attackRecoilDir * attackHitRecoilSpeed * recoilFactor, rb.linearVelocity.y);
            return;
        }

        float carryX = (isGrounded && activeConveyorSlab != null) ? conveyorCarryVelocityX : 0f;

        if ((isAttacking || isSitting || (playerHealth != null && playerHealth.IsChannelingHeal)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(carryX, rb.linearVelocity.y);
            return;
        }

        float effectiveMoveSpeed = timeSlowTimer > 0f ? moveSpeed * timeSlowMultiplier : moveSpeed;
        float targetSpeed = moveX * effectiveMoveSpeed + carryX;
        float accel = isGrounded ? groundAcceleration : airAcceleration;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, accel * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    private void ApplyCelesteGravity()
    {
        if (isDashing || isGrabbingBar || isClimbingLadder)
        {
            rb.gravityScale = 0f;
            return;
        }

        if (isWallSliding)
        {
            rb.gravityScale = baseGravityScale * 0.35f;
            if (rb.linearVelocity.y < -wallSlideSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
            }
            return;
        }

        if (!isGrounded && Mathf.Abs(rb.linearVelocity.y) < apexVelocityThreshold)
        {
            rb.gravityScale = baseGravityScale * apexGravityMultiplier;
        }
        else if (rb.linearVelocity.y < 0f)
        {
            rb.gravityScale = baseGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = baseGravityScale;
        }

        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }
    }

    private void FlipSprite()
    {
        if (isDashing || isAttacking || isWallSliding || wallJumpLockTimer > 0f || moveX == 0f) return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (moveX > 0f ? 1f : -1f);
        transform.localScale = scale;
    }

    private void UpdateAnimation()
    {
        if (anim != null)
        {
            float carryX = (isGrounded && activeConveyorSlab != null) ? conveyorCarryVelocityX : 0f;
            float animSpeed = Mathf.Abs(rb.linearVelocity.x - carryX);
            if (isGrounded && Mathf.Abs(moveX) < 0.01f && activeConveyorSlab != null)
            {
                animSpeed = 0f;
            }
            anim.SetFloat("Speed", animSpeed);
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetBool("IsAttacking", isAttacking);
            anim.SetBool("IsSitting", isSitting);
            if (hasParamIsDashing) anim.SetBool("IsDashing", isDashing);
            if (hasParamIsWallSliding) anim.SetBool("IsWallSliding", isWallSliding);

            // Âm thanh tiếp đất & bước chân chạy
            if (isGrounded && !wasGroundedLastFrame && rb.linearVelocity.y <= 0.5f)
            {
                SFXManager.Play("sfx_player_land", 0.65f, 0.08f);
            }
            wasGroundedLastFrame = isGrounded;

            if (isGrounded && !isDashing && !isSitting && !isAttacking && animSpeed > 2.5f)
            {
                footstepTimer -= Time.deltaTime;
                if (footstepTimer <= 0f)
                {
                    footstepTimer = 0.27f;
                    SFXManager.Play("sfx_player_footstep", 0.45f, 0.12f);
                }
            }
            else
            {
                footstepTimer = 0.05f;
            }
        }
    }

    public void SetSitting(bool sitting)
    {
        isSitting = sitting;
        if (sitting)
        {
            if (isDashing) EndDash(keepMomentum: false);
            moveX = 0f;
            isAttacking = false;
            attackHitTimer = 0f;
            attackRecoilTimer = 0f;
            attackBufferCounter = 0f;
            if (rb != null) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        if (anim != null) anim.SetBool("IsSitting", isSitting);
    }

    private void CacheDashAnimatorParams()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "IsDashing" && p.type == AnimatorControllerParameterType.Bool) hasParamIsDashing = true;
            else if (p.name == "Dash" && p.type == AnimatorControllerParameterType.Trigger) hasParamDash = true;
            else if (p.name == "IsWallSliding" && p.type == AnimatorControllerParameterType.Bool) hasParamIsWallSliding = true;
        }
    }

    private void HandleDash()
    {
        if (isSitting || Time.timeScale <= 0f) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal || playerHealth.IsKnockbackLocked))
        {
            if (isDashing) EndDash(keepMomentum: false);
            return;
        }
        if (isDashing || dashCooldownCounter > 0f) return;

        bool dashPressed = Keyboard.current != null && (Keyboard.current.leftShiftKey.wasPressedThisFrame || Keyboard.current.kKey.wasPressedThisFrame);
        if (!dashPressed) return;
        if (!isGrounded && (!allowAirDash || !hasAirDash)) return;

        StartDash();
    }

    private void StartDash()
    {
        if (!isGrounded) hasAirDash = false;
        isGrabbingBar = false;
        isAttacking = false;
        attackHitTimer = 0f;
        attackRecoilTimer = 0f;

        dashDir = moveX != 0f ? (moveX > 0f ? 1 : -1) : (transform.localScale.x >= 0f ? 1 : -1);
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dashDir;
        transform.localScale = s;

        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownCounter = dashCooldown;
        dashGhostTimer = Mathf.Max(0.015f, dashGhostInterval);

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(dashDir * dashSpeed, 0f);

        bool ghostCloakTriggered = SlumWorldState.IsGhostCloakActive && ghostCloakTimer <= 0f;
        currentDashHasGhostCloak = ghostCloakTriggered;
        bool grantIframe = dashGrantsInvulnerability || ghostCloakTriggered;
        if (grantIframe && playerHealth != null)
        {
            playerHealth.GrantInvulnerability(dashDuration + 0.06f);
            if (ghostCloakTriggered) ghostCloakTimer = ghostCloakCooldown;

            // Cho phép Dash xuyên qua thân quái/Boss khi có Khăn Choàng Bóng Ma (hoặc Dash i-frame)
            int enemyLayerIdx = LayerMask.NameToLayer("Enemy");
            if (enemyLayerIdx >= 0 && enemyLayerIdx != gameObject.layer)
            {
                dashIgnoredEnemyLayer = enemyLayerIdx;
                Physics2D.IgnoreLayerCollision(gameObject.layer, dashIgnoredEnemyLayer, true);
            }
        }

        if (anim != null)
        {
            if (hasParamIsDashing) anim.SetBool("IsDashing", true);
            if (hasParamDash) { anim.ResetTrigger("Dash"); anim.SetTrigger("Dash"); }
        }

        SpawnDashBurstVfx();
        SpawnDashGhost();
        SFXManager.Play("sfx_player_dash", 0.85f, 0.06f);
    }

    private void EndDash(bool keepMomentum)
    {
        isDashing = false;
        currentDashHasGhostCloak = false;
        dashTimer = 0f;
        RestoreDashEnemyCollision();
        if (rb != null)
        {
            rb.gravityScale = baseGravityScale;
            rb.linearVelocity = keepMomentum
                ? new Vector2(rb.linearVelocity.x * 0.45f, 0f)
                : new Vector2(0f, rb.linearVelocity.y);
        }
        if (anim != null && hasParamIsDashing) anim.SetBool("IsDashing", false);
    }

    private void RestoreDashEnemyCollision()
    {
        if (dashIgnoredEnemyLayer >= 0)
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, dashIgnoredEnemyLayer, false);
            dashIgnoredEnemyLayer = -1;
        }
    }

    private void SpawnDashBurstVfx()
    {
        if (dashBurstVfxPrefab == null) return;
        float footY = boxCol != null ? boxCol.bounds.min.y : transform.position.y + 0.25f;
        OneShotSpriteVFX vfx = Instantiate(dashBurstVfxPrefab, new Vector3(transform.position.x, footY, 0f), Quaternion.identity);
        vfx.Setup(dashDir);
    }

    private void SpawnDashGhost()
    {
        if (spriteRenderer == null) return;
        Color startCol = currentDashHasGhostCloak
            ? new Color(0.72f, 0.38f, 1f, 0.88f)
            : (isOverdriveActive ? new Color(1f, 0.85f, 0.3f, 0.8f) : dashGhostStartColor);
        Color endCol = currentDashHasGhostCloak
            ? new Color(0.28f, 0.12f, 0.52f, 0f)
            : dashGhostEndColor;
        DashAfterImageGhost.Spawn(spriteRenderer, dashGhostMaterial, startCol, endCol, dashGhostLifetime);
    }

    private void HandleAttack()
    {
        if (isDashing || isSitting || Time.timeScale <= 0f) return;
        if (playerHealth != null && (playerHealth.IsDead || playerHealth.IsChannelingHeal))
        {
            attackHitTimer = 0f;
            attackBufferCounter = 0f;
            return;
        }

        if (isAttacking && attackHitTimer > 0f)
        {
            ScanActiveMeleeHitbox();
        }

        bool keyAttack = Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
        bool mouseAttack = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (keyAttack || mouseAttack)
        {
            attackBufferCounter = attackBufferTime;
        }

        if (attackCooldownCounter > 0f || attackBufferCounter <= 0f) return;

        float effectiveCooldown = isOverdriveActive ? attackCooldown * overdriveCooldownMultiplier : attackCooldown;

        attackBufferCounter = 0f;
        isAttacking = true;
        attackTimer = Mathf.Min(attackDuration, effectiveCooldown);
        attackCooldownCounter = effectiveCooldown;
        attackHitTimer = Mathf.Min(attackHitActiveDuration, attackTimer);

        bool holdingUp = moveY > 0.5f;
        bool holdingDownAir = !isGrounded && moveY < -0.5f;
        currentAttackDir = holdingDownAir ? AttackDirection.Down : (holdingUp ? AttackDirection.Up : AttackDirection.Normal);

        currentSwingGainedEnergy = false;
        currentSwingAppliedRecoil = false;
        currentSwingPogoed = false;
        currentSwingHitDamageables.Clear();
        currentSwingHitWalls.Clear();

        if (anim != null)
        {
            anim.ResetTrigger("Attack");
            anim.ResetTrigger("UpAttack");
            anim.SetTrigger(currentAttackDir == AttackDirection.Up ? "UpAttack" : "Attack");
        }

        SpawnSwordSlashVfx(currentAttackDir);
        SFXManager.Play("sfx_sword_slash", 0.80f, 0.08f);
        ScanActiveMeleeHitbox();
    }

    private void SpawnSwordSlashVfx(AttackDirection dir)
    {
        if (swordSlashVfxPrefab == null) return;
        int facingDir = transform.localScale.x >= 0f ? 1 : -1;
        float rangeScale = SlumWorldState.IsMinuteHandJointActive ? 1.4f : 1.0f;
        Vector3 offset = dir == AttackDirection.Up
            ? new Vector3(facingDir * upSlashOffset.x, upSlashOffset.y * (1f + (rangeScale - 1f) * 0.45f), 0f)
            : (dir == AttackDirection.Down
                ? new Vector3(0f, -0.4f * rangeScale, 0f)
                : new Vector3(facingDir * swordSlashOffset.x * rangeScale, swordSlashOffset.y, 0f));
        float rotZ = dir == AttackDirection.Up ? facingDir * 72f : (dir == AttackDirection.Down ? -facingDir * 85f : 0f);

        OneShotSpriteVFX vfx = Instantiate(swordSlashVfxPrefab, transform.position + offset, Quaternion.identity);
        vfx.Setup(facingDir, rotZ, transform, offset);
        if (rangeScale > 1.01f)
        {
            Vector3 vs = vfx.transform.localScale;
            vfx.transform.localScale = new Vector3(vs.x * rangeScale, vs.y * 1.18f, vs.z);
        }
    }

    private void SpawnHitSparkVfx(Vector2 hitPoint, int facingDir, bool isUpAttack)
    {
        if (hitSparkVfxPrefab == null) return;
        float rotZ = isUpAttack ? facingDir * 68f : Random.Range(-10f, 10f);
        OneShotSpriteVFX vfx = Instantiate(hitSparkVfxPrefab, new Vector3(hitPoint.x, hitPoint.y, 0f), Quaternion.identity);
        vfx.Setup(facingDir, rotZ);
    }

    private Vector2 GetNormalAttackOrigin(float facing, float rangeScale)
    {
        return (Vector2)transform.position + new Vector2(facing * (attackRange * rangeScale * 0.52f), 2.1f);
    }

    private void ScanActiveMeleeHitbox()
    {
        float facing = transform.localScale.x >= 0f ? 1f : -1f;
        float rangeScale = SlumWorldState.IsMinuteHandJointActive ? 1.4f : 1.0f;

        Vector2 origin;
        Vector2 boxSize;
        if (currentAttackDir == AttackDirection.Up)
        {
            origin = (Vector2)transform.position + new Vector2(facing * upAttackOffset.x, upAttackOffset.y);
            boxSize = new Vector2(upAttackBoxSize.x * rangeScale, upAttackBoxSize.y * rangeScale);
        }
        else if (currentAttackDir == AttackDirection.Down)
        {
            origin = (Vector2)transform.position + downAttackOffset;
            boxSize = new Vector2(downAttackBoxSize.x * rangeScale, downAttackBoxSize.y * rangeScale);
        }
        else
        {
            origin = GetNormalAttackOrigin(facing, rangeScale);
            boxSize = new Vector2(attackBoxSize.x * rangeScale, attackBoxSize.y);
        }

        float dmgFloat = SlumWorldState.GetBaseDamageForLevel(SlumWorldState.PlayerLevel);
        if (isOverdriveActive) dmgFloat *= overdriveDamageMultiplier;
        if (nextAttackParryEmpowered) dmgFloat *= parryDamageMultiplier;
        if (relicSystem != null) dmgFloat *= relicSystem.DamageDealtMultiplier;
        int meleeDamage = Mathf.Max(1, Mathf.RoundToInt(dmgFloat));

        bool hitAnyEnemyThisFrame = false;
        bool hitAnyTargetThisFrame = false;

        Collider2D[] hits = Physics2D.OverlapBoxAll(origin, boxSize, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit.transform.IsChildOf(transform) || hit.gameObject == gameObject) continue;

            DestructibleWall wall = hit.GetComponent<DestructibleWall>();
            if (wall != null)
            {
                if (currentSwingHitWalls.Add(wall))
                {
                    wall.TakeHit(1, transform.position);
                    hitAnyTargetThisFrame = true;
                    SpawnHitSparkVfx(hit.ClosestPoint(origin), facing >= 0f ? 1 : -1, currentAttackDir == AttackDirection.Up);
                }
                continue;
            }

            // Pogo trên gai chông khi chém xuống
            if (currentAttackDir == AttackDirection.Down && !currentSwingPogoed && (hit.GetComponent<HazardSpikes>() != null || hit.GetComponent<SpikeHazard>() != null))
            {
                TriggerPogoBounce();
                SpawnHitSparkVfx(hit.ClosestPoint(origin), facing >= 0f ? 1 : -1, false);
                continue;
            }

            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable == null) damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable != null && currentSwingHitDamageables.Add(damageable))
            {
                if (damageable.TakeDamage(meleeDamage, transform.position))
                {
                    hitAnyTargetThisFrame = true;
                    hitAnyEnemyThisFrame = true;
                    nextAttackParryEmpowered = false;
                    relicSystem?.NotifyDealtDamage(hit.gameObject);
                    SpawnHitSparkVfx(hit.ClosestPoint(origin), facing >= 0f ? 1 : -1, currentAttackDir == AttackDirection.Up);
                }
            }
        }

        if (hitAnyEnemyThisFrame && currentAttackDir == AttackDirection.Down && !currentSwingPogoed)
        {
            TriggerPogoBounce();
        }

        if (hitAnyTargetThisFrame && !currentSwingAppliedRecoil && currentAttackDir == AttackDirection.Normal &&
            attackHitRecoilSpeed > 0f && attackHitRecoilDuration > 0f)
        {
            currentSwingAppliedRecoil = true;
            attackRecoilDir = -facing;
            attackRecoilTimer = attackHitRecoilDuration;
            if (rb != null) rb.linearVelocity = new Vector2(attackRecoilDir * attackHitRecoilSpeed, rb.linearVelocity.y);
        }

        if (hitAnyEnemyThisFrame && !currentSwingGainedEnergy && clockEnergy != null && !isOverdriveActive)
        {
            currentSwingGainedEnergy = true;
            clockEnergy.GainFromMeleeHit();
            SFXManager.Play("sfx_sword_hit", 0.88f, 0.07f);
            SFXManager.Play("sfx_clock_tick", 0.50f, 0.04f);
        }
        else if (hitAnyEnemyThisFrame)
        {
            SFXManager.Play("sfx_sword_hit", 0.92f, 0.07f);
        }
    }

    private void TriggerPogoBounce()
    {
        currentSwingPogoed = true;
        hasAirDash = true;
        hasDoubleJumpCharge = true;
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, pogoBounceVelocity);
        }
    }

    private void OnDisable()
    {
        RestoreDashEnemyCollision();
        isClimbingLadder = false;
        ladderZones.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        LadderClimbZone zone = other.GetComponent<LadderClimbZone>();
        if (zone != null) ladderZones.Add(zone);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        LadderClimbZone zone = other.GetComponent<LadderClimbZone>();
        if (zone != null && ladderZones.Remove(zone) && ladderZones.Count == 0)
        {
            isClimbingLadder = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        float facing = transform.localScale.x >= 0f ? 1f : -1f;
        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.85f);
        Vector2 normalOrigin = GetNormalAttackOrigin(facing, 1f);
        Gizmos.DrawWireCube(new Vector3(normalOrigin.x, normalOrigin.y, 0f), new Vector3(attackBoxSize.x, attackBoxSize.y, 0.1f));

        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.9f);
        Vector3 upOrigin = transform.position + new Vector3(facing * upAttackOffset.x, upAttackOffset.y, 0f);
        Gizmos.DrawWireCube(upOrigin, new Vector3(upAttackBoxSize.x, upAttackBoxSize.y, 0.1f));
    }
}
