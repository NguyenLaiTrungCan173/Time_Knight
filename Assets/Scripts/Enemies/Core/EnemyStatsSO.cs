using UnityEngine;

/// <summary>
/// Dữ liệu chỉ số cấu hình cho từng loại kẻ địch theo GDD Time Knight (Phần 5).
/// </summary>
[CreateAssetMenu(fileName = "EnemyStats_", menuName = "Time Knight/Enemy Stats")]
public class EnemyStatsSO : ScriptableObject
{
    [Header("Định danh")]
    public string enemyName = "Quái vật";
    public bool isBossOrMiniBoss;

    [Header("Sinh lực & Sát thương (GDD: 1 tim = 20 HP)")]
    public int maxHp = 35;
    [Tooltip("Sát thương khi Player chạm phải thân quái (theo số tim).")]
    public float contactHeartDamage = 1f;
    [Tooltip("Sát thương từ đòn đánh / đạn của quái (theo số tim).")]
    public float attackHeartDamage = 1f;

    [Header("Di chuyển & AI")]
    public float moveSpeed = 3.5f;
    public float chaseSpeed = 4.8f;
    public float detectRange = 14f;
    public float attackRange = 3.2f;
    public float attackCooldown = 1.6f;

    [Header("Phản hồi & Phần thưởng")]
    public float knockbackSpeed = 7.5f;
    public float knockbackDuration = 0.16f;
    public int timeShardsReward = 5;
}
