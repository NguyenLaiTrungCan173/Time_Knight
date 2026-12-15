using UnityEngine;

public class BossSmokeProjectile : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float lifeTime = 0.5f;
    [SerializeField] private Vector2 knockbackForce = new Vector2(7.5f, 2.5f);

    private bool hasHit = false;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        if (collision.CompareTag("Player"))
        {
            hasHit = true;
            collision.gameObject.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

            Rigidbody2D playerRb = collision.GetComponentInParent<Rigidbody2D>();
            if (playerRb != null)
            {
                float dir = Mathf.Sign(transform.lossyScale.x);
                playerRb.linearVelocity = new Vector2(dir * knockbackForce.x, knockbackForce.y);
            }
        }
    }
}