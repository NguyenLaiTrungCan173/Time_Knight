using UnityEngine;

/// <summary>
/// Viên gạch vòng cung do Chuột chũi đống rác (Rubble Lobber) ném ra.
/// - Gây 1 tim sát thương cho Player khi trúng.
/// - Tự vỡ khi chạm đất/tường hoặc khi bị Player dùng kiếm chém vỡ (IDamageable).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyBrickProjectile : MonoBehaviour, IDamageable
{
    [SerializeField] private float heartDamage = 1f;
    [SerializeField] private float maxLifetime = 4.0f;
    [SerializeField] private float spinSpeed = 420f;
    [SerializeField] private LayerMask groundLayer = 1 << 8;

    private Rigidbody2D rb;
    private bool consumed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 initialVelocity, float gravityScale, float damageHearts, LayerMask groundMask)
    {
        heartDamage = damageHearts;
        groundLayer = groundMask;

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
        rb.linearVelocity = initialVelocity;
        rb.angularVelocity = initialVelocity.x >= 0f ? -spinSpeed : spinSpeed;

        Destroy(gameObject, maxLifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed || other == null) return;

        // Trúng Player
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null) playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeHeartDamage(heartDamage, transform.position, applyKnockback: true);
            Shatter();
            return;
        }

        // Chạm mặt đất / tường
        if (((1 << other.gameObject.layer) & groundLayer.value) != 0)
        {
            Shatter();
        }
    }

    public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
    {
        if (consumed) return false;
        Shatter();
        return true;
    }

    private void Shatter()
    {
        if (consumed) return;
        consumed = true;
        Destroy(gameObject);
    }
}
