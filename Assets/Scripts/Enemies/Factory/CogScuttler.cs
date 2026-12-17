using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class CogScuttler : MonoBehaviour, IDamageable
{
    [Header("1. Chỉ số Máu & Sát thương")]
    [SerializeField] private int maxHealth = 90;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private int timeShardsReward = 15;
    [Tooltip("Thời gian cấm hồi máu (GDD: Rắn Cơ Khí = 5 giây, các quái khác = 0)")]
    [SerializeField] private float healBlockDuration = 0f;
    [SerializeField] private float disappearDuration = 0.35f;

    [Header("2. Thanh máu trên đầu (World Space UI)")]
    [SerializeField] private Transform healthBarCanvas;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private bool hideWhenFullHealth = false;

    [Header("3. Tầm phát hiện & Tầm ra đòn")]
    [Tooltip("Vòng vàng: Phát hiện Player để quay đầu theo dõi")]
    [SerializeField] private float sightRange = 4.0f;
    [Tooltip("Vòng cam: Player vào đủ gần tầm này quái mới tung đòn đánh")]
    [SerializeField] private float attackRange = 1.35f;
    [SerializeField] private float attackCooldown = 1.5f;
    [Tooltip("Tự động mở khóa trạng thái đánh nếu thiếu Animation Event")]
    [SerializeField] private float maxAttackDuration = 0.9f;
    [SerializeField] private bool facePlayerOnSight = true;
    [SerializeField] private LayerMask playerLayer;

    [Header("4. Hitbox đòn đánh (Frame chồm tới)")]
    [SerializeField] private Transform attackHitboxPoint;
    [SerializeField] private Vector2 attackBoxSize = new Vector2(1.1f, 0.8f);

    [Header("5. Phản hồi khi Player trúng đòn")]
    [SerializeField] private Vector2 knockbackForce = new Vector2(7f, 0f);
    [SerializeField] private float contactDamageCooldown = 0.8f;

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;

    private int currentHealth;
    private float cooldownTimer = 0f;
    private float contactTimer = 0f;
    private float attackFailsafeTimer = 0f;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isFacingRight = true;
    private Color originalColor;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bodyCollider = GetComponent<Collider2D>();

        AutoConfigureFactoryVariantStats();

        currentHealth = maxHealth;
        originalColor = spriteRenderer.color;
        isFacingRight = transform.localScale.x >= 0f;

        SyncHealthBarDirection();
        UpdateHealthBar();
    }

    private void AutoConfigureFactoryVariantStats()
    {
        string n = gameObject.name.ToLowerInvariant();
        if (n.Contains("snail"))
        {
            if (maxHealth <= 90) maxHealth = 95;
            timeShardsReward = 15;
        }
        else if (n.Contains("serpent") || n.Contains("snake"))
        {
            if (maxHealth <= 90) maxHealth = 110;
            timeShardsReward = 20;
            if (healBlockDuration <= 0f) healBlockDuration = 5f;
        }
        else if (n.Contains("oil") || n.Contains("slime"))
        {
            if (maxHealth <= 90) maxHealth = 110;
            timeShardsReward = 18;
        }
    }

    private void Update()
    {
        if (isDead) return;

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        if (contactTimer > 0f) contactTimer -= Time.deltaTime;

        // Tự động mở khóa nếu animation đánh chạy quá thời gian mà chưa gọi OnAttackFinished
        if (isAttacking)
        {
            attackFailsafeTimer -= Time.deltaTime;
            if (attackFailsafeTimer <= 0f)
            {
                isAttacking = false;
            }
            return;
        }

        // 1. Kiểm tra tầm phát hiện (Vòng vàng) -> Quay đầu nhìn theo Player
        Collider2D playerInSight = Physics2D.OverlapCircle(transform.position, sightRange, playerLayer);
        if (playerInSight == null) return;

        if (facePlayerOnSight)
        {
            FaceTarget(playerInSight.transform.position.x);
        }

        // 2. Chỉ tung đòn khi Player bước vào tầm đánh thực tế (Vòng cam)
        float distanceToPlayer = Vector2.Distance(transform.position, playerInSight.transform.position);
        if (distanceToPlayer <= attackRange && cooldownTimer <= 0f)
        {
            StartAttack();
        }
    }

    public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
    {
        if (isDead || amount <= 0) return false;
        TakeDamage(amount);
        return true;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StopCoroutine(nameof(HitFlashRoutine));
            StartCoroutine(nameof(HitFlashRoutine));
        }
    }

    private void UpdateHealthBar()
    {
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = (float)currentHealth / maxHealth;
        }

        if (healthBarCanvas != null && hideWhenFullHealth)
        {
            healthBarCanvas.gameObject.SetActive(currentHealth < maxHealth && currentHealth > 0);
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
        yield return new WaitForSeconds(0.1f);
        if (!isDead)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void Die()
    {
        isDead = true;
        isAttacking = false;
        SlumWorldState.AddTimeShards(Mathf.Max(1, timeShardsReward));

        if (bodyCollider != null) bodyCollider.enabled = false;
        if (healthBarCanvas != null) healthBarCanvas.gameObject.SetActive(false);
        anim.enabled = false;

        StartCoroutine(DisappearAndDestroy());
    }

    private IEnumerator DisappearAndDestroy()
    {
        float elapsed = 0f;
        Color startColor = new Color(1f, 0.35f, 0.35f, 1f);
        spriteRenderer.color = startColor;

        while (elapsed < disappearDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / disappearDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void FaceTarget(float targetX)
    {
        float diff = targetX - transform.position.x;
        if (Mathf.Abs(diff) < 0.05f) return;

        bool shouldFaceRight = diff > 0f;
        if (shouldFaceRight != isFacingRight)
        {
            isFacingRight = shouldFaceRight;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1f : -1f);
            transform.localScale = scale;

            SyncHealthBarDirection();
        }
    }

    private void SyncHealthBarDirection()
    {
        if (healthBarCanvas != null)
        {
            Vector3 barScale = healthBarCanvas.localScale;
            barScale.x = Mathf.Abs(barScale.x) * (isFacingRight ? 1f : -1f);
            healthBarCanvas.localScale = barScale;
        }
    }

    private void StartAttack()
    {
        isAttacking = true;
        attackFailsafeTimer = maxAttackDuration;
        cooldownTimer = attackCooldown;
        anim.ResetTrigger("Attack");
        anim.SetTrigger("Attack");
    }

    // Animation Event ở Frame 4 (index 3) của clip Attack
    public void DealAttackDamage()
    {
        if (isDead || attackHitboxPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapBox(attackHitboxPoint.position, attackBoxSize, 0f, playerLayer);
        if (hitPlayer != null)
        {
            ApplyHitToPlayer(hitPlayer.gameObject);
        }
    }

    // Animation Event ở Frame cuối của clip Attack
    public void OnAttackFinished()
    {
        isAttacking = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead || contactTimer > 0f) return;

        if (other.CompareTag("Player"))
        {
            contactTimer = contactDamageCooldown;
            ApplyHitToPlayer(other.gameObject);
        }
    }

    private void ApplyHitToPlayer(GameObject playerObj)
    {
        PlayerHealth ph = playerObj.GetComponent<PlayerHealth>() ?? playerObj.GetComponentInParent<PlayerHealth>();
        if (ph != null)
        {
            bool hit = ph.TakeHeartDamage(Mathf.Max(1, attackDamage), transform.position);
            if (hit && healBlockDuration > 0f)
            {
                ph.ApplyHealBlock(healBlockDuration);
                if (GameplayHUDController.Instance != null)
                {
                    GameplayHUDController.Instance.ShowNotification(
                        "NHIỄM ĐỘC DẦU NHỚT!",
                        $"Bị cấm hồi máu trong {healBlockDuration:0} giây!");
                }
            }
        }
        else
        {
            playerObj.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
        }

        Rigidbody2D playerRb = playerObj.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            float pushDir = Mathf.Sign(playerObj.transform.position.x - transform.position.x);
            if (pushDir == 0f) pushDir = isFacingRight ? 1f : -1f;
            playerRb.linearVelocity = new Vector2(pushDir * knockbackForce.x, knockbackForce.y);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Vòng vàng: Tầm phát hiện quay đầu
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        // Vòng cam: Tầm bắt đầu ra đòn
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Hộp đỏ: Vùng gây sát thương thực tế
        if (attackHitboxPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(attackHitboxPoint.position, attackBoxSize);
        }
    }
}