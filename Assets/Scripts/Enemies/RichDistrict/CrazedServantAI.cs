using System.Collections;
using UnityEngine;

/// <summary>
/// Quái thường 3: Kẻ hầu cận điên cuồng (Crazed Servant).
/// Máu: 160 HP | Sát thương: 1 tim | Thưởng: 25 mảnh thời gian.
/// Hành vi: Tiến đến gần người chơi thực hiện 3 đòn chém liên tiếp.
/// </summary>
public class CrazedServantAI : EnemyBase
{
    [Header("3-Hit Frenzy Combo")]
    [SerializeField] private int comboHits = 3;
    [SerializeField] private float hitInterval = 0.26f;
    [SerializeField] private float stepSpeed = 4.2f;
    [SerializeField] private float comboHitRadius = 1.45f;

    private Coroutine comboRoutine;
    private bool isStepping;

    public override void SetState(EnemyState newState)
    {
        if (newState != EnemyState.Attack && comboRoutine != null)
        {
            StopCoroutine(comboRoutine);
            comboRoutine = null;
            isStepping = false;
        }
        base.SetState(newState);
    }

    protected override void HandleAttackState()
    {
        if (!isStepping)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (stateTimer <= 0f)
            SetState(EnemyState.Chase);
    }

    protected override void ExecuteAttack()
    {
        stateTimer = comboHits * hitInterval + 0.35f;
        if (comboRoutine != null) StopCoroutine(comboRoutine);
        comboRoutine = StartCoroutine(ThreeSlashComboRoutine());
    }

    private IEnumerator ThreeSlashComboRoutine()
    {
        int damage = data != null ? data.attackDamage : 1;

        for (int i = 0; i < comboHits; i++)
        {
            if (currentState != EnemyState.Attack) yield break;

            if (playerTarget != null)
                FaceDirection(playerTarget.position.x >= transform.position.x);

            float dir = facingRight ? 1f : -1f;
            isStepping = true;
            if (HasGroundAhead(dir) && !HasWallAhead(dir))
                rb.linearVelocity = new Vector2(dir * stepSpeed, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            yield return new WaitForSeconds(0.10f);
            isStepping = false;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (currentState != EnemyState.Attack) yield break;

            Vector2 origin = attackPoint != null
                ? (Vector2)attackPoint.position
                : (Vector2)transform.position + Vector2.right * (dir * 1.0f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, comboHitRadius, playerLayer);
            foreach (var hit in hits)
            {
                if (!hit.CompareTag("Player")) continue;

                var pHealth = hit.GetComponent<HealthSystem>();
                if (pHealth != null && !pHealth.IsDead && pHealth.TakeDamage(damage, origin))
                {
                    var pKnock = hit.GetComponent<KnockbackSystem>();
                    if (pKnock != null)
                        pKnock.ApplyKnockback(transform.position, 4f);
                }

                break;
            }

            yield return new WaitForSeconds(Mathf.Max(0.05f, hitInterval - 0.10f));
        }
    }
}
