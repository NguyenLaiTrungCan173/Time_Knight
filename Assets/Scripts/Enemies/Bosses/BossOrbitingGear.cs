using UnityEngine;

/// <summary>
/// Bánh răng xoay quanh người Boss để tấn công trong Phase 2.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class BossOrbitingGear : MonoBehaviour
{
    private Transform centerTarget;
    private float angleDeg;
    private float orbitSpeedDeg = 220f;
    private float orbitRadius = 2.6f;
    private int damage = 2;
    private float lastHitTime = -99f;
    private const float HitCooldown = 0.55f;

    public void Initialize(Transform center, Sprite gearSprite, float startAngleDeg, float radius = 2.6f, float angularSpeed = 220f, int dmg = 2, float duration = 3.8f)
    {
        centerTarget = center;
        angleDeg = startAngleDeg;
        orbitRadius = radius;
        orbitSpeedDeg = angularSpeed;
        damage = dmg;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (gearSprite != null) sr.sprite = gearSprite;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 11;
        }
        transform.localScale = new Vector3(1.55f, 1.55f, 1f);

        var col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.radius = 0.65f;
        }

        UpdatePosition();
        Destroy(gameObject, duration);
    }

    private void Update()
    {
        if (centerTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        angleDeg += orbitSpeedDeg * Time.deltaTime;
        UpdatePosition();
        transform.Rotate(0f, 0f, -540f * Time.deltaTime);
    }

    private void UpdatePosition()
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad) * orbitRadius, Mathf.Sin(rad) * orbitRadius, 0f);
        transform.position = centerTarget.position + offset;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (!other.CompareTag("Player") || Time.time - lastHitTime < HitCooldown) return;

        var playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && playerHealth.IsInvulnerable) return;

        lastHitTime = Time.time;
        Vector2 sourcePos = centerTarget != null ? (Vector2)centerTarget.position : (Vector2)transform.position;
        var hp = other.GetComponent<HealthSystem>();
        if (hp != null && !hp.IsDead && hp.TakeDamage(damage, sourcePos))
        {
            var knock = other.GetComponent<KnockbackSystem>();
            if (knock != null)
                knock.ApplyKnockback(transform.position, 6.5f);
        }
    }
}
