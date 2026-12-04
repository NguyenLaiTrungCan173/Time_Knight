using UnityEngine;

/// <summary>
/// Đạn ma thuật bánh răng thời gian do Boss triệu hồi.
/// </summary>
public class TemporalProjectile : MonoBehaviour
{
    private Vector2 direction;
    private float speed = 8f;
    private int damage = 20;
    private float lifetime = 5f;

    public void Initialize(Vector2 dir, float spd = 8f, int dmg = 20)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        transform.Rotate(0, 0, 360f * Time.deltaTime); // Xoay bánh răng
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var hp = other.GetComponent<HealthSystem>();
            if (hp != null) hp.TakeDamage(damage, transform.position);

            var knock = other.GetComponent<KnockbackSystem>();
            if (knock != null) knock.ApplyKnockback(transform.position, 6f);

            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
