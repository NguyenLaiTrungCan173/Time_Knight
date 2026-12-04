using UnityEngine;

/// <summary>
/// Quái Elite 2: Tướng Gác Đền Cơ Khí Khổng Lồ (Ruined Temple Guardian).
/// HP 700, Damage 40. Kháng knockback 80%.
/// Kỹ năng: Nện đại đao tạo sóng lửa. Khi chết bị quá tải phát nổ diện rộng.
/// </summary>
public class RuinedTempleGuardianAI : EnemyBase
{
    [Header("Overload Explosion")]
    [SerializeField] private float overloadRadius = 4f;
    [SerializeField] private int overloadDamage = 40;

    protected override void OnDeath()
    {
        Debug.Log("Ruined Temple Guardian OVERLOADS and explodes in burst of temporal flame!");

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, overloadRadius, playerLayer);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                var ph = hit.GetComponent<HealthSystem>();
                if (ph != null) ph.TakeDamage(overloadDamage, transform.position);

                var pk = hit.GetComponent<KnockbackSystem>();
                if (pk != null) pk.ApplyKnockback(transform.position, 10f);
            }
        }

        base.OnDeath();
    }
}
