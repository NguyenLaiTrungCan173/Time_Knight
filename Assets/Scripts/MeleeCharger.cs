using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class MeleeCharger : MonoBehaviour
{
    [Header("1. Tầm phát hiện & Tốc độ lao")]
    [Tooltip("Bán kính phát hiện Player để bắt đầu lao tới")]
    [SerializeField] private float detectRange = 10f;
    [Tooltip("Cự ly dừng lại và tung đòn cận chiến")]
    [SerializeField] private float attackRange = 1.6f;
    [Tooltip("Tốc độ chạy/lao tới mục tiêu")]
    [SerializeField] private float chaseSpeed = 5.5f;

    [Header("2. Kiểm tra mép vực (tránh lao xuống hố)")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckDistance = 0.8f;
    [SerializeField] private LayerMask groundLayer;

    [Header("3. Đòn đánh cận chiến")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float hitRadius = 0.9f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 2f);

    [Header("4. Khớp nhịp Animation đánh (giây)")]
    [Tooltip("Thời gian vung tay trước khi gây sát thương")]
    [SerializeField] private float hitDelay = 0.25f;
    [Tooltip("Thời gian thu đòn sau khi chém xong")]
    [SerializeField] private float recoveryDuration = 0.35f;
    [Tooltip("Thời gian hồi giữa 2 lần đánh liên tiếp")]
    [SerializeField] private float attackCooldown = 1.0f;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform playerTransform;
    private float initialScaleX;
    private float cooldownTimer;
    private bool isAttacking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (playerTransform == null) return;

        // Đang trong động tác chém thì đứng yên tại chỗ
        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            animator.SetBool("IsMoving", false);
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // 1. Đã áp sát trong tầm chém -> Dừng và tung đòn
        if (distanceToPlayer <= attackRange)
        {
            FacePlayer();
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            animator.SetBool("IsMoving", false);

            if (cooldownTimer <= 0f)
            {
                StartCoroutine(MeleeAttackRoutine());
            }
        }
        // 2. Trong tầm phát hiện -> Lao về phía Player
        else if (distanceToPlayer <= detectRange)
        {
            FacePlayer();

            if (HasGroundAhead())
            {
                float dir = Mathf.Sign(transform.localScale.x);
                rb.linearVelocity = new Vector2(dir * chaseSpeed, rb.linearVelocity.y);
                animator.SetBool("IsMoving", true);
            }
            else
            {
                // Dừng lại nếu phía trước hết nền đất
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                animator.SetBool("IsMoving", false);
            }
        }
        // 3. Ngoài tầm -> Đứng yên canh gác
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            animator.SetBool("IsMoving", false);
        }
    }

    private IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");

        // Animation Event sẽ tự gọi DealMeleeDamage() ở giữa clip;
        // Coroutine chỉ giữ trạng thái khóa di chuyển cho hết tổng thời lượng clip đánh
        yield return new WaitForSeconds(hitDelay + recoveryDuration);

        isAttacking = false;
        cooldownTimer = attackCooldown;
    }

    // Đổi từ private sang public để gắn vào Animation Event
    public void DealMeleeDamage()
    {
        if (attackPoint == null) return;

        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, hitRadius, playerLayer);
        if (hit != null && hit.CompareTag("Player"))
        {
            hit.gameObject.SendMessageUpwards("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);

            Rigidbody2D playerRb = hit.GetComponentInParent<Rigidbody2D>();
            if (playerRb != null)
            {
                float dir = Mathf.Sign(transform.localScale.x);
                playerRb.linearVelocity = new Vector2(dir * knockbackForce.x, knockbackForce.y);
            }
        }
    }

    private bool HasGroundAhead()
    {
        if (groundCheckPoint == null) return true;
        RaycastHit2D hit = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    private void FacePlayer()
    {
        float dir = playerTransform.position.x >= transform.position.x ? 1f : -1f;
        Vector3 scale = transform.localScale;
        scale.x = initialScaleX * dir;
        transform.localScale = scale;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isAttacking = false;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        // Vòng vàng: tầm phát hiện lao tới
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        // Vòng xanh dương: khoảng cách dừng để bắt đầu chém
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Vòng đỏ: vùng gây sát thương của đòn chém
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, hitRadius);
        }

        // Tia xanh lá: kiểm tra đất phía trước chân
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);
        }
    }
}