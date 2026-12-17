using UnityEngine;

/// <summary>
/// Quái Thường 2: Kẻ Gác Cổng Biến Dạng (Deformed Gatekeeper).
/// Vũ khí: Ngọn giáo kim loại.
/// Hành vi đặc biệt: Đâm giáo nhanh hoặc quét giáo tạo vệt lửa trên mặt đất.
/// </summary>
public class DeformedGatekeeperAI : EnemyBase
{
    [Header("Special: Ground Fire Trail")]
    [SerializeField] private float fireTrailLength = 3f;
    [SerializeField] private float fireTrailDuration = 2f;

    protected override void ExecuteAttack()
    {
        base.ExecuteAttack();

        // Spawn fire effect on ground
        Vector2 groundPos = transform.position + (facingRight ? Vector3.right : Vector3.left) * (fireTrailLength * 0.5f);
        Debug.Log($"DeformedGatekeeper sweeps spear creating ground fire at {groundPos}!");
    }
}
