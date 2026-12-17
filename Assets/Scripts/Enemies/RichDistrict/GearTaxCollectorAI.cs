using UnityEngine;

/// <summary>
/// Quái Elite 3: Kẻ Thu Thuế Bánh Răng (Gear Tax Collector).
/// HP 700, Damage 40. Kháng knockback 75%.
/// Kỹ năng: Ném mỏ neo/móc xích kéo người chơi lại gần hoặc vung xích diện rộng.
/// </summary>
public class GearTaxCollectorAI : EnemyBase
{
    [Header("Chain Anchor Settings")]
    [SerializeField] private float chainRange = 8f;
    [SerializeField] private float pullForce = 12f;

    protected override void ExecuteAttack()
    {
        base.ExecuteAttack();

        if (playerTarget != null)
        {
            float dist = Vector2.Distance(transform.position, playerTarget.position);
            if (dist > 3f && dist <= chainRange)
            {
                // Pull player towards collector
                var playerRb = playerTarget.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    Vector2 pullDir = ((Vector2)transform.position - (Vector2)playerTarget.position).normalized;
                    playerRb.linearVelocity = pullDir * pullForce;
                    Debug.Log("Gear Tax Collector throws chain anchor and pulls the Player!");
                }
            }
        }
    }
}
