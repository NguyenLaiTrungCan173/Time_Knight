using UnityEngine;

/// <summary>
/// Quái Elite 1: Đao Phủ Cơ Khí (Clockwork Executioner).
/// HP 700, Damage 40. Kháng knockback cao (90%).
/// Đòn đánh: Đại đao cưa máy bổ xuống tạo chấn động lửa.
/// </summary>
public class ClockworkExecutionerAI : EnemyBase
{
    [Header("Executioner Shockwave")]
    [SerializeField] private float shockwaveRadius = 3.5f;

    protected override void ExecuteAttack()
    {
        base.ExecuteAttack();

        // Heavy ground shockwave
        Vector2 shockOrigin = transform.position + (facingRight ? Vector3.right : Vector3.left) * 1.5f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(shockOrigin, shockwaveRadius, playerLayer);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                var pHealth = hit.GetComponent<HealthSystem>();
                if (pHealth != null) pHealth.TakeDamage(data != null ? data.attackDamage : 40, shockOrigin);

                var pKnock = hit.GetComponent<KnockbackSystem>();
                if (pKnock != null) pKnock.ApplyKnockback(transform.position, 8f);
            }
        }
        Debug.Log("Clockwork Executioner slams saw-blade creating heavy fire shockwave!");
    }
}
