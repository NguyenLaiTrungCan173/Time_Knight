using UnityEngine;

/// <summary>
/// Interface dùng chung cho mọi đối tượng nhận sát thương từ đòn đánh của Player
/// (quái thường, elite, boss, đạn có thể chém vỡ, tường nứt...).
/// </summary>
public interface IDamageable
{
    bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f);
}
