using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển ngang")]
    public float moveSpeed = 9f;
    public float groundAcceleration = 70f;
    public float airAcceleration = 45f;

    [Header("Nhảy kiểu Celeste")]
    public float jumpForce = 16f;
    [Range(0.1f, 1f)]
    public float jumpCutMultiplier = 0.5f;   // Cắt lực nhảy khi nhả Space sớm

    [Header("Trọng lực & Cảm giác trên không")]
    public float baseGravityScale = 3.2f;
    public float fallGravityMultiplier = 1.8f;
    public float apexGravityMultiplier = 0.5f;
    public float apexVelocityThreshold = 2f; // Vùng vận tốc gần 0 ở đỉnh nhảy
    public float maxFallSpeed = 20f;

    [Header("Hỗ trợ điều khiển (Forgiveness)")]
    public float coyoteTime = 0.12f;         // Cho phép nhảy sau khi vừa rời mép đất
    public float jumpBufferTime = 0.12f;     // Nhớ phím nhảy bấm trước khi chạm đất

    [Header("Ground Check")]
    public Transform groundCheck;            // Điểm kiểm tra dưới chân
    public float checkRadius = 0.2f;         // Bán kính kiểm tra
    public LayerMask groundLayer;            // Layer của mặt đất

    private Rigidbody2D rb;
    private float moveX;
    private bool isGrounded;

    private float coyoteCounter;
    private float jumpBufferCounter;
    private float jumpCooldownCounter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = baseGravityScale;
    }

    void Update()
    {
        ReadInput();
        UpdateTimers();
        HandleJump();
        FlipSprite();
    }

    void FixedUpdate()
    {
        CheckGround();
        ApplyHorizontalMovement();
        ApplyCelesteGravity();
    }

    private void ReadInput()
    {
        moveX = 0f;
        if (Keyboard.current == null) return;

        // 1. Nhận phím di chuyển A/D hoặc Mũi tên
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;

        // 2. Lưu Jump Buffer khi nhấn Space
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpBufferCounter = jumpBufferTime;
        }

        // 3. Nhả Space sớm khi đang bay lên -> cắt độ cao cú nhảy
        if (Keyboard.current.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    private void UpdateTimers()
    {
        if (jumpCooldownCounter > 0f)
        {
            jumpCooldownCounter -= Time.deltaTime;
        }

        if (isGrounded && jumpCooldownCounter <= 0f)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void HandleJump()
    {
        if (jumpBufferCounter > 0f && coyoteCounter > 0f && jumpCooldownCounter <= 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            jumpCooldownCounter = 0.1f; // Tránh kích hoạt lại trong lúc groundCheck chưa kịp tách khỏi sàn
        }
    }

    private void CheckGround()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        }
    }

    private void ApplyHorizontalMovement()
    {
        float targetSpeed = moveX * moveSpeed;
        float accel = isGrounded ? groundAcceleration : airAcceleration;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, accel * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    private void ApplyCelesteGravity()
    {
        // Ở đỉnh cú nhảy: giảm nhẹ trọng lực để dễ căn đáp xuống bệ
        if (!isGrounded && Mathf.Abs(rb.linearVelocity.y) < apexVelocityThreshold)
        {
            rb.gravityScale = baseGravityScale * apexGravityMultiplier;
        }
        // Đang rơi xuống: tăng trọng lực để rơi dứt khoát
        else if (rb.linearVelocity.y < 0f)
        {
            rb.gravityScale = baseGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = baseGravityScale;
        }

        // Giới hạn tốc độ rơi tối đa
        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }
    }

    private void FlipSprite()
    {
        if (moveX == 0f) return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (moveX > 0f ? 1f : -1f);
        transform.localScale = scale;
    }

    // Hiển thị vòng tròn dưới chân trong cửa sổ Scene để căn chỉnh dễ dàng
    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}
