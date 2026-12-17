using UnityEngine;

/// <summary>
/// Bánh răng xoay quanh người Boss để tấn công trong Phase 2.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class BossOrbitingGear : MonoBehaviour
{
    private Transform centerTarget;
    private SpriteRenderer sr;
    private CircleCollider2D col;
    private float angleDeg;
    private float orbitSpeedDeg = 220f;
    private float orbitRadius = 2.6f;
    private int damage = 2;
    private float lastHitTime = -99f;
    private float armRemaining = 0f;
    private float armTotal = 0f;
    private const float HitCooldown = 0.55f;

    public void Initialize(Transform center, Sprite gearSprite, float startAngleDeg, float radius = 2.6f, float angularSpeed = 220f, int dmg = 2, float duration = 3.8f, float armDelay = 0f)
    {
        centerTarget = center;
        angleDeg = startAngleDeg;
        orbitRadius = radius;
        orbitSpeedDeg = angularSpeed;
        damage = dmg;
        armTotal = Mathf.Max(0f, armDelay);
        armRemaining = armTotal;

        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (gearSprite != null) sr.sprite = gearSprite;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 11;
            if (armRemaining > 0f)
                sr.color = new Color(1f, 0.85f, 0.35f, 0.45f);
        }
        transform.localScale = armRemaining > 0f ? new Vector3(0.9f, 0.9f, 1f) : new Vector3(1.55f, 1.55f, 1f);

        col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.radius = 0.65f;
            col.enabled = armRemaining <= 0f;
        }

        UpdatePosition();
        Destroy(gameObject, duration + armTotal);
    }

    private void Update()
    {
        if (centerTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        if (armRemaining > 0f)
        {
            armRemaining -= Time.deltaTime;
            float progress = armTotal > 0.001f ? Mathf.Clamp01(1f - armRemaining / armTotal) : 1f;
            float scale = Mathf.Lerp(0.85f, 1.55f, progress);
            transform.localScale = new Vector3(scale, scale, 1f);
            if (sr != null)
            {
                float pulse = Mathf.PingPong(Time.time * 12f, 1f);
                sr.color = Color.Lerp(new Color(1f, 0.9f, 0.35f, 0.35f), new Color(1f, 0.45f, 0.2f, 0.8f), pulse);
            }
            if (armRemaining <= 0f)
            {
                transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                if (sr != null) sr.color = Color.white;
                if (col != null) col.enabled = true;
            }
        }

        float speedScale = armRemaining > 0f ? 0.55f : 1f;
        angleDeg += orbitSpeedDeg * speedScale * Time.deltaTime;
        UpdatePosition();
        transform.Rotate(0f, 0f, -420f * speedScale * Time.deltaTime);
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
