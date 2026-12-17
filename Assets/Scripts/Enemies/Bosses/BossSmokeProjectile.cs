using UnityEngine;

public class BossSmokeProjectile : MonoBehaviour
{
    [Tooltip("Sát thương tính theo số tim (GDD Boss 2: 2 tim = 40 HP)")]
    [SerializeField] private int damageHearts = 2;
    [SerializeField] private float lifeTime = 0.85f;
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private Vector2 knockbackForce = new Vector2(7.5f, 2.5f);

    private bool hasHit = false;
    private float moveDir = 1f;

    private void Start()
    {
        moveDir = transform.lossyScale.x < 0f ? -1f : 1f;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (moveSpeed > 0.01f)
        {
            transform.position += new Vector3(moveDir * moveSpeed * Time.deltaTime, 0f, 0f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        PlayerHealth ph = collision.GetComponent<PlayerHealth>() ?? collision.GetComponentInParent<PlayerHealth>();
        if (ph != null && !ph.IsDead)
        {
            hasHit = true;
            ph.TakeHeartDamage(Mathf.Max(1, damageHearts), transform.position);

            Rigidbody2D playerRb = collision.GetComponentInParent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = new Vector2(moveDir * knockbackForce.x, knockbackForce.y);
            }
        }
    }
}