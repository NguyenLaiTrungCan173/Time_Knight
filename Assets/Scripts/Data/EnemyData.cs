using UnityEngine;

public enum EnemyType
{
    Normal,
    Elite,
    Boss
}

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "TimeKnight/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("General Info")]
    public string enemyName;
    public EnemyType enemyType = EnemyType.Normal;

    [Header("Stats")]
    public int maxHealth = 160;        // e.g. 140-180 for Normal, 700 for Elite
    public int attackDamage = 20;       // 20 = 1 tim player, 40 = 2 tim player
    public float moveSpeed = 2f;
    public float chaseSpeed = 3.5f;

    [Header("Combat & Detection")]
    public float detectionRange = 7f;
    public float attackRange = 1.6f;
    public float attackCooldown = 1.8f;
    [Range(0f, 1f)]
    public float knockbackResistance = 0f; // 0 = full knockback, 1 = immune

    [Header("Reward")]
    public int rewardFragmentsMin = 15;
    public int rewardFragmentsMax = 18;

    [Header("Special Behavior")]
    public bool explodeOnDeath = false;
    public float explosionRadius = 3f;
    public int explosionDamage = 40;
}
