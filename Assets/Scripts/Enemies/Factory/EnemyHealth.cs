using System.Collections;
using UnityEngine;

namespace TimeKnight.Factory
{
    /// <summary>
    /// Chuẩn hóa EnemyHealth phân khu Nhà Máy:
    /// - Giữ nguyên file GUID cho toàn bộ prefab/scene Level101..Level105.
    /// - Cài đặt IDamageable để nhận sát thương từ PlayerController chuẩn.
    /// - Tự động thưởng Mảnh Thời Gian vào SlumWorldState khi bị tiêu diệt.
    /// </summary>
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [Header("Chỉ số máu")]
        [SerializeField] private int maxHealth = 95;
        [SerializeField] private int timeShardsReward = 15;
        [SerializeField] private float damageReductionRatio = 0f;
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

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => isDead;

        private void Awake()
        {
            AutoStandardizeStatsFromName();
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

        private void AutoStandardizeStatsFromName()
        {
            if (maxHealth > 20) return;
            string n = gameObject.name.ToLowerInvariant();
            if (n.Contains("snail")) { maxHealth = 95; timeShardsReward = 15; }
            else if (n.Contains("serpent") || n.Contains("snake")) { maxHealth = 110; timeShardsReward = 20; }
            else if (n.Contains("oil") || n.Contains("slime")) { maxHealth = 110; timeShardsReward = 18; }
            else if (n.Contains("spider") || n.Contains("elite2")) { maxHealth = 490; timeShardsReward = 90; damageReductionRatio = 0.4f; }
            else if (n.Contains("laser") || n.Contains("robot")) { maxHealth = 350; timeShardsReward = 80; }
            else if (n.Contains("ghost") || n.Contains("wraith") || n.Contains("elite1")) { maxHealth = 450; timeShardsReward = 80; }
            else { maxHealth = 90; timeShardsReward = 15; }
        }

        public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
        {
            if (isDead || amount <= 0) return false;
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(amount * (1f - Mathf.Clamp01(damageReductionRatio))));
            TakeDamage(finalDamage);
            return true;
        }

        public void TakeDamage(int damage)
        {
            if (isDead || damage <= 0) return;

            currentHealth = Mathf.Max(0, currentHealth - damage);

            if (healthBar != null)
                healthBar.UpdateHealth(currentHealth, maxHealth);

            StopAllCoroutines();
            if (gameObject.activeInHierarchy)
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

            if (timeShardsReward > 0)
                SlumWorldState.AddTimeShards(timeShardsReward);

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
}
