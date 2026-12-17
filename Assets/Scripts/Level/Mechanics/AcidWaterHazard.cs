using UnityEngine;

/// <summary>Hồ nước axit Cống Ngầm: rút 1 tim mỗi 0.65s và bật lùi về điểm an toàn gần nhất.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public class AcidWaterHazard : MonoBehaviour
{
    [SerializeField] private float heartDamage = 1f;
    [SerializeField] private float damageCooldown = 0.65f;
    private float nextDamageTime;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextDamageTime) return;
        PlayerHealth ph = other.GetComponent<PlayerHealth>() ?? other.GetComponentInParent<PlayerHealth>();
        if (ph == null || ph.IsDead) return;

        nextDamageTime = Time.time + damageCooldown;
        ph.TakeHeartDamage(heartDamage, other.transform.position + Vector3.down);

        SlumPlayerHelper helper = ph.GetComponent<SlumPlayerHelper>();
        if (helper != null && helper.HasSafePoint && !ph.IsDead)
        {
            ph.transform.position = helper.LastSafePosition + Vector3.up * 0.4f;
            Rigidbody2D rb = ph.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }
}
