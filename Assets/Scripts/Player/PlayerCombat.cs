using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerData data;

    [Header("Attack Point")]
    [SerializeField] private Transform attackPoint;

    [Header("Layers")]
    [SerializeField] private LayerMask enemyLayer;

    private float lastAttackTime = float.NegativeInfinity;
    private bool isAttacking;

    public bool IsAttacking => isAttacking;

    public bool TryAttack()
    {
        if (data == null || Time.time - lastAttackTime < data.attackCooldown)
            return false;

        lastAttackTime = Time.time;
        isAttacking = true;
        ApplyDamage();
        CancelInvoke(nameof(ResetAttack));
        Invoke(nameof(ResetAttack), data.attackCooldown);
        return true;
    }

    public void OnAttackHitFrame()
    {
        ApplyDamage();
    }

    private void ApplyDamage()
    {
        if (data == null) return;

        Vector2 origin = attackPoint != null
            ? attackPoint.position
            : (Vector2)transform.position + Vector2.right * 0.8f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, data.attackRange, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            HealthSystem health = hit.GetComponentInParent<HealthSystem>();
            if (health == null || health.transform == transform || health.CompareTag("Player"))
                continue;

            if (!health.TakeDamage(data.attackDamage, origin))
                continue;

            KnockbackSystem knockback = health.GetComponent<KnockbackSystem>();
            if (knockback != null)
                knockback.ApplyKnockback(transform.position);
        }
    }

    private void ResetAttack()
    {
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;

        Vector2 origin = attackPoint != null
            ? attackPoint.position
            : (Vector2)transform.position + Vector2.right * 0.8f;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, data.attackRange);
    }
}
