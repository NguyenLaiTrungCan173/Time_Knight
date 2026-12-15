using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("1. Di chuyển & Nhảy cơ bản")]
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float jumpForce = 16f;
    [SerializeField] private float coyoteTime = 0.12f;

    [Header("2. Bám & Bật tường (WallJumpable)")]
    [SerializeField] private float maxWallSlideSpeed = 2.0f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10.5f, 15.5f);
    [SerializeField] private float wallJumpLockDuration = 0.16f;
    [SerializeField] private float wallCoyoteTime = 0.15f;

    [Header("3. Bám & Xoay theo nan bánh răng / Thanh sắt (IronBar)")]
    [SerializeField] private float barClimbSpeed = 4.8f;
    [SerializeField] private Vector2 barJumpForce = new Vector2(10.0f, 14.5f);
    [SerializeField] private Vector2 barCheckSize = new Vector2(0.6f, 1.1f);

    [Header("4. Điểm & Layer kiểm tra va chạm")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float checkRadius = 0.22f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallJumpLayer;
    [SerializeField] private LayerMask ironBarLayer;

    private Rigidbody2D rb;
    private float defaultGravity;
    private float inputX;
    private float inputY;
    private float facingDir = 1f;

    private bool isGrounded;
    private bool isTouchingWallFront;
    private bool isTouchingWallBack;
    private bool isWallSliding;
    private bool isGrabbingBar;

    private float coyoteCounter;
    private float wallCoyoteCounter;
    private float lastWallDir;
    private float wallJumpLockCounter;
    private float barRegrabCooldown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;
    }

    private void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");

        if (coyoteCounter > 0f) coyoteCounter -= Time.deltaTime;
        if (wallCoyoteCounter > 0f) wallCoyoteCounter -= Time.deltaTime;
        if (wallJumpLockCounter > 0f) wallJumpLockCounter -= Time.deltaTime;
        if (barRegrabCooldown > 0f) barRegrabCooldown -= Time.deltaTime;

        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if (isGrounded) coyoteCounter = coyoteTime;

        // Kiểm tra chạm vách tường ở cả phía trước và phía sau nhân vật
        if (wallCheck != null)
        {
            Vector2 frontPos = wallCheck.position;
            Vector2 backPos = new Vector2(transform.position.x - (wallCheck.position.x - transform.position.x), wallCheck.position.y);

            isTouchingWallFront = Physics2D.OverlapCircle(frontPos, checkRadius, wallJumpLayer);
            isTouchingWallBack = Physics2D.OverlapCircle(backPos, checkRadius, wallJumpLayer);
        }

        if (isTouchingWallFront)
        {
            wallCoyoteCounter = wallCoyoteTime;
            lastWallDir = facingDir;
        }
        else if (isTouchingWallBack)
        {
            wallCoyoteCounter = wallCoyoteTime;
            lastWallDir = -facingDir;
        }

        HandleIronBar();

        if (!isGrabbingBar)
        {
            bool touchingAnyWall = isTouchingWallFront || isTouchingWallBack;
            isWallSliding = !isGrounded && touchingAnyWall && rb.linearVelocity.y < 0f;

            bool jumpPressed = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumpPressed)
            {
                if (coyoteCounter > 0f)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    coyoteCounter = 0f;
                }
                else if (wallCoyoteCounter > 0f && !isGrounded)
                {
                    float jumpDir = -lastWallDir;
                    facingDir = jumpDir;
                    transform.localScale = new Vector3(facingDir, 1f, 1f);
                    wallJumpLockCounter = wallJumpLockDuration;
                    wallCoyoteCounter = 0f;
                    rb.linearVelocity = new Vector2(jumpDir * wallJumpForce.x, wallJumpForce.y);
                }
            }

            if (wallJumpLockCounter <= 0f && Mathf.Abs(inputX) > 0.1f && Mathf.Sign(inputX) != facingDir)
            {
                facingDir = Mathf.Sign(inputX);
                transform.localScale = new Vector3(facingDir, 1f, 1f);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isGrabbingBar)
        {
            Vector3 climbOffset = new Vector3(inputX, inputY, 0f).normalized * (barClimbSpeed * Time.fixedDeltaTime);
            transform.position += climbOffset;
            return;
        }

        if (wallJumpLockCounter <= 0f)
        {
            rb.linearVelocity = new Vector2(inputX * moveSpeed, rb.linearVelocity.y);
        }

        if (isWallSliding && rb.linearVelocity.y < -maxWallSlideSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxWallSlideSpeed);
        }
    }

    private void HandleIronBar()
    {
        Collider2D bar = Physics2D.OverlapBox(transform.position, barCheckSize, 0f, ironBarLayer);

        // Giữ W, Mũi tên Lên hoặc E để bám vào nan bánh răng / thanh sắt
        if (!isGrabbingBar && bar != null && barRegrabCooldown <= 0f &&
            (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.E)))
        {
            isGrabbingBar = true;
            isWallSliding = false;

            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
            transform.SetParent(bar.transform, true);
        }

        if (!isGrabbingBar) return;

        // Giữ người nhân vật luôn thẳng đứng trong khi nan bánh răng quay tròn
        transform.rotation = Quaternion.identity;

        if (bar == null)
        {
            ReleaseBar();
            return;
        }

        // Nhảy bật khỏi nan bánh răng bằng phím Space
        if (Input.GetButtonDown("Jump"))
        {
            ReleaseBar();

            if (Mathf.Abs(inputX) > 0.1f)
            {
                facingDir = Mathf.Sign(inputX);
                transform.localScale = new Vector3(facingDir, 1f, 1f);
            }

            wallJumpLockCounter = wallJumpLockDuration;
            rb.linearVelocity = new Vector2(facingDir * barJumpForce.x, barJumpForce.y);
        }
    }

    private void ReleaseBar()
    {
        isGrabbingBar = false;
        transform.SetParent(null, true);
        transform.rotation = Quaternion.identity;
        transform.localScale = new Vector3(facingDir, 1f, 1f);

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = defaultGravity;
        barRegrabCooldown = 0.22f;
    }
// Gọi hàm này khi Player chạm luồng hơi từ ống xả
    public void ApplySteamPush(float pushSpeedX, float lockDuration = 0.22f)
{
    if (isGrabbingBar)
    {
        ReleaseBar();
    }

    wallJumpLockCounter = lockDuration;
    // Giữ nguyên vận tốc Y hiện tại (không hất lên trời), chỉ đẩy mạnh theo trục X
    rb.linearVelocity = new Vector2(pushSpeedX, rb.linearVelocity.y);
}
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
            Vector2 backPos = new Vector2(transform.position.x - (wallCheck.position.x - transform.position.x), wallCheck.position.y);
            Gizmos.DrawWireSphere(backPos, checkRadius);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, barCheckSize);
    }
}