using System;
using UnityEngine;

/// <summary>
/// Quản lý Đồng hồ Năng lượng 12 mốc (0..12) của nhân vật theo GDD Time Knight (Phần 3):
/// - Mỗi nhát chém trúng kẻ địch hồi 1 mốc (1.5 mốc khi sở hữu Bánh răng gia tốc).
/// - 2 mốc: Phản đòn (Parry).
/// - 4 mốc: Giữ E hồi 2 tim (40 HP).
/// - 12 mốc: Kích hoạt Kỹ năng đặc biệt Q (Overdrive 12 giây).
/// Tự đồng bộ với GameplayHUDController và lưu xuyên scene qua SlumWorldState.
/// </summary>
public class PlayerClockEnergy : MonoBehaviour
{
    public const float DefaultMaxTicks = 12f;

    [Header("Cấu hình Đồng hồ Năng lượng (GDD Phần 3)")]
    [SerializeField] private float maxTicks = DefaultMaxTicks;
    [SerializeField] private float baseGainPerHit = 1f;
    [SerializeField] private float acceleratedGainPerHit = 1.5f;
    [Tooltip("Bật khi người chơi sở hữu vật phẩm bị động Bánh răng gia tốc (1 -> 1.5 mốc/đòn).")]
    [SerializeField] private bool hasAccelerationGear;

    [Header("Khởi tạo")]
    [SerializeField] private bool restoreFromWorldState = true;
    [SerializeField] private float startingTicks;

    private float currentTicks;
    private bool isOverdriveActive;

    public float CurrentTicks => currentTicks;
    public float MaxTicks => maxTicks;
    public bool IsFull => currentTicks >= maxTicks - 0.001f;
    public bool HasAccelerationGear => hasAccelerationGear;
    public bool IsOverdriveActive => isOverdriveActive;

    public event Action<float, float> OnEnergyChanged;

    private void Awake()
    {
        maxTicks = Mathf.Max(1f, maxTicks);
        currentTicks = restoreFromWorldState
            ? Mathf.Clamp(SlumWorldState.SavedClockTicks, 0f, maxTicks)
            : Mathf.Clamp(startingTicks, 0f, maxTicks);
    }

    private void Start()
    {
        SyncStateAndHud();
    }

    /// <summary>
    /// Cộng năng lượng khi chém trúng kẻ địch (+1 mốc, hoặc +1.5 mốc nếu có Bánh răng gia tốc;
    /// cộng thêm +10% vĩnh viễn khi đã thu thập Mảnh Bánh Răng Ngũ Giác ở Nhà Máy).
    /// </summary>
    public void GainFromMeleeHit()
    {
        float gain = hasAccelerationGear ? acceleratedGainPerHit : baseGainPerHit;
        if (SlumWorldState.IsCollected("PentagonGear_Level104"))
        {
            gain *= 1.10f;
        }
        AddTicks(gain);
    }

    public void AddTicks(float amount)
    {
        if (amount <= 0f) return;
        SetTicks(currentTicks + amount);
    }

    public bool CanSpend(float cost)
    {
        if (cost <= 0f) return true;
        return currentTicks >= cost - 0.001f;
    }

    public bool TrySpend(float cost)
    {
        if (cost <= 0f) return true;
        if (!CanSpend(cost)) return false;

        SetTicks(currentTicks - cost);
        return true;
    }

    /// <summary>
    /// Trừ tối đa lượng mốc chỉ định (dùng khi đang giữ E hồi máu mà bị quái đánh ngắt -> mất năng lượng).
    /// </summary>
    public void ForceSpend(float cost)
    {
        if (cost <= 0f) return;
        SetTicks(currentTicks - cost);
    }

    public void SetTicks(float value)
    {
        float clamped = Mathf.Clamp(value, 0f, maxTicks);
        if (Mathf.Approximately(clamped, currentTicks))
        {
            SyncStateAndHud();
            return;
        }

        currentTicks = clamped;
        SyncStateAndHud();
    }

    public void SetAccelerationGearOwned(bool owned)
    {
        hasAccelerationGear = owned;
    }

    public void SetOverdriveVisual(bool active)
    {
        isOverdriveActive = active;
        SyncStateAndHud();
    }

    private void SyncStateAndHud()
    {
        SlumWorldState.SaveClockTicks(currentTicks);
        OnEnergyChanged?.Invoke(currentTicks, maxTicks);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetClockEnergy(currentTicks, maxTicks, isOverdriveActive);
        }
    }

    [ContextMenu("Test: Add 4 Clock Ticks")]
    private void DebugAdd4Ticks()
    {
        AddTicks(4f);
    }

    [ContextMenu("Test: Fill 12 Clock Ticks")]
    private void DebugFillTicks()
    {
        SetTicks(maxTicks);
    }
}
