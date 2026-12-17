using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// AI Boss Khu Ổ Chuột — Golem Phế Thải (JunkGoliath) theo GDD Phần 5:
/// - Máu: 400 HP | Sát thương: 1 tim | Phần thưởng: 150 Mảnh Thời Gian, mở khóa Lv.7, Mảnh Kí Ức Thời Gian & Nhảy Bám Tường.
/// - 3 chiêu thức chuẩn GDD:
///   1. Đập tay xuống đất tạo sóng xung kích 2 hướng + đá trên trần rơi xuống.
///   2. Gạt tay về phía trước để tấn công cận chiến tầm rộng.
///   3. Nhảy cao rồi lao thẳng xuống vị trí người chơi kèm sóng chấn động.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class JunkGoliathBossAI : MonoBehaviour
{
    private enum BossMove
    {
        GroundSlam,
        ArmSweep,
        JumpSlam,
        RetreatJump
    }

    [Header("Liên kết Đấu Trường")]
    [SerializeField] private BossArenaController arenaController;
    [SerializeField] private float arenaMinX = 226f;
    [SerializeField] private float arenaMaxX = 297f;
    [SerializeField] private float arenaFloorY = 2.0f;
    [SerializeField] private float arenaCeilingRockY = 29.8f;

    [Header("Di chuyển & Nhịp ra đòn")]
    [SerializeField] private bool defaultSpriteFacesRight = true;
    [SerializeField] private LayerMask groundLayer = 1 << 8;
    [SerializeField] private float decisionCooldown = 2.10f;
    [SerializeField] private float enragedDecisionCooldown = 1.55f;
    [SerializeField] private float meleePreferredDistance = 9.0f;

    [Header("Chiêu 1: Đập đất (Sóng xung kích + Gạch rơi ngẫu nhiên)")]
    [SerializeField] private GolemShockwave shockwavePrefab;
    [SerializeField] private GolemFallingRock fallingRockPrefab;
    [SerializeField] private float slamWindupTime = 0.60f;
    [SerializeField] private float slamRecoveryTime = 1.05f;
    [SerializeField] private float slamShockwaveSpeed = 16f;
    [SerializeField] private int fallingRockCount = 5;
    [SerializeField] private float minRockSpacing = 4.2f;
    [SerializeField] private float rockMinWarningTime = 0.65f;
    [SerializeField] private float rockMaxWarningTime = 1.15f;
    [SerializeField] private Vector2 slamHitboxSize = new Vector2(10.5f, 3.6f);

    [Header("Chiêu 2: Gạt tay về phía trước")]
    [SerializeField] private float sweepWindupTime = 0.52f;
    [SerializeField] private float sweepActiveDuration = 0.18f;
    [SerializeField] private float sweepRecoveryTime = 0.85f;
    [SerializeField] private float sweepLungeSpeed = 11f;
    [SerializeField] private Vector2 sweepHitboxOffset = new Vector2(5.2f, 3.2f);
    [SerializeField] private Vector2 sweepHitboxSize = new Vector2(7.0f, 4.8f);

    [Header("Chiêu 3: Nhảy cao rồi lao xuống người chơi")]
    [SerializeField] private float jumpTelegraphTime = 0.42f;
    [SerializeField] private float jumpArcHeight = 16.0f;
    [SerializeField] private float jumpRiseDuration = 0.55f;
    [Tooltip("Thời gian Boss lơ lửng trên không trước khi lao xuống (giây).")]
    [SerializeField] private float jumpHangDuration = 0.68f;
    [SerializeField] private float jumpSlamSpeed = 38f;
    [SerializeField] private float jumpRecoveryTime = 1.10f;
    [SerializeField] private float jumpImpactRadius = 5.4f;

    [Header("Chống ép góc: Tự nhảy ra xa khi dồn Player vào tường")]
    [Tooltip("Khoảng cách từ tường trái/phải tính là vùng góc tường.")]
    [SerializeField] private float wallCornerMargin = 9.0f;
    [Tooltip("Nếu Boss áp sát Player trong khoảng này khi Player ở sát tường -> Boss tự nhảy ra xa.")]
    [SerializeField] private float cornerBossProximity = 14.0f;
    [SerializeField] private float retreatJumpDistance = 24.0f;
    [SerializeField] private float retreatArcHeight = 11.5f;
    [SerializeField] private float retreatJumpDuration = 0.65f;
    [SerializeField] private float retreatRecoveryTime = 0.60f;
    [SerializeField] private float retreatCooldown = 2.6f;

    [Header("Âm thanh (Tùy chọn)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip slamSfx;
    [SerializeField] private AudioClip sweepSfx;
    [SerializeField] private AudioClip jumpSfx;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private EnemyHealth health;
    private Animator anim;
    private Transform playerTarget;

    private int facingDir = -1; // Quay mặt về phía cửa vào bên trái khi mới xuất hiện
    private bool isActing;
    private float decisionTimer;
    private float retreatCooldownTimer;
    private BossMove lastMove = BossMove.ArmSweep;
    private int sameMoveStreak;
    private Coroutine activeMoveCoroutine;
    private float defaultGravityScale = 5.0f;

    private bool hasParamSpeed;
    private bool hasParamAttack;
    private bool hasParamJump;

    private bool IsEnraged => health != null && health.CurrentHp <= health.MaxHp * 0.5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (slamSfx == null) slamSfx = SFXManager.GetClip("sfx_boss_slam");
        if (sweepSfx == null) sweepSfx = SFXManager.GetClip("sfx_boss_cleave");
        if (jumpSfx == null) jumpSfx = SFXManager.GetClip("sfx_boss_jump");
        if (rb != null) defaultGravityScale = rb.gravityScale;

        CacheAnimatorParams();
        ApplyFacingVisual();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDied += HandleDied;
            health.OnRespawned += HandleRespawned;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDied -= HandleDied;
            health.OnRespawned -= HandleRespawned;
        }
        StopActiveMove();
    }

    private void Start()
    {
        FindPlayer();
        if (arenaController == null)
        {
            arenaController = FindAnyObjectByType<BossArenaController>();
        }
        decisionTimer = 1.0f;
    }

    private void Update()
    {
        if (health.IsDead) return;
        if (playerTarget == null) FindPlayer();

        bool encounterActive = arenaController == null || arenaController.IsEncounterActive;
        if (!encounterActive)
        {
            if (hasParamSpeed && anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        if (decisionTimer > 0f && !isActing)
        {
            decisionTimer -= Time.deltaTime;
        }
        if (retreatCooldownTimer > 0f)
        {
            retreatCooldownTimer -= Time.deltaTime;
        }

        if (hasParamSpeed && anim != null)
        {
            anim.SetFloat("Speed", isActing ? 0f : Mathf.Abs(rb.linearVelocity.x));
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead) return;

        bool encounterActive = arenaController == null || arenaController.IsEncounterActive;
        if (!encounterActive)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (isActing) return;

        if (playerTarget == null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float dx = playerTarget.position.x - transform.position.x;
        float absDx = Mathf.Abs(dx);
        FacePlayer();

        // Ưu tiên chống ép góc: nếu Boss đã dồn Player sát tường trái/phải thì tự động nhảy ra xa
        if (retreatCooldownTimer <= 0f && IsPlayerCorneredByBoss(out _))
        {
            StartBossMove(BossMove.RetreatJump);
            return;
        }

        if (decisionTimer <= 0f)
        {
            BossMove nextMove = ChooseNextMove(absDx);
            StartBossMove(nextMove);
            return;
        }

        // Di chuyển chậm nặng nề tiến lại gần Player trong lúc chờ ra chiêu
        EnemyStatsSO stats = health.Stats;
        float walkSpeed = stats != null ? (IsEnraged ? stats.chaseSpeed : stats.moveSpeed) : 4.2f;
        if (absDx > 5.2f)
        {
            float nextX = transform.position.x + facingDir * walkSpeed * Time.fixedDeltaTime;
            if (nextX > arenaMinX + 2f && nextX < arenaMaxX - 2f)
            {
                rb.linearVelocity = new Vector2(facingDir * walkSpeed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private bool IsPlayerCorneredByBoss(out int awayFromWallDir)
    {
        awayFromWallDir = 0;
        if (playerTarget == null) return false;

        float playerX = playerTarget.position.x;
        float bossX = transform.position.x;

        // Player bị ép sát tường bên trái và Boss đang đứng áp sát chặn phía bên phải (hoặc sát ngay tường trái)
        bool nearLeftWall = playerX <= arenaMinX + wallCornerMargin;
        if (nearLeftWall && bossX <= arenaMinX + wallCornerMargin + cornerBossProximity && Mathf.Abs(bossX - playerX) <= cornerBossProximity)
        {
            awayFromWallDir = 1; // Nhảy ra xa về bên phải
            return true;
        }

        // Player bị ép sát tường bên phải và Boss đang đứng áp sát chặn phía bên trái (hoặc sát ngay tường phải)
        bool nearRightWall = playerX >= arenaMaxX - wallCornerMargin;
        if (nearRightWall && bossX >= arenaMaxX - wallCornerMargin - cornerBossProximity && Mathf.Abs(bossX - playerX) <= cornerBossProximity)
        {
            awayFromWallDir = -1; // Nhảy ra xa về bên trái
            return true;
        }

        return false;
    }

    private BossMove ChooseNextMove(float distToPlayer)
    {
        if (retreatCooldownTimer <= 0f && IsPlayerCorneredByBoss(out _))
        {
            return BossMove.RetreatJump;
        }

        BossMove candidate;
        float r = Random.value;

        if (distToPlayer <= meleePreferredDistance)
        {
            // Ở gần: ưu tiên Gạt tay (50%), Đập đất (35%), Nhảy dậm (15%)
            if (r < 0.50f) candidate = BossMove.ArmSweep;
            else if (r < 0.85f) candidate = BossMove.GroundSlam;
            else candidate = BossMove.JumpSlam;
        }
        else
        {
            // Ở xa: ưu tiên Nhảy lao xuống (50%) hoặc Đập đất tạo sóng xung kích + đá rơi (40%)
            if (r < 0.50f) candidate = BossMove.JumpSlam;
            else if (r < 0.90f) candidate = BossMove.GroundSlam;
            else candidate = BossMove.ArmSweep;
        }

        // Tránh spam 1 chiêu quá 2 lần liên tiếp
        if (candidate == lastMove && sameMoveStreak >= 2)
        {
            candidate = (BossMove)(((int)candidate + 1) % 3);
        }

        if (candidate == lastMove) sameMoveStreak++;
        else { lastMove = candidate; sameMoveStreak = 1; }

        return candidate;
    }

    private void StartBossMove(BossMove move)
    {
        StopActiveMove();
        isActing = true;
        if (health != null) health.HasSuperArmor = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        switch (move)
        {
            case BossMove.GroundSlam:
                activeMoveCoroutine = StartCoroutine(GroundSlamRoutine());
                break;
            case BossMove.ArmSweep:
                activeMoveCoroutine = StartCoroutine(ArmSweepRoutine());
                break;
            case BossMove.JumpSlam:
                activeMoveCoroutine = StartCoroutine(JumpSlamRoutine());
                break;
            case BossMove.RetreatJump:
                activeMoveCoroutine = StartCoroutine(RetreatJumpRoutine());
                break;
        }
    }

    /// <summary>
    /// Chiêu 1: Đập tay xuống đất tạo sóng xung kích 2 hướng, đồng thời đá trên đầu rơi xuống.
    /// </summary>
    private IEnumerator GroundSlamRoutine()
    {
        FacePlayer();
        if (hasParamAttack && anim != null) anim.SetTrigger("Attack");

        yield return new WaitForSeconds(slamWindupTime);
        if (health.IsDead) yield break;

        PlaySfx(slamSfx);

        // Sát thương trực tiếp quanh điểm đập
        Vector2 slamCenter = new Vector2(transform.position.x, arenaFloorY + slamHitboxSize.y * 0.5f);
        DamagePlayerInBox(slamCenter, slamHitboxSize);

        // Sóng xung kích lan ra cả 2 phía
        SpawnShockwave(-1, slamShockwaveSpeed, 2.5f);
        SpawnShockwave(1, slamShockwaveSpeed, 2.5f);

        // Đá rơi từ trần đấu trường
        SpawnFallingRocks(IsEnraged ? fallingRockCount + 2 : fallingRockCount);

        yield return new WaitForSeconds(slamRecoveryTime);
        FinishMove();
    }

    /// <summary>
    /// Chiêu 2: Gạt tay về phía trước để tấn công cận chiến tầm rộng.
    /// </summary>
    private IEnumerator ArmSweepRoutine()
    {
        FacePlayer();
        if (hasParamAttack && anim != null) anim.SetTrigger("Attack");

        yield return new WaitForSeconds(sweepWindupTime);
        if (health.IsDead) yield break;

        PlaySfx(sweepSfx);
        rb.linearVelocity = new Vector2(facingDir * sweepLungeSpeed, rb.linearVelocity.y);

        bool hitPlayer = false;
        float elapsed = 0f;
        while (elapsed < sweepActiveDuration)
        {
            if (health.IsDead) yield break;
            if (!hitPlayer)
            {
                Vector2 boxCenter = GetBodyCenter() + new Vector2(facingDir * sweepHitboxOffset.x, 0f);
                hitPlayer = DamagePlayerInBox(boxCenter, sweepHitboxSize);
            }
            elapsed += Time.deltaTime;
            rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocity.x, 0f, 34f * Time.deltaTime), rb.linearVelocity.y);
            yield return null;
        }

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        yield return new WaitForSeconds(sweepRecoveryTime);
        FinishMove();
    }

    /// <summary>
    /// Chiêu 3: Nhảy lên cao rồi lao mạnh xuống vị trí người chơi.
    /// </summary>
    private IEnumerator JumpSlamRoutine()
    {
        FacePlayer();
        yield return new WaitForSeconds(jumpTelegraphTime);
        if (health.IsDead) yield break;

        PlaySfx(jumpSfx);
        if (hasParamJump && anim != null) anim.SetTrigger("Jump");

        float startX = transform.position.x;
        float startY = transform.position.y;
        float targetX = playerTarget != null
            ? Mathf.Clamp(playerTarget.position.x, arenaMinX + 4.5f, arenaMaxX - 4.5f)
            : startX;
        float apexY = startY + jumpArcHeight;

        // Tạm chuyển sang Kinematic trong pha bay vòng cung để đảm bảo không vướng kẹt
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        // Pha nhảy vọt lên đỉnh (bám nhẹ theo X của Player ở 35% đầu, sau đó khóa mục tiêu để Player có thể né)
        float elapsed = 0f;
        while (elapsed < jumpRiseDuration)
        {
            if (health.IsDead) { RestoreGravity(); yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpRiseDuration);
            if (t < 0.35f && playerTarget != null)
            {
                targetX = Mathf.Clamp(playerTarget.position.x, arenaMinX + 4.5f, arenaMaxX - 4.5f);
            }
            float easeOutY = 1f - (1f - t) * (1f - t);
            float x = Mathf.Lerp(startX, targetX, t);
            float y = Mathf.Lerp(startY, apexY, easeOutY);
            rb.MovePosition(new Vector2(x, y));
            yield return null;
        }

        // Pha lơ lửng lâu hơn trên không (nhấp nhô nhẹ báo hiệu sắp lao xuống)
        float hangElapsed = 0f;
        while (hangElapsed < jumpHangDuration)
        {
            if (health.IsDead) { RestoreGravity(); yield break; }
            hangElapsed += Time.deltaTime;
            float hoverOffset = Mathf.Sin(hangElapsed * 20f) * 0.28f;
            rb.MovePosition(new Vector2(targetX, apexY + hoverOffset));
            yield return null;
        }
        if (health.IsDead) { RestoreGravity(); yield break; }

        // Pha lao thẳng xuống mặt sàn cực nhanh
        while (transform.position.y > startY + 0.15f)
        {
            if (health.IsDead) { RestoreGravity(); yield break; }
            float nextY = Mathf.MoveTowards(transform.position.y, startY, jumpSlamSpeed * Time.fixedDeltaTime);
            rb.MovePosition(new Vector2(targetX, nextY));
            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(new Vector2(targetX, startY));
        RestoreGravity();

        // Va chạm tiếp đất: sát thương AoE + 2 sóng xung kích ngắn
        PlaySfx(slamSfx);
        DamagePlayerInCircle(new Vector2(transform.position.x, arenaFloorY + 2.0f), jumpImpactRadius);
        SpawnShockwave(-1, slamShockwaveSpeed * 0.9f, 1.25f);
        SpawnShockwave(1, slamShockwaveSpeed * 0.9f, 1.25f);

        yield return new WaitForSeconds(jumpRecoveryTime);
        FinishMove();
    }

    /// <summary>
    /// Cơ chế chống ép góc: Khi Boss dồn Player vào sát tường, Boss tự bật nhảy vòng cung ra xa về phía thoáng.
    /// </summary>
    private IEnumerator RetreatJumpRoutine()
    {
        retreatCooldownTimer = retreatCooldown;

        int awayDir;
        if (!IsPlayerCorneredByBoss(out awayDir))
        {
            float arenaMidX = (arenaMinX + arenaMaxX) * 0.5f;
            awayDir = transform.position.x < arenaMidX ? 1 : -1;
        }

        facingDir = awayDir;
        ApplyFacingVisual();

        yield return new WaitForSeconds(0.16f);
        if (health.IsDead) yield break;

        PlaySfx(jumpSfx);
        if (hasParamJump && anim != null) anim.SetTrigger("Jump");

        float startX = transform.position.x;
        float startY = transform.position.y;
        float targetX = Mathf.Clamp(
            startX + awayDir * retreatJumpDistance,
            arenaMinX + 10f,
            arenaMaxX - 10f);

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        float elapsed = 0f;
        while (elapsed < retreatJumpDuration)
        {
            if (health.IsDead) { RestoreGravity(); yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / retreatJumpDuration);
            float x = Mathf.Lerp(startX, targetX, t);
            float arc = 4f * t * (1f - t) * retreatArcHeight;
            rb.MovePosition(new Vector2(x, startY + arc));
            yield return null;
        }

        rb.MovePosition(new Vector2(targetX, startY));
        RestoreGravity();
        FacePlayer();

        yield return new WaitForSeconds(retreatRecoveryTime);
        FinishMove();
    }

    private void SpawnShockwave(int dir, float speed, float life)
    {
        if (shockwavePrefab == null) return;
        Vector3 spawnPos = new Vector3(transform.position.x + dir * 3.0f, arenaFloorY - 3.9f, 0f);
        GolemShockwave sw = Instantiate(shockwavePrefab, spawnPos, Quaternion.identity);
        float hearts = health.Stats != null ? health.Stats.attackHeartDamage : 1f;
        sw.Initialize(dir, speed, life, hearts);
    }

    private void SpawnFallingRocks(int count)
    {
        if (fallingRockPrefab == null || count <= 0) return;

        float hearts = health.Stats != null ? health.Stats.attackHeartDamage : 1f;
        float minX = arenaMinX + 4.5f;
        float maxX = arenaMaxX - 4.5f;
        List<float> chosenXs = new List<float>(count);

        for (int i = 0; i < count; i++)
        {
            // Chọn vị trí rơi hoàn toàn ngẫu nhiên trong đấu trường, tránh chồng khít lên nhau
            float rockX = Random.Range(minX, maxX);
            for (int attempt = 0; attempt < 12; attempt++)
            {
                float candidate = Random.Range(minX, maxX);
                bool tooClose = false;
                for (int j = 0; j < chosenXs.Count; j++)
                {
                    if (Mathf.Abs(candidate - chosenXs[j]) < minRockSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (!tooClose)
                {
                    rockX = candidate;
                    break;
                }
            }
            chosenXs.Add(rockX);

            float delay = Random.Range(rockMinWarningTime, rockMaxWarningTime);
            Vector3 pos = new Vector3(rockX, arenaCeilingRockY, 0f);
            GolemFallingRock rock = Instantiate(fallingRockPrefab, pos, Quaternion.identity);
            rock.Initialize(delay, hearts, arenaFloorY);
        }
    }

    private bool DamagePlayerInBox(Vector2 center, Vector2 size)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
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

    private bool DamagePlayerInCircle(Vector2 center, float radius)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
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

    private Vector2 GetBodyCenter()
    {
        return bodyCollider != null
            ? (Vector2)bodyCollider.bounds.center
            : (Vector2)transform.position + new Vector2(0f, 3.8f);
    }

    private void FinishMove()
    {
        isActing = false;
        if (health != null) health.HasSuperArmor = false;
        activeMoveCoroutine = null;
        decisionTimer = IsEnraged ? enragedDecisionCooldown : decisionCooldown;
    }

    private void FacePlayer()
    {
        if (playerTarget == null) return;
        float dx = playerTarget.position.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.3f)
        {
            facingDir = dx >= 0f ? 1 : -1;
            ApplyFacingVisual();
        }
    }

    private void ApplyFacingVisual()
    {
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        bool shouldBePositive = defaultSpriteFacesRight ? (facingDir >= 0) : (facingDir < 0);
        s.x = shouldBePositive ? absX : -absX;
        transform.localScale = s;
    }

    private void RestoreGravity()
    {
        if (rb != null)
        {
            rb.gravityScale = defaultGravityScale;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void HandleDied()
    {
        StopActiveMove();
    }

    private void HandleRespawned()
    {
        StopActiveMove();
        facingDir = -1;
        ApplyFacingVisual();
        decisionTimer = 1.0f;
        retreatCooldownTimer = 0f;
        sameMoveStreak = 0;
    }

    private void StopActiveMove()
    {
        if (activeMoveCoroutine != null)
        {
            StopCoroutine(activeMoveCoroutine);
            activeMoveCoroutine = null;
        }
        isActing = false;
        if (health != null) health.HasSuperArmor = false;
        RestoreGravity();
    }

    private void FindPlayer()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) playerTarget = pc.transform;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null) return;
        if (audioSource != null) audioSource.PlayOneShot(clip, SFXManager.EffectiveSfxVolume);
        else SFXManager.PlayClip(clip, 0.92f, 0.05f);
    }

    private void CacheAnimatorParams()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float) hasParamSpeed = true;
            else if (p.name == "Attack" && p.type == AnimatorControllerParameterType.Trigger) hasParamAttack = true;
            else if (p.name == "Jump" && p.type == AnimatorControllerParameterType.Trigger) hasParamJump = true;
        }
    }

    public void ConfigureReferences(BossArenaController arena, GolemShockwave swPrefab, GolemFallingRock rockPrefab)
    {
        arenaController = arena;
        shockwavePrefab = swPrefab;
        fallingRockPrefab = rockPrefab;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.55f, 0.1f, 0.8f);
        Gizmos.DrawLine(new Vector3(arenaMinX, arenaFloorY, 0f), new Vector3(arenaMaxX, arenaFloorY, 0f));
        Gizmos.DrawLine(new Vector3(arenaMinX, arenaCeilingRockY, 0f), new Vector3(arenaMaxX, arenaCeilingRockY, 0f));

        Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.7f);
        Vector2 sweepCenter = GetBodyCenter() + new Vector2(facingDir * sweepHitboxOffset.x, 0f);
        Gizmos.DrawWireCube(sweepCenter, new Vector3(sweepHitboxSize.x, sweepHitboxSize.y, 0.1f));
    }
}
