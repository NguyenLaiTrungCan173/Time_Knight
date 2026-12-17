using UnityEngine;

/// <summary>
/// Sóng xung kích chạy dọc mặt sàn đấu trường khi Boss Golem Phế Thải đập tay xuống đất (GDD Phần 5).
/// Sử dụng sprite/animation golem_attack_1_vfx.aseprite, gây 1 tim sát thương khi chạm Player.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class GolemShockwave : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 2.4f;
    [SerializeField] private float heartDamage = 1f;
    [SerializeField] private LayerMask groundLayer = 1 << 8;

    private BoxCollider2D boxCol;
    private int moveDir = 1;
    private float age;
    private bool initialized;

    public void Initialize(int direction, float moveSpeed = 15f, float maxLifetime = 2.4f, float hearts = 1f)
    {
        moveDir = direction >= 0 ? 1 : -1;
        speed = moveSpeed;
        lifetime = maxLifetime;
        heartDamage = hearts;
        initialized = true;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * moveDir;
        transform.localScale = s;
    }

    private void Awake()
    {
        boxCol = GetComponent<BoxCollider2D>();
        if (boxCol != null) boxCol.isTrigger = true;
    }

    private void Update()
    {
        if (!initialized) return;

        float step = speed * Time.deltaTime;
        // Dừng lại nếu đụng tường hai bên đấu trường (raycast từ tâm collider để không bị chạm sàn khi sprite lệch pivot)
        Vector2 rayOrigin = boxCol != null
            ? (Vector2)boxCol.bounds.center
            : (Vector2)transform.position + new Vector2(0f, 4.9f);
        if (Physics2D.Raycast(rayOrigin, new Vector2(moveDir, 0f), step + 1.2f, groundLayer).collider != null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += new Vector3(moveDir * step, 0f, 0f);
        age += Time.deltaTime;
        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    private void TryHitPlayer(Collider2D other)
    {
        if (other == null) return;
        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph == null) ph = other.GetComponentInParent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeHeartDamage(heartDamage, transform.position, applyKnockback: true);
        }
    }
}
