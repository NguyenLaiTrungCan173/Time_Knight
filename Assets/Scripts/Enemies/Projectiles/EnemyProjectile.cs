using UnityEngine;

/// <summary>
/// Projectile / Shockwave / Flying Gear dùng chung cho Elite và Boss.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class EnemyProjectile : MonoBehaviour
{
    private Vector2 velocity;
    private int damage = 1;
    private float knockbackForce = 6f;
    private float gravity = 0f;
    private float spinSpeed = 0f;
    private bool destroyOnGround = true;
    private bool hitPlayerOnce = true;
    private bool hasHitPlayer = false;
    private Transform casterTransform;

    public Vector2 CasterPosition => casterTransform != null ? (Vector2)casterTransform.position : (Vector2)transform.position;

    public void Initialize(
        Sprite sprite,
        Vector2 initialVelocity,
        int dmg,
        float knockForce = 6f,
        float gravityScale = 0f,
        float spinDegPerSec = 0f,
        float lifetime = 3f,
        float colliderRadius = 0.45f,
        bool stopOnGround = true,
        Color? tint = null,
        Vector3? scale = null,
        Transform caster = null)
    {
        casterTransform = caster;
        velocity = initialVelocity;
        damage = dmg;
        knockbackForce = knockForce;
        gravity = gravityScale;
        spinSpeed = spinDegPerSec;
        destroyOnGround = stopOnGround;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (sprite != null) sr.sprite = sprite;
            if (tint.HasValue) sr.color = tint.Value;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 10;
        }

        if (scale.HasValue)
            transform.localScale = scale.Value;
        else if (initialVelocity.x < -0.01f && spinDegPerSec == 0f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        var col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.radius = colliderRadius;
        }

        // Cần Kinematic Rigidbody2D để OnTriggerEnter2D kích hoạt tin cậy với Static Tilemap/Walls
        var rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.simulated = true;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (gravity > 0f)
            velocity.y -= gravity * Physics2D.gravity.magnitude * Time.deltaTime;

        transform.position += (Vector3)(velocity * Time.deltaTime);

        if (Mathf.Abs(spinSpeed) > 0.01f)
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (hitPlayerOnce && hasHitPlayer) return;

            var playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null && playerHealth.IsInvulnerable) return;

            hasHitPlayer = true;
            Vector2 sourcePos = CasterPosition;

            var hp = other.GetComponent<HealthSystem>();
            if (hp != null && !hp.IsDead && hp.TakeDamage(damage, sourcePos))
            {
                var knock = other.GetComponent<KnockbackSystem>();
                if (knock != null)
                    knock.ApplyKnockback(transform.position, knockbackForce);
            }

            Destroy(gameObject);
        }
        else if (destroyOnGround && !other.isTrigger &&
            (other.CompareTag("Ground") || other.gameObject.layer == 8 ||
             other.gameObject.layer == LayerMask.NameToLayer("Ground ") ||
             other.gameObject.layer == LayerMask.NameToLayer("Ground")))
        {
            Destroy(gameObject);
        }
    }
}
