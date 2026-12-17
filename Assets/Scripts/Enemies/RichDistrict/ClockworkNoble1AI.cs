using System.Collections;
using UnityEngine;

/// <summary>
/// Quái thường 1: Quý tộc cơ khí 1.
/// Máu: 160 HP | Sát thương: 1 tim | Thưởng: 25 mảnh thời gian.
/// Hành vi: Khi thấy người chơi sẽ tiến lại gần, chém từ trên xuống.
/// </summary>
public class ClockworkNoble1AI : EnemyBase
{
    [Header("Overhead Slash")]
    [SerializeField] private float slashWindup = 0.25f;
    [SerializeField] private float slashRecovery = 0.45f;

    private Coroutine attackRoutine;

    public override void SetState(EnemyState newState)
    {
        if (newState != EnemyState.Attack && attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
        base.SetState(newState);
    }

    protected override void ExecuteAttack()
    {
        stateTimer = slashWindup + slashRecovery;
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = StartCoroutine(OverheadSlashRoutine());
    }

    private IEnumerator OverheadSlashRoutine()
    {
        yield return new WaitForSeconds(slashWindup);
        if (currentState != EnemyState.Attack) yield break;

        Vector2 origin = attackPoint != null
            ? (Vector2)attackPoint.position
            : (Vector2)transform.position + (facingRight ? Vector2.right : Vector2.left) * 1.1f;
        float radius = data != null ? Mathf.Min(data.attackRange, 2.5f) : 1.75f;
        int damage = data != null ? data.attackDamage : 1;

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, radius, playerLayer);
        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;

            var pHealth = hit.GetComponent<HealthSystem>();
            if (pHealth != null && !pHealth.IsDead && pHealth.TakeDamage(damage, origin))
            {
                var pKnock = hit.GetComponent<KnockbackSystem>();
                if (pKnock != null)
                    pKnock.ApplyKnockback(transform.position, 5.5f);
            }

            break;
        }
    }
}
