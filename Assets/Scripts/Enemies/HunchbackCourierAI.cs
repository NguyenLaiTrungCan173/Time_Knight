using UnityEngine;

/// <summary>
/// Quái Thường 3: Phu Xe Cơ Khí Khúc Khuỷu (Hunchback Courier).
/// Hành vi: Di chuyển tốc độ cao, né lùi khi player tấn công, rồi móc liềm quạt rộng.
/// </summary>
public class HunchbackCourierAI : EnemyBase
{
    private float lastDodgeTime = -99f;
    private const float DodgeCooldown = 4f;

    protected override void OnTakeDamage(int amount, Vector2 hitPoint)
    {
        // 50% chance to dodge backwards instead of entering normal hurt state
        if (Time.time - lastDodgeTime > DodgeCooldown && Random.value > 0.5f)
        {
            lastDodgeTime = Time.time;
            float dodgeDir = facingRight ? -1f : 1f;
            rb.linearVelocity = new Vector2(dodgeDir * 8f, 3f);
            Debug.Log("Hunchback Courier dodges backwards skillfully!");
        }
        else
        {
            base.OnTakeDamage(amount, hitPoint);
        }
    }
}
