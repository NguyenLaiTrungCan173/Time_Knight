using UnityEngine;

/// <summary>
/// Scrap spike hazard that knocks the player back or returns them to the nearest safe checkpoint.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class HazardSpikes : MonoBehaviour
{
    [Header("Sát thương")]
    [SerializeField] private bool dealDamage = true;
    [Tooltip("Số tim sát thương gây ra mỗi lần chạm gai (1 tim = 20 HP).")]
    [SerializeField] private float heartDamage = 1f;

    [Header("Đẩy lùi / Đưa về điểm an toàn")]
    [SerializeField] private float knockbackUp = 20f;
    [SerializeField] private float knockbackHorizontal = 12f;
    [SerializeField] private Transform safeRespawnOverride;
    [SerializeField] private bool respawnAtSafePoint = true;

    private float lastTriggerTime = -10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider2D other)
    {
        if (Time.time - lastTriggerTime < 0.35f) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null && health.IsDead) return;

        lastTriggerTime = Time.time;

        if (dealDamage && health != null && heartDamage > 0f)
        {
            // Không dùng knockback mặc định của PlayerHealth vì HazardSpikes tự xử lý teleport / knockback bên dưới
            bool hitApplied = health.TakeHeartDamage(heartDamage, transform.position, applyKnockback: false);
            if (!hitApplied && !respawnAtSafePoint) return;

            // Nếu chạm gai dẫn tới hết máu -> để PlayerHealth tự xử lý hồi sinh tại Checkpoint
            if (health.IsDead) return;
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (respawnAtSafePoint)
        {
            SlumPlayerHelper helper = player.GetComponent<SlumPlayerHelper>();
            if (safeRespawnOverride != null)
            {
                player.transform.position = safeRespawnOverride.position;
            }
            else if (helper != null && helper.HasSafePoint)
            {
                player.transform.position = helper.LastSafePosition;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        if (rb != null)
        {
            float dir = player.transform.position.x >= transform.position.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * knockbackHorizontal, knockbackUp);
        }
    }
}
