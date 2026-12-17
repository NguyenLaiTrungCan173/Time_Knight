using System.Collections;
using UnityEngine;

public class SteamValve : MonoBehaviour
{
    [Header("Chu kỳ thời gian (giây)")]
    [SerializeField] private float startDelay = 0f;
    [SerializeField] private float idleDuration = 2.0f;
    [SerializeField] private float warningDuration = 1.5f;
    [SerializeField] private float blastDuration = 0.8f;

    [Header("Tham chiếu")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject blastHitbox;

    [Header("Lực đẩy trượt ngang & Sát thương bỏng")]
    [SerializeField] private float horizontalPushSpeed = 13f;
    [SerializeField] private float pushLockDuration = 0.22f;
    [SerializeField] private int burnDamageHearts = 1;
    [SerializeField] private float burnHitCooldown = 0.85f;

    private static readonly int StateHash = Animator.StringToHash("State");
    private SpriteRenderer spriteRenderer;
    private float lastBurnTime = -10f;

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (blastHitbox != null) blastHitbox.SetActive(false);
        animator.SetInteger(StateHash, 0);
        StartCoroutine(RunValveRoutine());
    }

    private IEnumerator RunValveRoutine()
    {
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // State = 0: Idle (Nghỉ)
            animator.SetInteger(StateHash, 0);
            if (blastHitbox != null) blastHitbox.SetActive(false);
            yield return new WaitForSeconds(idleDuration);

            // State = 1: Warning (Rít cảnh báo 1.5s)
            animator.SetInteger(StateHash, 1);
            yield return new WaitForSeconds(warningDuration);

            // State = 2: Blast (Phụt hơi mạnh 0.8s)
            animator.SetInteger(StateHash, 2);
            if (blastHitbox != null) blastHitbox.SetActive(true);
            yield return new WaitForSeconds(blastDuration);
        }
    }

    public void PushPlayer(Collider2D playerCollider)
    {
        if (burnDamageHearts > 0 && Time.time - lastBurnTime >= burnHitCooldown)
        {
            PlayerHealth ph = playerCollider.GetComponent<PlayerHealth>() ?? playerCollider.GetComponentInParent<PlayerHealth>();
            if (ph != null && !ph.IsDead)
            {
                lastBurnTime = Time.time;
                ph.TakeHeartDamage(burnDamageHearts, transform.position, applyKnockback: false);
            }
        }

        float dirX = Mathf.Sign(transform.localScale.x);
        if (spriteRenderer != null && spriteRenderer.flipX)
        {
            dirX = -dirX;
        }

        PlayerController player = playerCollider.GetComponent<PlayerController>();
        if (player != null)
        {
            player.ApplySteamPush(dirX * horizontalPushSpeed, pushLockDuration);
            return;
        }

        Rigidbody2D rb = playerCollider.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(dirX * horizontalPushSpeed, rb.linearVelocity.y);
        }
    }
}