using System.Collections;
using UnityEngine;

/// <summary>
/// Boss Khu Nhà Giàu: Đức ông quý tộc (Baron Von Tempo).
/// Máu: 3200 HP | Sát thương: 2 tim | Phần thưởng: 1000 mảnh thời gian + Mảnh kí ức thời gian.
///
/// Phase 1 (HP >= 1600):
/// - Tấn công thường: chém về phía trước tạo làn sóng bay về phía người chơi.
/// - Skill: dậm gậy xuống đất, dịch chuyển ra chỗ khác và tạo làn sóng ra hai phía.
///
/// Phase 2 (sau khi xuống dưới 1600 HP):
/// - Lao về phía người chơi sử dụng 2 thanh kiếm chém 3 phát.
/// - Quay bánh răng xung quanh và bắn đòn laze về phía người chơi.
/// - Sử dụng các bánh răng xoay quanh người để tấn công.
/// - Cắm kiếm xuống đất, các cột lửa dựng lên.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(HealthSystem), typeof(KnockbackSystem))]
public class BaronVonTempoBossAI : MonoBehaviour
{
    [Header("Data & Detection")]
    [SerializeField] private EnemyData data;
    [SerializeField] private float aggroRange = 20f;
    [SerializeField] private float arenaHalfWidth = 22f;
    [SerializeField] private bool useCustomArenaCenter = false;
    [SerializeField] private Vector3 customArenaCenter = Vector3.zero;
    [SerializeField] private LayerMask playerLayer;

    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform attackPoint;

    [Header("VFX Sprites")]
    [SerializeField] private Sprite waveSprite;
    [SerializeField] private Sprite gearSprite;
    [SerializeField] private Sprite laserSprite;
    [SerializeField] private Sprite firePillarSprite;
    [SerializeField] private Sprite memoryFragmentSprite;

    [Header("Phase Settings")]
    [SerializeField] private int phase2ThresholdHP = 1600;
    [SerializeField] private int rewardFragments = 1000;

    private Rigidbody2D rb;
    private HealthSystem health;
    private KnockbackSystem knockback;
    private Transform playerTarget;

    private bool battleStarted = false;
    private bool isPhase2 = false;
    private bool isTransitioning = false;
    private bool isDead = false;
    private bool isBusy = false;
    private bool facingRight = false;
    private Vector3 homePosition;
    private Vector3 arenaCenter;
    private float baseScaleX = 1f;
    private BoxCollider2D boxCol;

    private int p1AttackCounter = 0;
    private int p2SkillIndex = 0;

    private static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int AnimP1Attack = Animator.StringToHash("P1Attack");
    private static readonly int AnimP1Skill = Animator.StringToHash("P1Skill");
    private static readonly int AnimTransform = Animator.StringToHash("Transform");
    private static readonly int AnimIsPhase2 = Animator.StringToHash("IsPhase2");
    private static readonly int AnimP2Attack = Animator.StringToHash("P2Attack");
    private static readonly int AnimP2SkillFire = Animator.StringToHash("P2SkillFire");
    private static readonly int AnimP2SkillGears = Animator.StringToHash("P2SkillGears");
    private static readonly int AnimP2SkillLaser = Animator.StringToHash("P2SkillLaser");
    private static readonly int AnimHurt = Animator.StringToHash("Hurt");
    private static readonly int AnimDead = Animator.StringToHash("Dead");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();
        health = GetComponent<HealthSystem>();
        knockback = GetComponent<KnockbackSystem>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        baseScaleX = Mathf.Max(0.1f, Mathf.Abs(transform.localScale.x));
        homePosition = transform.position;
        arenaCenter = useCustomArenaCenter ? customArenaCenter : transform.position;

