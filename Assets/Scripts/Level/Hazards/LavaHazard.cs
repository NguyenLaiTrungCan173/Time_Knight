using UnityEngine;

public class LavaHazard : MonoBehaviour
{
    [SerializeField] private Transform currentRespawnPoint; // Kéo Respawn_1 vào đây mặc định
    [SerializeField] private int damage = 1;

    public void SetRespawnPoint(Transform newPoint)
    {
        currentRespawnPoint = newPoint;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth ph = other.GetComponent<PlayerHealth>() ?? other.GetComponentInParent<PlayerHealth>();
        if (ph != null) ph.TakeHeartDamage(Mathf.Max(1, damage), transform.position);

        // 2. Triệt tiêu vận tốc rơi và đưa Player về bục an toàn gần nhất
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (currentRespawnPoint != null)
        {
            other.transform.position = currentRespawnPoint.position;
        }
    }
}