using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private Vector2 respawnPoint = new Vector2(12.0f, 6.2f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
        }

        other.transform.position = respawnPoint;
    }
}