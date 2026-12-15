using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("1. Chỉ số Máu Boss")]
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private int currentHealth; // <-- Đã đưa lên đây và thêm [SerializeField] để hiện trên Inspector
    [SerializeField] private float hitFlashDuration = 0.12f;
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float destroyDelay = 1.8f;

    [Header("2. Thanh máu UI (Slider trên đầu Boss)")]
    [SerializeField] private Slider healthSlider;

    private bool isDead = false;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private FinalBossAI bossAI;
    private Color originalColor;
    private Coroutine flashCoroutine;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action OnBossDied;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bossAI = GetComponent<FinalBossAI>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (spriteRenderer != null)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null && (bossAI == null || !bossAI.IsAttacking))
            {
                animator.SetTrigger("Hurt");
            }
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        if (!isDead && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void Die()
    {
        isDead = true;

        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        if (healthSlider != null) healthSlider.gameObject.SetActive(false);
        if (animator != null) animator.SetTrigger("Die");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        OnBossDied?.Invoke();
        Destroy(gameObject, destroyDelay);
    }

    [ContextMenu("Test Mất 200 Máu")]
    public void TestTake200Damage()
    {
        TakeDamage(200);
    }
}