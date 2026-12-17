using System.Collections;
using UnityEngine;

public class SpikeHazard : MonoBehaviour
{
    [Header("Sát thương & Hồi chiêu")]
    public int damage = 1;
    public float hitCooldown = 0.6f; // Tránh trừ máu liên tục nhiều lần trong 1 lần chạm

    [Header("Cấu hình Hất lùi (Tối ưu cho PPU = 64)")]
    public float knockbackForce = 6f;       // Lực đẩy vừa tầm lòng ống khói
    public float knockbackUpward = 4.5f;    // Lực nảy lên trên để tách khỏi mũi gai
    public float knockbackDuration = 0.15f; // Thời gian giữ lực đẩy (chống PlayerMovement ghi đè)

    private float lastHitTime = -10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Đề phòng trường hợp Player vẫn kẹt trong vùng gai sau khi hết hitCooldown
        TryHitPlayer(other);
    }

    private void TryHitPlayer(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - lastHitTime < hitCooldown) return;

        lastHitTime = Time.time;

        PlayerHealth ph = other.GetComponent<PlayerHealth>() ?? other.GetComponentInParent<PlayerHealth>();
        if (ph != null) ph.TakeHeartDamage(Mathf.Max(1, damage), transform.position);
        else other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        // 2. Xử lý hất lùi vật lý
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Xác định hướng đẩy ngang: luôn đẩy ra xa tâm cụm gai (tránh đẩy thẳng đứng tại chỗ)
            float dirX = other.transform.position.x - transform.position.x;
            if (Mathf.Abs(dirX) < 0.05f)
            {
                // Nếu tâm trùng nhau, đẩy ngược hướng mặt nhân vật đang quay
                dirX = -Mathf.Sign(other.transform.localScale.x);
            }
            else
            {
                dirX = Mathf.Sign(dirX);
            }

            Vector2 knockVelocity = new Vector2(dirX * knockbackForce, knockbackUpward);
            StartCoroutine(ApplyKnockbackRoutine(rb, knockVelocity));
        }
    }

    private IEnumerator ApplyKnockbackRoutine(Rigidbody2D rb, Vector2 knockVelocity)
    {
        float timer = 0f;
        while (timer < knockbackDuration && rb != null)
        {
            // Duy trì vận tốc hất lùi trong 0.15s đầu để thắng được lệnh gán linearVelocity của Player
            rb.linearVelocity = new Vector2(knockVelocity.x, rb.linearVelocity.y > 0 ? rb.linearVelocity.y : knockVelocity.y);
            knockVelocity.x = Mathf.Lerp(knockVelocity.x, 0f, Time.fixedDeltaTime * 8f);

            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }
}