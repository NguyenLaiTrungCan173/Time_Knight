using UnityEngine;

/// <summary>
/// ScriptableObject chứa dữ liệu thống kê của Player.
/// Có thể tạo nhiều preset (Normal, Upgraded) qua Create Asset Menu.
/// </summary>
[CreateAssetMenu(fileName = "PlayerData", menuName = "TimeKnight/Player Data")]
public class PlayerData : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 12f;

    [Header("Health")]
    public int maxHealth = 6;      // 6 tim = 120 HP (mỗi tim 20HP)

    [Header("Combat")]
    public int attackDamage = 1;   // 1 tim damage = 20HP
    public float attackCooldown = 0.5f;
    public float attackRange = 1.5f;
    public float attackAngle = 60f;

    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;
    public float invincibilityDuration = 0.8f;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
}
