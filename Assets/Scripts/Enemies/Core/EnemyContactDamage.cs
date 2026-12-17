using UnityEngine;

/// <summary>
/// Gây sát thương khi Player chạm / va chạm với kẻ địch (mặc định 1 tim = 20 HP theo GDD).
/// Gắn trực tiếp lên object gốc có Rigidbody2D của kẻ địch để nhận đầy đủ cả OnCollision2D lẫn OnTrigger2D
/// (kể cả từ compound child collider như ContactHurtbox). Tự tôn trọng khung bất tử 0.6s của PlayerHealth.
/// </summary>
public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private float heartDamageOverride = -1f;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        if (enemyHealth == null) enemyHealth = GetComponentInParent<EnemyHealth>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null) TryDamagePlayer(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision != null) TryDamagePlayer(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (enemyHealth != null && enemyHealth.IsDead) return;
        if (other == null) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null) playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        float hearts = heartDamageOverride > 0f
            ? heartDamageOverride
            : (enemyHealth != null && enemyHealth.Stats != null ? enemyHealth.Stats.contactHeartDamage : 1f);

        if (hearts <= 0f) return;
        playerHealth.TakeHeartDamage(hearts, transform.position, applyKnockback: true);
    }
}
