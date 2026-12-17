using System.Collections;
using UnityEngine;

/// <summary>
/// Quái thường 2: Quý tộc cơ khí 2.
/// Máu: 180 HP | Sát thương: 1 tim | Thưởng: 30 mảnh thời gian.
/// Hành vi: Cầm giáo lao về phía người chơi rồi hất lên trời.
/// </summary>
public class ClockworkNoble2AI : EnemyBase
{
    [Header("Spear Lunge & Uppercut")]
    [SerializeField] private float windupTime = 0.22f;
    [SerializeField] private float lungeDuration = 0.28f;
    [SerializeField] private float lungeSpeed = 10.5f;
    [SerializeField] private float upwardLaunchForce = 12f;
    [SerializeField] private float hitRadius = 1.5f;

    private bool isLunging;
    private Coroutine spearRoutine;

    public override void SetState(EnemyState newState)
    {
        if (newState != EnemyState.Attack && spearRoutine != null)
        {
            StopCoroutine(spearRoutine);
            spearRoutine = null;
            isLunging = false;
        }
        base.SetState(newState);
    }

    protected override void HandleAttackState()
    {
        if (!isLunging)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (stateTimer <= 0f)
            SetState(EnemyState.Chase);
    }

    protected override void ExecuteAttack()
    {
        stateTimer = windupTime + lungeDuration + 0.38f;
        if (spearRoutine != null) StopCoroutine(spearRoutine);
        spearRoutine = StartCoroutine(SpearLungeAndLaunchRoutine());
    }

    private IEnumerator SpearLungeAndLaunchRoutine()
    {
        isLunging = false;
        yield return new WaitForSeconds(windupTime);
        if (currentState != EnemyState.Attack) yield break;

        if (playerTarget != null)
            FaceDirection(playerTarget.position.x >= transform.position.x);

        float dir = facingRight ? 1f : -1f;
        isLunging = true;
        bool alreadyHit = false;
        float elapsed = 0f;

        while (elapsed < lungeDuration)
        {
            if (currentState != EnemyState.Attack) yield break;

            if (HasGroundAhead(dir) && !HasWallAhead(dir))
                rb.linearVelocity = new Vector2(dir * lungeSpeed, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (!alreadyHit)
            {
                Vector2 origin = attackPoint != null
                    ? (Vector2)attackPoint.position
                    : (Vector2)transform.position + Vector2.right * (dir * 1.15f);

                Collider2D[] hits = Physics2D.OverlapCircleAll(origin, hitRadius, playerLayer);
                foreach (var hit in hits)
                {
                    if (!hit.CompareTag("Player")) continue;
                    alreadyHit = true;

                    int damage = data != null ? data.attackDamage : 1;
                    var pHealth = hit.GetComponent<HealthSystem>();
                    bool dealt = pHealth != null && !pHealth.IsDead && pHealth.TakeDamage(damage, origin);
                    if (dealt)
                    {
                        var pKnock = hit.GetComponent<KnockbackSystem>();
                        if (pKnock != null)
                            pKnock.ApplyKnockback(transform.position, 4.5f);

                        // Chỉ hất người chơi lên trời khi đòn thực sự trúng (không bị Parry / i-frame / Mirror chặn)
                        var pRb = hit.GetComponent<Rigidbody2D>();
                        if (pRb != null)
                            pRb.linearVelocity = new Vector2(dir * 4.5f, upwardLaunchForce);
                    }

                    break;
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        isLunging = false;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
}