        int maxHp = data != null ? Mathf.Max(3200, data.maxHealth) : 3200;
        health.Initialize(maxHp);
        knockback.Configure(0.5f, 0.08f, 0f); // Boss resists knockback and doesn't get full i-frame lockouts
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) playerTarget = p.transform;
        EnsurePlayerLayerMask();

        health.OnHealthChanged.AddListener(OnHealthChanged);
        health.OnDamageTaken.AddListener(OnDamageTaken);
        health.OnDeath.AddListener(OnDeath);
    }

    private void EnsurePlayerLayerMask()
    {
        if (playerTarget != null)
            playerLayer |= (1 << playerTarget.gameObject.layer);
        int pTrim = LayerMask.NameToLayer("Player");
        int pSpace = LayerMask.NameToLayer("Player ");
        if (pTrim >= 0) playerLayer |= (1 << pTrim);
        if (pSpace >= 0) playerLayer |= (1 << pSpace);
    }

    private void Update()
    {
        if (isDead) return;

        if (!battleStarted)
        {
            if (playerTarget == null)
            {
                PlayerController pc = FindAnyObjectByType<PlayerController>();
                if (pc != null) playerTarget = pc.transform;
            }
            if (playerTarget != null && Mathf.Abs(playerTarget.position.y - transform.position.y) <= 12f
                && Vector2.Distance(transform.position, playerTarget.position) <= aggroRange)
            {
                ActivateFromArena();
            }
            return;
        }

        if (animator != null)
            animator.SetFloat(AnimMoveSpeed, Mathf.Abs(rb.linearVelocity.x));
    }

    public void ActivateFromArena()
    {
        if (isDead || battleStarted) return;
        battleStarted = true;
        if (playerTarget == null)
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTarget = pc.transform;
        }
        string bossTitle = data != null && !string.IsNullOrEmpty(data.enemyName)
            ? data.enemyName
            : "ĐỨC ÔNG QUÝ TỘC";
        if (HUDManager.Instance != null)
            HUDManager.Instance.ShowBossHPBar(bossTitle, health.HealthPercent);
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.ShowBossBar(bossTitle.ToUpperInvariant(), "BOSS CUỐI · KHU THƯỢNG LƯU", health.CurrentHealth, health.MaxHealth);
        StartCoroutine(BossCombatLoop());
    }

    public void ResetBossToHome()
    {
        if (isDead) return;
        StopAllCoroutines();
        battleStarted = false;
        isPhase2 = false;
        isTransitioning = false;
        isBusy = false;
        p1AttackCounter = 0;
        p2SkillIndex = 0;
        transform.position = homePosition;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (animator != null)
        {
            animator.SetBool(AnimIsPhase2, false);
            animator.SetFloat(AnimMoveSpeed, 0f);
        }
        int maxHp = data != null ? Mathf.Max(3200, data.maxHealth) : 3200;
        if (health != null) health.Initialize(maxHp);
    }

    public void ConfigureArena(Vector3 center, float halfWidth, float aggro = 22f)
    {
        useCustomArenaCenter = true;
        customArenaCenter = center;
        arenaCenter = center;
        arenaHalfWidth = halfWidth;
        aggroRange = aggro;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (battleStarted && HUDManager.Instance != null)
            HUDManager.Instance.UpdateBossHP((float)current / max);
        if (battleStarted && GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.UpdateBossHealth(current, max);

        if (!isPhase2 && !isDead && current > 0 && current < phase2ThresholdHP)
        {
            isPhase2 = true;
            StopAllCoroutines();
            StartCoroutine(Phase2TransitionAndResume());
        }
    }

    private void OnDamageTaken(int amount, Vector2 hitPoint)
    {
        if (isDead || isBusy || isTransitioning) return;
        if (animator != null) animator.SetTrigger(AnimHurt);
    }

    private IEnumerator BossCombatLoop()
    {
        while (!isDead)
        {
            if (isTransitioning || playerTarget == null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                yield return null;
                continue;
            }

            if (!isPhase2)
                yield return StartCoroutine(ExecutePhase1Turn());
            else
                yield return StartCoroutine(ExecutePhase2Turn());

            yield return new WaitForSeconds(isPhase2 ? 0.55f : 0.8f);
        }
    }

    // ─── Phase 1 ─────────────────────────────────────────────

    private IEnumerator ExecutePhase1Turn()
    {
        // Advance toward player briefly before attacking
        float moveDuration = 0.7f;
        float speed = data != null ? data.moveSpeed : 2.8f;
        float t = 0f;
        while (t < moveDuration && playerTarget != null && !isPhase2 && !isDead)
        {
            float dist = Mathf.Abs(playerTarget.position.x - transform.position.x);
            FacePlayer();
            if (dist > 4.5f)
            {
                float dir = facingRight ? 1f : -1f;
                rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                break;
            }
            t += Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (isPhase2 || isDead) yield break;

        p1AttackCounter++;
        if (p1AttackCounter % 3 == 0)
            yield return StartCoroutine(P1TeleportDoubleWaveRoutine());
        else
            yield return StartCoroutine(P1ForwardWaveAttackRoutine());
    }

    private IEnumerator P1ForwardWaveAttackRoutine()
    {
        isBusy = true;
        FacePlayer();
        if (animator != null) animator.SetTrigger(AnimP1Attack);

        yield return new WaitForSeconds(0.28f);
        if (isDead || isPhase2) { isBusy = false; yield break; }

        int dmg = data != null ? data.attackDamage : 2;
        float dir = facingRight ? 1f : -1f;
        float floorY = boxCol != null ? boxCol.bounds.min.y : transform.position.y - 2.5f;
        Vector2 spawnPos = new Vector2(transform.position.x + dir * 2.8f, floorY + 1.8f);
        SpawnEnergyWave(spawnPos, dir, dmg, 16f);

        yield return new WaitForSeconds(0.35f);
        isBusy = false;
    }

    private IEnumerator P1TeleportDoubleWaveRoutine()
    {
        isBusy = true;
        FacePlayer();
        if (animator != null) animator.SetTrigger(AnimP1Skill);

        // Staff slam telegraph
        yield return new WaitForSeconds(0.45f);
        if (isDead || isPhase2) { isBusy = false; yield break; }

        // Teleport to opposite side of arena away from player
        float minX = arenaCenter.x - arenaHalfWidth;
        float maxX = arenaCenter.x + arenaHalfWidth;
        float targetX = playerTarget != null && playerTarget.position.x > arenaCenter.x
            ? Random.Range(minX + 3.5f, arenaCenter.x - 4f)
            : Random.Range(arenaCenter.x + 4f, maxX - 3.5f);

        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
        FacePlayer();

        // Emit energy waves to BOTH sides
        int dmg = data != null ? data.attackDamage : 2;
        float floorY = boxCol != null ? boxCol.bounds.min.y : transform.position.y - 2.5f;
        Vector2 origin = new Vector2(transform.position.x, floorY + 1.8f);
        SFXManager.Play("sfx_boss_slam", 0.90f, 0.05f);
        SpawnEnergyWave(origin + Vector2.left * 2.2f, -1f, dmg, 15f);
        SpawnEnergyWave(origin + Vector2.right * 2.2f, 1f, dmg, 15f);

        yield return new WaitForSeconds(0.55f);
        isBusy = false;
    }

    // ─── Phase 2 Transition ──────────────────────────────────

    private IEnumerator Phase2TransitionAndResume()
    {
        isTransitioning = true;
        isBusy = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        knockback.StartInvincibility(1.1f);

        if (animator != null)
        {
            animator.SetBool(AnimIsPhase2, true);
            animator.SetTrigger(AnimTransform);
        }

        yield return new WaitForSeconds(1.05f);
        isTransitioning = false;
        isBusy = false;

        if (!isDead)
            StartCoroutine(BossCombatLoop());
    }

    // ─── Phase 2 ─────────────────────────────────────────────

    private IEnumerator ExecutePhase2Turn()
    {
        int skill = p2SkillIndex % 4;
        p2SkillIndex++;

        switch (skill)
        {
            case 0:
                yield return StartCoroutine(P2DashThreeSlashRoutine());
                break;
            case 1:
                yield return StartCoroutine(P2SpinningGearsLaserRoutine());
                break;
            case 2:
                yield return StartCoroutine(P2OrbitingGearsAttackRoutine());
                break;
            case 3:
                yield return StartCoroutine(P2SwordPlungeFirePillarsRoutine());
                break;
        }
    }

    // Skill 1: Lao về phía người chơi sử dụng 2 thanh kiếm chém 3 phát
    private IEnumerator P2DashThreeSlashRoutine()
    {
        isBusy = true;
        int dmg = data != null ? data.attackDamage : 2;

        for (int i = 0; i < 3; i++)
        {
            if (isDead || playerTarget == null) break;

            FacePlayer();
            float dir = facingRight ? 1f : -1f;
            if (animator != null) animator.SetTrigger(AnimP2Attack);

            float dashTime = 0.24f;
            float elapsed = 0f;
            while (elapsed < dashTime && !isDead)
            {
                rb.linearVelocity = new Vector2(dir * 20f, rb.linearVelocity.y);
                elapsed += Time.deltaTime;
                yield return null;
            }
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            Vector2 origin = attackPoint != null
                ? (Vector2)attackPoint.position
                : (Vector2)transform.position + Vector2.right * (dir * 2.8f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, 3.4f, playerLayer);
            foreach (var hit in hits)
            {
                if (!hit.CompareTag("Player")) continue;
                var hp = hit.GetComponent<HealthSystem>();
                if (hp != null && !hp.IsDead && hp.TakeDamage(dmg, origin))
                {
                    var kn = hit.GetComponent<KnockbackSystem>();
                    if (kn != null) kn.ApplyKnockback(transform.position, 6f);
                }
                break;
            }

            yield return new WaitForSeconds(0.18f);
        }

        isBusy = false;
    }

    // Skill 2: Quay bánh răng xung quanh và bắn đòn laze về phía người chơi
    private IEnumerator P2SpinningGearsLaserRoutine()
    {
        isBusy = true;
        FacePlayer();
        if (animator != null) animator.SetTrigger(AnimP2SkillLaser);

        // Telegraph spinning gear ring around boss while charging laser
        SpawnOrbitingGears(3, 3.2f, 360f, 0.85f, 1);

        yield return new WaitForSeconds(0.4f);
        if (isDead) { isBusy = false; yield break; }

        FacePlayer();
        float dir = facingRight ? 1f : -1f;
        int dmg = data != null ? data.attackDamage : 2;

        float floorY = boxCol != null ? boxCol.bounds.min.y : transform.position.y - 2.5f;
        var beamObj = new GameObject("Boss_LaserBeam");
        beamObj.transform.position = new Vector3(transform.position.x + dir * 2.6f, floorY + 2.3f, 0f);
        var beam = beamObj.AddComponent<BossLaserBeam>();
        beam.Initialize(laserSprite, dir, dmg, length: 28f, chargeTime: 0.45f, fireTime: 0.6f, caster: transform);

        yield return new WaitForSeconds(1.05f);
        isBusy = false;
    }

    // Skill 3: Sử dụng các bánh răng xoay quanh người để tấn công
    private IEnumerator P2OrbitingGearsAttackRoutine()
    {
        isBusy = true;
        FacePlayer();
        if (animator != null) animator.SetTrigger(AnimP2SkillGears);

        yield return new WaitForSeconds(0.35f);
        if (isDead) { isBusy = false; yield break; }

        int dmg = data != null ? data.attackDamage : 2;
        SpawnOrbitingGears(5, 4.4f, 230f, 3.6f, dmg);

        // Advance aggressively toward player while gears spin around Boss
        float chaseSpeed = data != null ? data.chaseSpeed : 7.5f;
        float t = 0f;
        while (t < 1.6f && !isDead && playerTarget != null)
        {
            FacePlayer();
            float dir = facingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * chaseSpeed, rb.linearVelocity.y);
            t += Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        isBusy = false;
    }

    // Skill 4: Cắm kiếm xuống đất, các cột lửa dựng lên
    private IEnumerator P2SwordPlungeFirePillarsRoutine()
    {
        isBusy = true;
        FacePlayer();
        if (animator != null) animator.SetTrigger(AnimP2SkillFire);

        yield return new WaitForSeconds(0.38f);
        if (isDead) { isBusy = false; yield break; }

        int dmg = data != null ? data.attackDamage : 2;
        float groundY = boxCol != null ? boxCol.bounds.min.y : transform.position.y - 3.0f;
        int pillarCount = 5;
        float spacing = 5.4f;
        float startX = playerTarget != null
            ? playerTarget.position.x - spacing * 2f
            : transform.position.x - spacing * 2f;

        for (int i = 0; i < pillarCount; i++)
        {
            float px = Mathf.Clamp(startX + i * spacing, arenaCenter.x - arenaHalfWidth + 2f, arenaCenter.x + arenaHalfWidth - 2f);
            var pillarObj = new GameObject($"Boss_FirePillar_{i}");
            pillarObj.transform.position = new Vector3(px, groundY, 0f);
            var pillar = pillarObj.AddComponent<BossFirePillar>();
            pillar.Initialize(firePillarSprite, dmg, warnTime: 0.55f, activeTime: 0.7f);
        }

        // Tạo vùng làm chậm thời gian (TemporalStasisZone) ở trung tâm sàn đấu (chuẩn GDD §6.5)
        SFXManager.Play("sfx_boss_slam", 0.95f, 0.04f);
        SpawnTemporalStasisZone(new Vector3(arenaCenter.x, groundY + 1.2f, 0f));

        yield return new WaitForSeconds(0.95f);
        isBusy = false;
    }

    private void SpawnTemporalStasisZone(Vector3 pos)
    {
        var zoneObj = new GameObject("Boss_TemporalStasisZone");
        zoneObj.transform.position = pos;
        var zone = zoneObj.AddComponent<TemporalStasisZone>();
        zone.Initialize(radius: 8.5f, duration: 4.5f, slow: 0.50f, heartDamage: 1);
    }

    // ─── Helpers ─────────────────────────────────────────────

    private void SpawnEnergyWave(Vector2 pos, float dir, int dmg, float speed)
    {
        var waveObj = new GameObject("Boss_EnergyWave");
        waveObj.transform.position = pos;
        var proj = waveObj.AddComponent<EnemyProjectile>();
        proj.Initialize(
            waveSprite,
            new Vector2(dir * speed, 0f),
            dmg,
            knockForce: 7.5f,
            gravityScale: 0f,
            spinDegPerSec: 0f,
            lifetime: 2.8f,
            colliderRadius: 0.42f,
            stopOnGround: false,
            tint: new Color(1f, 0.85f, 0.35f, 1f),
            scale: new Vector3(dir * 2.4f, 2.4f, 1f),
            caster: transform
        );
    }

    private void SpawnOrbitingGears(int count, float radius, float angularSpeed, float duration, int dmg)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i;
            var gearObj = new GameObject($"Boss_OrbitGear_{i}");
            var gear = gearObj.AddComponent<BossOrbitingGear>();
            gear.Initialize(transform, gearSprite, angle, radius, angularSpeed, dmg, duration);
        }
    }

    private void FacePlayer()
    {
        if (playerTarget == null) return;
        facingRight = playerTarget.position.x >= transform.position.x;
        float absX = baseScaleX > 0.01f ? baseScaleX : Mathf.Max(0.1f, Mathf.Abs(transform.localScale.x));
        transform.localScale = new Vector3(facingRight ? absX : -absX, transform.localScale.y, transform.localScale.z);
    }

    private void OnDeath()
    {
        if (isDead) return;
        isDead = true;
        SFXManager.Play("sfx_enemy_death", 1.0f);
        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        foreach (var col in GetComponents<Collider2D>()) col.enabled = false;

        if (animator != null)
        {
            animator.SetFloat(AnimMoveSpeed, 0f);
            animator.SetBool(AnimDead, true);
        }

        if (HUDManager.Instance != null)
            HUDManager.Instance.HideBossHPBar();
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.HideBossBar();

        // Thưởng 1000 mảnh thời gian + Đánh dấu hạ Boss Cuối (mở cửa ngay).
        // Màn hình Ending CHỈ bật sau khi người chơi tiến lại nhặt MemoryFragmentItem!
        int reward = data != null ? data.rewardFragmentsMax : rewardFragments;
        SlumWorldState.AddTimeShards(reward);
        SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.NobleLord);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

        float floorY = boxCol != null ? boxCol.bounds.min.y : transform.position.y - 2.5f;
        MemoryFragmentItem.SpawnForBoss(
            SlumWorldState.BossId.NobleLord,
            new Vector3(transform.position.x, floorY + 2.2f, 0f),
            memoryFragmentSprite);

        Destroy(gameObject, 2.2f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireCube(arenaCenter == Vector3.zero ? transform.position : arenaCenter, new Vector3(arenaHalfWidth * 2f, 6f, 0f));
    }
}
