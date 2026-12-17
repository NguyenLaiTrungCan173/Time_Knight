using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class HydraulicPistonAnimator : MonoBehaviour
{
    [Header("1. Nhịp lệch pha (Chu kỳ 3 giây)")]
    [Range(0f, 1f)]
    [SerializeField] private float cycleOffset = 0f;
    [SerializeField] private float animSpeed = 1f;

    [Header("2. Cấu hình sát thương & Hồi sinh")]
    [Tooltip("BẬT: Chỉ hồi sinh khi bị piston ép sát vào tường/sàn. TẮT: Chạm đầu piston là hồi sinh ngay.")]
    [SerializeField] private bool requireWallCrush = false;
    [SerializeField] private LayerMask solidEnvironmentLayer;
    [SerializeField] private Transform fallbackRespawnPoint;

    private Animator anim;
    private Rigidbody2D rb;
    private BoxCollider2D boxCol;
    private float lastRespawnTime = -1f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();

        anim.updateMode = AnimatorUpdateMode.Fixed;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Start()
    {
        anim.speed = animSpeed;
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        anim.Play(stateInfo.fullPathHash, 0, cycleOffset);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time - lastRespawnTime < 0.25f) return; // Tránh kích hoạt lặp 2 lần liên tiếp

        if (!requireWallCrush)
        {
            // Chế độ 1: Chạm vào piston là rollback ngay
            RespawnPlayer(collision.transform);
            return;
        }

        // Chế độ 2: Kiểm tra xem hướng ép từ piston có đẩy nhân vật dính vào tường/sàn đối diện không
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // contact.normal hướng từ nhân vật vào piston -> hướng bị ép là -contact.normal
            Vector2 crushDir = -contact.normal.normalized;
            Bounds pBounds = collision.collider.bounds;
            float checkDist = Mathf.Max(pBounds.extents.x, pBounds.extents.y) + 0.15f;

            RaycastHit2D wallHit = Physics2D.Raycast(pBounds.center, crushDir, checkDist, solidEnvironmentLayer);
            if (wallHit.collider != null && wallHit.collider != boxCol)
            {
                RespawnPlayer(collision.transform);
                break;
            }
        }
    }

    private void RespawnPlayer(Transform player)
    {
        lastRespawnTime = Time.time;

        PlayerHealth ph = player.GetComponent<PlayerHealth>() ?? player.GetComponentInParent<PlayerHealth>();
        if (ph != null && !ph.IsDead)
        {
            ph.TakeHeartDamage(1f, transform.position, applyKnockback: false);
            if (ph.IsDead) return;
        }

        if (fallbackRespawnPoint == null)
        {
            Debug.LogWarning($"[{name}] Chưa kéo object vào ô Fallback Respawn Point!");
            return;
        }

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.position = fallbackRespawnPoint.position;
        }

        player.position = fallbackRespawnPoint.position;
        Physics2D.SyncTransforms();
    }
}