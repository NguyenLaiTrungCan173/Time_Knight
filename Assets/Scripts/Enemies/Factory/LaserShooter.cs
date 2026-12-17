using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TimedLaserShooter : MonoBehaviour
{
    [Header("1. Tham chiếu tia Laser")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject laserBeamObject;
    [SerializeField] private SpriteRenderer laserSpriteRenderer;

    [Header("2. Phạm vi & Chu kỳ tấn công")]
    [Tooltip("Bán kính phát hiện Player để bắt đầu chu kỳ bắn")]
    [SerializeField] private float attackRange = 14f;
    [Tooltip("Bật nếu muốn quái tự quay mặt về phía Player trước khi bắn")]
    [SerializeField] private bool autoFacePlayer = true;
    [Tooltip("Thời gian nghỉ giữa các lần bắn (giây)")]
    [SerializeField] private float shootInterval = 3f;
    [Tooltip("Độ trễ phát bắn đầu tiên khi Player vừa bước vào tầm (giây)")]
    [SerializeField] private float initialDelay = 0.4f;

    [Header("3. Độ dài & Sát thương tia Laser")]
    [Tooltip("Chiều dài tia laser (đặt 30 - 50 để bắn xuyên tới cuối map)")]
    [SerializeField] private float laserLength = 40f;
    [Tooltip("Độ dày vùng sát thương theo trục dọc (khớp bề rộng chùm tia)")]
    [SerializeField] private float laserThickness = 0.5f;
    [SerializeField] private int laserDamage = 1;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 0f);

    private Animator animator;
    private Transform playerTransform;
    private float timer;
    private float initialScaleX;
    private bool isAttacking;
    private bool isFiring;
    private bool hasDamagedThisShot;
    private bool wasPlayerInRange;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        initialScaleX = Mathf.Abs(transform.localScale.x);
        timer = initialDelay;

        if (laserBeamObject != null)
        {
            if (laserSpriteRenderer == null)
                laserSpriteRenderer = laserBeamObject.GetComponent<SpriteRenderer>();

            laserBeamObject.SetActive(false);
        }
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
        if (playerTransform == null) return;

        // 1. Kiểm tra Player có nằm trong phạm vi tấn công hay không
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        bool isPlayerInRange = distanceToPlayer <= attackRange;

        if (isPlayerInRange)
        {
            // Khi Player vừa bước vào vùng: đặt lại độ trễ nhịp đầu tiên
            if (!wasPlayerInRange && !isAttacking)
            {
                timer = initialDelay;
            }

            if (!isAttacking)
            {
                if (autoFacePlayer)
                {
                    FacePlayer();
                }

                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    isAttacking = true;
                    animator.SetTrigger("Attack");
                }
            }
        }
        else if (!isAttacking)
        {
            // Player rời khỏi tầm thì reset bộ đếm để lần sau vào lại không bắn ngay lập tức
            timer = initialDelay;
        }

        wasPlayerInRange = isPlayerInRange;

        // 2. Khi tia laser đang bật: quét vùng sát thương thẳng tới cuối map
        // Quét vùng sát thương khi tia laser đang bật
        if (isFiring && !hasDamagedThisShot && firePoint != null)
        {
            float facingDir = Mathf.Sign(transform.localScale.x);
            Vector2 dir = new Vector2(facingDir, 0f);
            Vector2 boxSize = new Vector2(0.2f, laserThickness);

            RaycastHit2D hit = Physics2D.BoxCast(firePoint.position, boxSize, 0f, dir, laserLength, playerLayer);
            if (hit.collider != null)
            {
                Debug.Log($"[Laser] Chạm vào object: {hit.collider.name} | Tag: {hit.collider.tag}");

                if (hit.collider.CompareTag("Player") || hit.collider.GetComponentInParent<PlayerController>() != null)
                {
                    hasDamagedThisShot = true;

                    PlayerHealth ph = hit.collider.GetComponent<PlayerHealth>() ?? hit.collider.GetComponentInParent<PlayerHealth>();
                    if (ph != null)
                    {
                        ph.TakeHeartDamage(Mathf.Max(1, laserDamage), transform.position);
                    }
                    else
                    {
                        hit.collider.gameObject.SendMessageUpwards("TakeDamage", laserDamage, SendMessageOptions.DontRequireReceiver);
                    }

                    Rigidbody2D playerRb = hit.collider.GetComponentInParent<Rigidbody2D>();
                    if (playerRb != null)
                    {
                        playerRb.linearVelocity = new Vector2(facingDir * knockbackForce.x, knockbackForce.y);
                    }
                }
            }
        }
    }

    private void FacePlayer()
    {
        float dir = playerTransform.position.x >= transform.position.x ? 1f : -1f;
        Vector3 scale = transform.localScale;
        scale.x = initialScaleX * dir;
        transform.localScale = scale;
    }

    // Gắn Animation Event tại Frame 5 (index 4) của clip Elite2_LaserAttack
    public void StartLaser()
    {
        isFiring = true;
        hasDamagedThisShot = false;

        if (laserBeamObject == null) return;

        if (laserSpriteRenderer != null && laserSpriteRenderer.sprite != null)
        {
            float baseWidth = laserSpriteRenderer.sprite.bounds.size.x;
            if (baseWidth > 0.001f)
            {
                Vector3 scale = laserBeamObject.transform.localScale;
                scale.x = laserLength / baseWidth;
                laserBeamObject.transform.localScale = scale;
            }
        }

        laserBeamObject.SetActive(true);
    }

    // Gắn Animation Event tại Frame 7 (index 6)
    public void StopLaser()
    {
        isFiring = false;
        if (laserBeamObject != null)
            laserBeamObject.SetActive(false);
    }

    // Gắn Animation Event tại Frame 8 (index 7 - frame cuối)
    public void OnAttackFinished()
    {
        StopLaser();
        isAttacking = false;
        timer = shootInterval;
    }

    private void OnDisable()
    {
        StopLaser();
    }

    // Vẽ vòng tròn tầm tấn công màu cam trong cửa sổ Scene để dễ canh chỉnh
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}