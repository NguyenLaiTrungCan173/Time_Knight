using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private Vector2 respawnPoint = new Vector2(12.0f, 6.2f);
    [SerializeField] private int damageHearts = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null) return;

        PlayerHealth ph = other.GetComponent<PlayerHealth>() ?? other.GetComponentInParent<PlayerHealth>();
        if (ph != null && !ph.IsDead)
        {
            ph.TakeHeartDamage(Mathf.Max(1, damageHearts), transform.position, applyKnockback: false);
            if (ph.IsDead) return;
        }

        if (other.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
        }

        other.transform.position = respawnPoint;
    }
}