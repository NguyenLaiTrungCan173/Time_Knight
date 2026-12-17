using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Hệ thống máu dùng chung cho các Enemy/Boss nhánh Khu Thượng Lưu (D1Da).
/// Đã chuẩn hóa cài đặt IDamageable để nhận sát thương trực tiếp từ PlayerController chuẩn.
/// </summary>
public class HealthSystem : MonoBehaviour, IDamageable
{
    [Header("Config")]
    [SerializeField] private int maxHealth = 6;
    [SerializeField] private bool destroyOnDeath = false;

    // Runtime state
    private int currentHealth;
    private bool isDead = false;
    private KnockbackSystem knockbackSystem;

    // Events
    public UnityEvent<int, int> OnHealthChanged = new UnityEvent<int, int>();
    public UnityEvent<int, Vector2> OnDamageTaken = new UnityEvent<int, Vector2>();
    public UnityEvent OnDeath = new UnityEvent();
    public UnityEvent OnRevive = new UnityEvent();

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public float HealthPercent => maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
        knockbackSystem = GetComponent<KnockbackSystem>();
    }

    public void Initialize(int max)
    {
        maxHealth = max;
        currentHealth = max;
        isDead = false;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    /// <summary>Cầu nối chuẩn IDamageable cho đòn đánh của PlayerController (main).</summary>
    public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
    {
        bool hit = TakeDamage(amount, attackerPosition);
        if (hit && knockbackSystem != null && !isDead && knockbackForce > 0f)
        {
            knockbackSystem.ApplyKnockback(attackerPosition);
        }
        return hit;
    }

    /// <summary>Gây sát thương. Trả về true nếu gây được damage (không phải dead).</summary>
    public bool TakeDamage(int amount, Vector2 hitPoint = default)
    {
        // Cầu nối chuẩn: nếu gắn trên Player.prefab (có PlayerHealth), chuyển trực tiếp thành sát thương tim!
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            return playerHealth.TakeHeartDamage(Mathf.Max(1, amount), hitPoint == default ? (Vector2?)null : hitPoint);
        }

        if (isDead || amount <= 0 || (knockbackSystem != null && knockbackSystem.IsInvincible))
            return false;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnDamageTaken?.Invoke(amount, hitPoint);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }

        return true;
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void SetMaxHealth(int max, bool refillFull = true)
    {
        maxHealth = Mathf.Max(1, max);
        if (refillFull) currentHealth = maxHealth;
        else currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        isDead = true;
        OnDeath?.Invoke();
        if (destroyOnDeath) Destroy(gameObject, 1.5f);
    }

    public void Revive()
    {
        isDead = false;
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnRevive?.Invoke();
    }
}
