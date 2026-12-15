using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(HealthSystem), typeof(KnockbackSystem))]
public class PlayerController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerData data;

    [Header("References")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActionAsset;

    [Header("Ladder")]
    [SerializeField] private float climbSpeed = 4f;

    private Rigidbody2D rb;
    private HealthSystem healthSystem;
    private KnockbackSystem knockbackSystem;
    private PlayerCombat playerCombat;
    private InputActionMap playerMap;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction attackAction;
    private Vector2 moveInput;
    private readonly HashSet<LadderClimbZone> ladderZones = new HashSet<LadderClimbZone>();
    private bool isGrounded;
    private bool isClimbing;
    private float gravityScaleBeforeClimbing;
    private bool facingRight;
    private bool isDead;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int VelocityY = Animator.StringToHash("VelocityY");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int Dead = Animator.StringToHash("Dead");

    public bool IsGrounded => isGrounded;
    public bool IsClimbing => isClimbing;
    public bool FacingRight => facingRight;
    public bool IsDead => isDead;
    public HealthSystem Health => healthSystem;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        knockbackSystem = GetComponent<KnockbackSystem>();
        playerCombat = GetComponent<PlayerCombat>();

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        facingRight = transform.localScale.x >= 0f;
    }

    private void OnEnable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDamageTaken.AddListener(OnDamaged);
            healthSystem.OnDeath.AddListener(OnDied);
        }

        if (inputActionAsset == null)
        {
            Debug.LogWarning("Player input actions are not assigned; direct keyboard controls will be used.", this);
            return;
        }

        playerMap = inputActionAsset.FindActionMap("Player", throwIfNotFound: false);
        if (playerMap == null)
        {
            Debug.LogError("The assigned InputActionAsset has no Player action map.", this);
            return;
        }

        moveAction = playerMap.FindAction("Move", throwIfNotFound: false);
        jumpAction = playerMap.FindAction("Jump", throwIfNotFound: false);
        attackAction = playerMap.FindAction("Attack", throwIfNotFound: false);

        if (jumpAction != null) jumpAction.performed += OnJump;
        if (attackAction != null) attackAction.performed += OnAttack;
        playerMap.Enable();
    }

    private void OnDisable()
    {
        StopClimbing();
        ladderZones.Clear();

        if (healthSystem != null)
        {
            healthSystem.OnDamageTaken.RemoveListener(OnDamaged);
            healthSystem.OnDeath.RemoveListener(OnDied);
        }

        if (jumpAction != null) jumpAction.performed -= OnJump;
        if (attackAction != null) attackAction.performed -= OnAttack;
        if (playerMap != null) playerMap.Disable();
    }

    private void Start()
    {
        if (data == null)
        {
            Debug.LogError("PlayerData is not assigned; movement and combat will use fallback values.", this);
            return;
        }

        healthSystem.SetMaxHealth(data.maxHealth);
        knockbackSystem.Configure(
            data.knockbackForce,
            data.knockbackDuration,
            data.invincibilityDuration
        );
    }

    private void Update()
    {
        if (isDead) return;

        UpdateGrounded();
        ReadMovement();

        if (Keyboard.current != null)
        {
            if (jumpAction == null && Keyboard.current.spaceKey.wasPressedThisFrame)
                PerformJump();

            if (Keyboard.current.jKey.wasPressedThisFrame)
                PerformAttack();
        }

        if (!knockbackSystem.IsKnockedBack)
        {
            if (moveInput.x > 0.1f && !facingRight) Flip();
            else if (moveInput.x < -0.1f && facingRight) Flip();
        }

        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        if (isDead || knockbackSystem.IsKnockedBack)
        {
            StopClimbing();
            return;
        }

        float speed = data != null ? data.moveSpeed : 7f;
        if (!isClimbing && ladderZones.Count > 0 && Mathf.Abs(moveInput.y) > 0.1f)
            StartClimbing();

        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(moveInput.x * speed, moveInput.y * climbSpeed);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
    }

    private void UpdateGrounded()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        float radius = data != null ? data.groundCheckRadius : 0.2f;
        LayerMask groundLayer = data != null ? data.groundLayer : Physics2D.DefaultRaycastLayers;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer);
    }

    private void ReadMovement()
    {
        moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        if (Keyboard.current == null) return;

        if (Mathf.Approximately(moveInput.x, 0f))
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveInput.x = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveInput.x = 1f;
        }

        if (Mathf.Approximately(moveInput.y, 0f))
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                moveInput.y = 1f;
            else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                moveInput.y = -1f;
        }
    }

    private void OnJump(InputAction.CallbackContext context) => PerformJump();
    private void OnAttack(InputAction.CallbackContext context) => PerformAttack();

    public void PerformJump()
    {
        if (isDead || knockbackSystem.IsKnockedBack) return;

        if (isClimbing)
        {
            StopClimbing();
            float ladderJumpForce = data != null ? data.jumpForce : 12f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ladderJumpForce);
            return;
        }

        if (isGrounded)
        {
            float jumpForce = data != null ? data.jumpForce : 12f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        LadderClimbZone zone = other.GetComponent<LadderClimbZone>();
        if (zone != null) ladderZones.Add(zone);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        LadderClimbZone zone = other.GetComponent<LadderClimbZone>();
        if (zone != null && ladderZones.Remove(zone) && ladderZones.Count == 0)
            StopClimbing();
    }

    private void StartClimbing()
    {
        isClimbing = true;
        gravityScaleBeforeClimbing = rb.gravityScale;
        rb.gravityScale = 0f;
    }

    private void StopClimbing()
    {
        if (!isClimbing) return;

        isClimbing = false;
        if (rb != null) rb.gravityScale = gravityScaleBeforeClimbing;
    }

    public void PerformAttack()
    {
        if (isDead || playerCombat == null || !playerCombat.TryAttack()) return;
        if (animator != null) animator.SetTrigger(Attack);
    }

    private void OnDamaged(int amount, Vector2 hitPoint)
    {
        if (animator != null) animator.SetTrigger(Hurt);

#if UNITY_EDITOR
        Debug.LogWarning(
            $"Player took {amount} damage at {hitPoint}. Call stack:\n{new System.Diagnostics.StackTrace(1, true)}",
            this
        );
#endif
    }

    private void OnDied()
    {
        isDead = true;
        StopClimbing();
        rb.linearVelocity = Vector2.zero;
        if (animator != null) animator.SetBool(Dead, true);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        transform.localScale = new Vector3(facingRight ? 1f : -1f, 1f, 1f);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat(MoveX, Mathf.Abs(moveInput.x));
        animator.SetBool(Grounded, isGrounded);
        animator.SetFloat(VelocityY, rb.linearVelocity.y);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        float radius = data != null ? data.groundCheckRadius : 0.2f;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, radius);
    }
}
