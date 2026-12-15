using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [Tooltip("Tích chọn nếu muốn ẩn thanh máu khi quái còn đầy 100% máu")]
    [SerializeField] private bool hideWhenFull = true;

    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = transform.localScale;
        if (hideWhenFull)
            gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        // Giữ thanh máu luôn hướng từ trái sang phải kể cả khi quái lật localScale.x = -1
        if (transform.parent != null)
        {
            float parentSignX = Mathf.Sign(transform.parent.lossyScale.x);
            transform.localScale = new Vector3(
                Mathf.Abs(initialScale.x) * parentSignX,
                initialScale.y,
                initialScale.z
            );
        }
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        if (fillImage == null || maxHealth <= 0) return;

        float ratio = Mathf.Clamp01((float)currentHealth / maxHealth);
        fillImage.fillAmount = ratio;

        if (hideWhenFull)
        {
            gameObject.SetActive(ratio > 0f && ratio < 1f);
        }
        else if (ratio <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
}