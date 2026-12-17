using UnityEngine;

/// <summary>
/// Xử lý knockback và invincibility frames sau khi nhận damage.
/// Dùng chung cho Player và Enemy.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class KnockbackSystem : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float invincibilityDuration = 0.8f;
    [SerializeField] private bool useInvincibility = true;

    // Flash effect
    [Header("Hit Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashInterval = 0.08f;

    private Rigidbody2D rb;
    private bool isKnockedBack = false;
    private bool isInvincible = false;
    private float knockbackTimer = 0f;
    private float invincibilityTimer = 0f;
    private float flashTimer = 0f;

    public bool IsInvincible => isInvincible;
    public bool IsKnockedBack => isKnockedBack;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Knockback timer
        if (isKnockedBack)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f) isKnockedBack = false;
        }

        // Invincibility + flash
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                flashTimer = flashInterval;
                if (spriteRenderer != null)
                    spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
                if (spriteRenderer != null) spriteRenderer.enabled = true;
            }
        }
    }

    /// <summary>Áp dụng knockback từ hướng attacker đến target.</summary>
    public void ApplyKnockback(Vector2 attackerPosition, float? forceOverride = null)
    {
        if (useInvincibility && isInvincible) return;

        Vector2 dir = ((Vector2)transform.position - attackerPosition).normalized;
        if (dir == Vector2.zero) dir = Vector2.left;

        float force = forceOverride ?? knockbackForce;
        rb.linearVelocity = new Vector2(dir.x * force, Mathf.Max(rb.linearVelocity.y, force * 0.5f));

        isKnockedBack = true;
        knockbackTimer = knockbackDuration;

        if (useInvincibility) StartInvincibility();
    }

    public void StartInvincibility(float? durationOverride = null)
    {
        float duration = durationOverride ?? invincibilityDuration;
        if (duration <= 0f) return;
        isInvincible = true;
        invincibilityTimer = duration;
        flashTimer = flashInterval;
    }

    /// <summary>Config từ PlayerData SO.</summary>
    public void Configure(float force, float duration, float invDuration)
    {
        knockbackForce = force;
        knockbackDuration = duration;
        invincibilityDuration = invDuration;
    }
}
