using UnityEngine;

/// <summary>
/// AI cho quái bay Khu Ổ Chuột — Quạ phế tích (Scrap Crow):
/// - Lượn nhịp nhàng quanh vị trí đậu trên không (Gravity Scale = 0).
/// - Khi Player tiến vào tầm phát hiện sẽ lao chậm về phía Player, sau đó lượn lại về điểm canh khi Player đi xa.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyFlyingAI : MonoBehaviour
{
    [Header("Bay lượn & Lao tới (GDD: Quạ phế tích)")]
    [SerializeField] private bool defaultSpriteFacesRight = true;
    [SerializeField] private float hoverAmplitudeX = 3.2f;
    [SerializeField] private float hoverAmplitudeY = 1.1f;
    [SerializeField] private float hoverFrequency = 1.4f;
    [SerializeField] private float leashRadius = 22f;
    [SerializeField] private float steeringAccel = 12f;

    private Rigidbody2D rb;
    private EnemyHealth health;
    private Animator anim;
    private Transform playerTarget;
    private Vector3 homePos;
    private float phaseOffset;
    private bool hasParamIsAttacking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
        rb.gravityScale = 0f;
        homePos = transform.position;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter p in anim.parameters)
                if (p.name == "IsAttacking" && p.type == AnimatorControllerParameterType.Bool) hasParamIsAttacking = true;
        }
    }

    private void OnEnable()
    {
        if (health != null) health.OnRespawned += HandleRespawned;
    }

    private void OnDisable()
    {
        if (health != null) health.OnRespawned -= HandleRespawned;
    }

    private void Start()
    {
        homePos = health != null ? health.HomePosition : transform.position;
        FindPlayer();
    }

    private void FixedUpdate()
    {
        if (health.IsDead || health.IsStunned) return;

        if (playerTarget == null) FindPlayer();

        EnemyStatsSO stats = health.Stats;
        float hoverSpeed = stats != null ? stats.moveSpeed : 3.5f;
        float swoopSpeed = stats != null ? stats.chaseSpeed : 5.2f;
        float detectRange = stats != null ? stats.detectRange : 16f;

        Vector2 desiredVelocity;
        bool shouldChase = false;

        if (playerTarget != null)
        {
            PlayerHealth ph = playerTarget.GetComponent<PlayerHealth>();
            bool playerAlive = ph == null || !ph.IsDead;
            float distToPlayer = Vector2.Distance(transform.position, playerTarget.position);
            float distFromHome = Vector2.Distance(transform.position, homePos);

            if (playerAlive && distToPlayer <= detectRange && distFromHome <= leashRadius)
            {
                shouldChase = true;
            }
        }

        if (shouldChase)
        {
            Vector2 targetPos = (Vector2)playerTarget.position + new Vector2(0f, 1.8f);
            Vector2 toTarget = targetPos - (Vector2)transform.position;
            desiredVelocity = toTarget.sqrMagnitude > 0.05f ? toTarget.normalized * swoopSpeed : Vector2.zero;
            if (anim != null && hasParamIsAttacking) anim.SetBool("IsAttacking", toTarget.magnitude <= 5.5f);
        }
        else
        {
            if (anim != null && hasParamIsAttacking) anim.SetBool("IsAttacking", false);
            float t = Time.time * hoverFrequency + phaseOffset;
            Vector2 hoverTarget = (Vector2)homePos + new Vector2(
                Mathf.Sin(t) * hoverAmplitudeX,
                Mathf.Sin(t * 2f) * hoverAmplitudeY);
            Vector2 toHover = hoverTarget - (Vector2)transform.position;
            desiredVelocity = toHover.magnitude > 0.2f ? toHover.normalized * Mathf.Min(hoverSpeed, toHover.magnitude * 2f) : Vector2.zero;
        }

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desiredVelocity, steeringAccel * Time.fixedDeltaTime);

        if (Mathf.Abs(rb.linearVelocity.x) > 0.25f)
        {
            UpdateFacing(rb.linearVelocity.x >= 0f);
        }
    }

    private void UpdateFacing(bool movingRight)
    {
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        bool positive = defaultSpriteFacesRight ? movingRight : !movingRight;
        s.x = positive ? absX : -absX;
        transform.localScale = s;
    }

    private void HandleRespawned()
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FindPlayer()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) playerTarget = pc.transform;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? homePos : transform.position;
        Gizmos.color = new Color(0.35f, 0.85f, 1f, 0.5f);
        Gizmos.DrawWireSphere(center, leashRadius);
    }
}
