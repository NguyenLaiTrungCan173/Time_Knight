using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý Máu Boss Khu Nhà Máy (Quái Vật Cơ Khí) chuẩn hóa theo GDD:
/// - Máu: 1,800 HP | Phase 2 < 900 HP | Phần thưởng: 380 Mảnh Thời Gian, Lv.10, Double Jump, Thẻ Tầng 3, Mảnh Ký Ức #2.
/// </summary>
public class BossHealth : MonoBehaviour, IDamageable
{
    [Header("1. Chỉ số Máu Boss (GDD: 1800 HP)")]
    [SerializeField] private int maxHealth = 1800;
    [SerializeField] private int currentHealth;
    [SerializeField] private int timeShardsReward = 380;
    [SerializeField] private float hitFlashDuration = 0.12f;
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float destroyDelay = 1.8f;

    [Header("2. Thanh máu UI (tắt Slider trên đầu để dùng chung thanh máu Boss top-center trên HUD)")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private bool showOverheadWorldSlider = false;

    private bool isDead = false;
    private bool hudShown = false;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private FinalBossAI bossAI;
    private Color originalColor;
    private Coroutine flashCoroutine;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public bool IsPhase2 => currentHealth <= maxHealth * 0.5f;
    public event Action OnBossDied;

    private void Awake()
    {
        if (maxHealth < 1800) maxHealth = 1800;
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bossAI = GetComponent<FinalBossAI>();

        if (spriteRenderer != null) originalColor = spriteRenderer.color;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            if (!showOverheadWorldSlider)
            {
                Canvas worldCanvas = healthSlider.GetComponentInParent<Canvas>();
                if (worldCanvas != null && worldCanvas.transform.IsChildOf(transform))
                {
                    worldCanvas.gameObject.SetActive(false);
                }
                else
                {
                    healthSlider.gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnEnable()
    {
        if (isDead) return;
        ShowHudBossBarIfNeeded();
    }

    private void Start()
    {
        if (isDead) return;
        ShowHudBossBarIfNeeded();
    }

    private void OnDisable()
    {
        hudShown = false;
        if (!isDead && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideBossBar();
        }
    }

    private void ShowHudBossBarIfNeeded()
    {
        if (GameplayHUDController.Instance == null) return;
        if (!hudShown || !GameplayHUDController.Instance.IsBossBarVisible)
        {
            hudShown = true;
            GameplayHUDController.Instance.ShowBossBar("QUÁI VẬT CƠ KHÍ", "BOSS KHU NHÀ MÁY", currentHealth, maxHealth);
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
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (healthSlider != null) healthSlider.value = currentHealth;
        if (GameplayHUDController.Instance != null)
        {
            ShowHudBossBarIfNeeded();
            GameplayHUDController.Instance.UpdateBossHealth(currentHealth, maxHealth);
        }

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (animator != null && (bossAI == null || !bossAI.IsAttacking))
        {
            animator.SetTrigger("Hurt");
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        if (!isDead && spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        isDead = true;

        StoryCutsceneController.EnsureInstance().SuppressNextAutoBossMemory(SlumWorldState.BossId.FactoryMech);
        SlumWorldState.AddTimeShards(timeShardsReward);
        SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.FactoryMech);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        MemoryFragmentItem.SpawnForBoss(SlumWorldState.BossId.FactoryMech, transform.position + new Vector3(0f, 1.4f, 0f));

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideBossBar();
            GameplayHUDController.Instance.ShowNotification(
                "ĐÃ HẠ QUÁI VẬT CƠ KHÍ!",
                "+380 Mảnh · Mở Lv.10, Nhảy Đôi & Thẻ Thang Máy Tầng 3!");
        }

        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        if (healthSlider != null) healthSlider.gameObject.SetActive(false);
        if (animator != null) animator.SetTrigger("Die");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>()) col.enabled = false;

        OnBossDied?.Invoke();
        Destroy(gameObject, destroyDelay);
    }
}
