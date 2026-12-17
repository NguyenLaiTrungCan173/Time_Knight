
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class LadderClimb : MonoBehaviour
{
    [Header("Climbing Settings")]
    public float climbSpeed = 3f;

    private Rigidbody2D rb;
    private Transform nearbyLadder;

    private float originalGravityScale;
    private float verticalInput;

    public bool IsClimbing { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravityScale = rb.gravityScale;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Thoát khỏi thang bằng Space
        if (IsClimbing &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StopClimbing();
            return;
        }

        // Đọc phím leo lên / xuống
        verticalInput = 0f;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            verticalInput = 1f;
        }
        else if (Keyboard.current.sKey.isPressed ||
                 Keyboard.current.downArrowKey.isPressed)
        {
            verticalInput = -1f;
        }

        // Bắt đầu leo khi ở gần thang và nhấn lên
        if (!IsClimbing &&
            nearbyLadder != null &&
            verticalInput > 0f)
        {
            StartClimbing();
        }
    }

    private void FixedUpdate()
    {
        if (!IsClimbing)
            return;

        // Khóa chuyển động ngang, chỉ cho leo dọc
        rb.linearVelocity = new Vector2(
            0f,
            verticalInput * climbSpeed
        );
    }

    private void StartClimbing()
    {
        IsClimbing = true;

        // Căn Player vào giữa thang
        rb.position = new Vector2(
            nearbyLadder.position.x,
            rb.position.y
        );

        // Tắt trọng lực khi leo
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void StopClimbing()
{
    IsClimbing = false;

    rb.gravityScale = originalGravityScale;

    rb.linearVelocity = new Vector2(
        rb.linearVelocity.x,
        0f
    );
}

    public void SetNearbyLadder(Transform ladder)
    {
        nearbyLadder = ladder;
    }

    public void ClearNearbyLadder(Transform ladder)
    {
        if (nearbyLadder == ladder)
        {
            nearbyLadder = null;

            if (IsClimbing)
            {
                StopClimbing();
            }
        }
    }

    private void OnDisable()
    {
        if (rb != null && IsClimbing)
        {
            StopClimbing();
        }
    }
}
