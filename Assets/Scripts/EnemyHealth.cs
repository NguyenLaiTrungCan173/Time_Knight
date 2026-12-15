using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Chỉ số máu")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;
    private bool isDead;

    [Header("Thanh máu UI")]
    [SerializeField] private HealthBar healthBar;

    [Header("Hiệu ứng trúng đòn")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float flashDuration = 0.1f;

    private Color originalColor;
    private Animator animator;
    private TimedLaserShooter laserShooter;

    private void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        laserShooter = GetComponent<TimedLaserShooter>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);

        StopAllCoroutines();
        StartCoroutine(HitFlashRoutine());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
        }
    }

    [ContextMenu("Test Quái Chết")]
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        if (laserShooter != null)
            laserShooter.enabled = false;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (animator != null && HasParameter("Die", animator))
        {
            animator.SetTrigger("Die");
            Destroy(gameObject, 0.8f);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool HasParameter(string paramName, Animator anim)
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName) return true;
        }
        return false;
    }
}