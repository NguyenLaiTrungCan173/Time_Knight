using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CogwheelMover : MonoBehaviour
{
    [Header("Tốc độ xoay (độ / giây)")]
    [Tooltip("Số âm: quay cùng chiều kim đồng hồ | Số dương: quay ngược chiều kim đồng hồ")]
    [SerializeField] private float angularSpeed = -40f;

    [Header("Hiệu ứng kéo nhân vật khi bám vào vành răng")]
    [SerializeField] private bool affectPlayerSlide = true;
    [SerializeField] private float tangentialPullFactor = 0.035f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        rb.MoveRotation(rb.rotation + angularSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!affectPlayerSlide || !collision.collider.CompareTag("Player")) return;

        if (collision.collider.TryGetComponent<Rigidbody2D>(out var playerRb))
        {
            // Xác định nhân vật đang bám ở mép trái (-1) hay mép phải (+1) của bánh răng
            float side = Mathf.Sign(collision.transform.position.x - transform.position.x);

            // Chiều vận tốc tiếp tuyến theo trục Y tại điểm bám
            float verticalDrag = side * angularSpeed * tangentialPullFactor;
            playerRb.linearVelocity = new Vector2(
                playerRb.linearVelocity.x,
                playerRb.linearVelocity.y + verticalDrag * Time.fixedDeltaTime * 50f
            );
        }
    }
}