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

        // 1. Trừ máu nhân vật (gọi hàm nhận sát thương từ script PlayerHealth của bạn nếu có)
        // other.GetComponent<PlayerHealth>()?.TakeDamage(damage);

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