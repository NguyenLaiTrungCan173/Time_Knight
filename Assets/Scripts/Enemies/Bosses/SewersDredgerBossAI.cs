using System.Collections;
using UnityEngine;

/// <summary>
/// Boss Phụ Khu Cống Ngầm: Kẻ Nạo Vét (Sunken Dredger) theo GDD Phần 6.3:
/// - Máu: 900 HP | Sát thương: 1 - 2 tim | Phần thưởng: 220 Mảnh Thời Gian + Mảnh Ký Ức #3 (True Ending).
/// - 4 chiêu thức: Chém mỏ neo (1 tim), Ném & kéo mỏ neo (2 tim), Xả khí độc tầm gần (1 tim), Nhảy cao lao xuống (2 tim).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(EnemyHealth))]
public class SewersDredgerBossAI : MonoBehaviour
{
    [SerializeField] private float detectRange = 22f;
    [SerializeField] private float moveSpeed = 4.6f;
    [SerializeField] private float meleeRange = 5.5f;
    [SerializeField] private float decisionCooldown = 1.85f;

    private Rigidbody2D rb;
    private EnemyHealth health;
    private Animator anim;
    private Transform player;
    private bool battleStarted;
    private bool isActing;
    private float decisionTimer;
    private int moveIndex;

    private bool hasParamSpeed;
    private bool hasParamAttack1;
    private bool hasParamAttack2;
    private bool hasParamAttack3;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
        health.HasSuperArmor = true;
        health.OnDamaged += HandleDamaged;
        health.OnDied += HandleDied;
        health.OnRespawned += HandleRespawned;
        CacheAnimatorParams();
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDamaged -= HandleDamaged;
            health.OnDied -= HandleDied;
            health.OnRespawned -= HandleRespawned;
        }
    }

    private void CacheAnimatorParams()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float) hasParamSpeed = true;
            else if (p.name == "Attack1" && p.type == AnimatorControllerParameterType.Trigger) hasParamAttack1 = true;
            else if (p.name == "Attack2" && p.type == AnimatorControllerParameterType.Trigger) hasParamAttack2 = true;
            else if (p.name == "Attack3" && p.type == AnimatorControllerParameterType.Trigger) hasParamAttack3 = true;
        }
    }

    public void ActivateFromArena()
    {
        if (health == null || health.IsDead || battleStarted) return;
        battleStarted = true;
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.ShowBossBar("KẺ NẠO VÉT", "BOSS PHỤ KHU CỐNG NGẦM", health.CurrentHp, health.MaxHp);
    }

    private void HandleRespawned()
    {
        StopAllCoroutines();
        battleStarted = false;
        isActing = false;
        decisionTimer = 0.5f;
        moveIndex = 0;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (anim != null && hasParamSpeed) anim.SetFloat("Speed", 0f);
    }

    private void Start()
    {
        if (SlumWorldState.IsBossDefeated(SlumWorldState.BossId.SewersDredger))
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (health.IsDead) return;
        if (player == null)
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        if (!battleStarted)
        {
            if (dist <= detectRange)
            {
                battleStarted = true;
                if (GameplayHUDController.Instance != null)
                    GameplayHUDController.Instance.ShowBossBar("KẺ NẠO VÉT", "BOSS PHỤ KHU CỐNG NGẦM", health.CurrentHp, health.MaxHp);
            }
            return;
        }

        if (isActing)
        {
            if (anim != null && hasParamSpeed) anim.SetFloat("Speed", 0f);
            return;
        }

        FacePlayer();
        decisionTimer -= Time.deltaTime;
        if (decisionTimer > 0f)
        {
            float dirX = Mathf.Sign(player.position.x - transform.position.x);
            if (Mathf.Abs(player.position.x - transform.position.x) > meleeRange * 0.85f)
                rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (anim != null && hasParamSpeed) anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            return;
        }

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        if (anim != null && hasParamSpeed) anim.SetFloat("Speed", 0f);
        int chosen = moveIndex++ % 4;
        if (dist < 4.0f && chosen == 1) chosen = 2; // Quá gần -> ưu tiên Xả khí độc
        StartCoroutine(ExecuteMoveRoutine(chosen));
    }

    private IEnumerator ExecuteMoveRoutine(int move)
    {
        isActing = true;
        FacePlayer();
        float dirX = transform.localScale.x >= 0f ? 1f : -1f;

        if (move == 0)
        {
            // Chiêu 1: Chém mỏ neo về phía trước (1 tim)
            if (anim != null && hasParamAttack1) anim.SetTrigger("Attack1");
            yield return new WaitForSeconds(0.45f);
            DamagePlayersInCircle((Vector2)transform.position + new Vector2(dirX * 3.6f, 1.5f), 3.4f, 1f);
            yield return new WaitForSeconds(0.55f);
        }
        else if (move == 1)
        {
            // Chiêu 2: Ném mỏ neo tầm xa rồi kéo lại (2 tim)
            if (anim != null && hasParamAttack2) anim.SetTrigger("Attack2");
            yield return new WaitForSeconds(0.55f);
            Vector2 targetPos = (Vector2)transform.position + new Vector2(dirX * 10f, 1.4f);
            DamagePlayersInBox(Vector2.Lerp(transform.position, targetPos, 0.5f), new Vector2(10f, 2.4f), 2f);
            yield return new WaitForSeconds(0.4f);
            DamagePlayersInBox(Vector2.Lerp(transform.position, targetPos, 0.5f), new Vector2(10f, 2.4f), 2f);
            yield return new WaitForSeconds(0.65f);
        }
        else if (move == 2)
        {
            // Chiêu 3: Xả khí độc quanh thân (1 tim)
            if (anim != null && hasParamAttack3) anim.SetTrigger("Attack3");
            yield return new WaitForSeconds(0.5f);
            DamagePlayersInCircle((Vector2)transform.position + Vector2.up * 1.6f, 5.2f, 1f);
            yield return new WaitForSeconds(0.6f);
        }
        else
        {
            // Chiêu 4: Nhảy cao lên trên đầu người chơi rồi lao xuống (2 tim)
            Vector3 start = transform.position;
            float targetX = player != null ? player.position.x : start.x + dirX * 5f;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                float u = t / 0.5f;
                float x = Mathf.Lerp(start.x, targetX, u);
                float y = start.y + Mathf.Sin(u * Mathf.PI * 0.5f) * 11f;
                rb.MovePosition(new Vector2(x, y));
                yield return null;
            }
            yield return new WaitForSeconds(0.28f);
            if (anim != null && hasParamAttack1) anim.SetTrigger("Attack1");
            rb.linearVelocity = new Vector2(0f, -34f);
            yield return new WaitForSeconds(0.38f);
            DamagePlayersInCircle(transform.position, 4.6f, 2f);
            yield return new WaitForSeconds(0.75f);
        }

        decisionTimer = decisionCooldown;
        isActing = false;
    }

    private void DamagePlayersInCircle(Vector2 center, float radius, float hearts)
    {
        foreach (Collider2D h in Physics2D.OverlapCircleAll(center, radius))
        {
            PlayerHealth ph = h.GetComponent<PlayerHealth>() ?? h.GetComponentInParent<PlayerHealth>();
            if (ph != null && !ph.IsDead) ph.TakeHeartDamage(hearts, transform.position);
        }
    }

    private void DamagePlayersInBox(Vector2 center, Vector2 size, float hearts)
    {
        foreach (Collider2D h in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            PlayerHealth ph = h.GetComponent<PlayerHealth>() ?? h.GetComponentInParent<PlayerHealth>();
            if (ph != null && !ph.IsDead) ph.TakeHeartDamage(hearts, transform.position);
        }
    }

    private void FacePlayer()
    {
        if (player == null) return;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (player.position.x >= transform.position.x ? 1f : -1f);
        transform.localScale = s;
    }

    private void HandleDamaged()
    {
        if (battleStarted && GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.UpdateBossHealth(health.CurrentHp, health.MaxHp);
    }

    private void HandleDied()
    {
        StopAllCoroutines();
        SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.SewersDredger);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideBossBar();
            GameplayHUDController.Instance.ShowNotification("ĐÃ HẠ KẺ NẠO VÉT!", "+220 Mảnh Thời Gian · Nhận Mảnh Ký Ức #3 (Cống Ngầm)");
        }
    }
}
