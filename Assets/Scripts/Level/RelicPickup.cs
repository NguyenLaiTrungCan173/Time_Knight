using UnityEngine;

/// <summary>
/// Vật phẩm có thể nhặt trong thế giới (5 cổ vật bị động, 4 công cụ chủ động, Kỷ Vật Của Cha).
/// Lưu trạng thái vĩnh viễn qua SlumWorldState để không xuất hiện lại sau khi nhặt.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class RelicPickup : MonoBehaviour
{
    public enum PickupKind
    {
        Passive_MinuteHandJoint,
        Passive_GuardianBell,
        Passive_AccelerationGear,
        Passive_CuckooBird,
        Passive_GhostCloak,
        Active_ClockNeedle,
        Active_ReflectMirror,
        Active_AcidBomb,
        Active_CountdownWatch,
        Story_FathersKeepsake
    }

    [SerializeField] private PickupKind pickupKind;
    [SerializeField] private string uniquePickupId;
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobSpeed = 2.6f;

    private Vector3 startPos;
    private bool collected;

    private string ResolvedId => string.IsNullOrEmpty(uniquePickupId) ? $"{gameObject.scene.name}/{gameObject.name}" : uniquePickupId;

    private void Start()
    {
        startPos = transform.position;
        if (SlumWorldState.IsCollected(ResolvedId))
        {
            collected = true;
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (collected) return;
        transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * bobSpeed) * bobAmplitude, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;

        collected = true;
        SlumWorldState.MarkCollected(ResolvedId);
        string title = string.Empty;
        string desc = string.Empty;

        switch (pickupKind)
        {
            case PickupKind.Passive_MinuteHandJoint:
                SlumWorldState.GrantPassiveRelic(SlumWorldState.PassiveRelicType.MinuteHandJoint);
                title = "KHỚP NỐI KIM PHÚT"; desc = "Bị động · Tăng +40% tầm đánh kiếm";
                break;
            case PickupKind.Passive_GuardianBell:
                SlumWorldState.GrantPassiveRelic(SlumWorldState.PassiveRelicType.GuardianBell);
                title = "CHUÔNG BẢO HỘ"; desc = "Bị động · Miễn 1 đòn chí mạng & đẩy lùi kẻ địch";
                break;
            case PickupKind.Passive_AccelerationGear:
                SlumWorldState.GrantPassiveRelic(SlumWorldState.PassiveRelicType.AccelerationGear);
                title = "BÁNH RĂNG GIA TỐC"; desc = "Bị động · Hồi năng lượng tăng 1 → 1.5 mốc/đòn";
                break;
            case PickupKind.Passive_CuckooBird:
                SlumWorldState.GrantPassiveRelic(SlumWorldState.PassiveRelicType.CuckooBird);
                title = "CHIM CÚC CU"; desc = "Bị động · Mỗi 10s tự phóng tấn công địch gần nhất (20 DMG)";
                break;
            case PickupKind.Passive_GhostCloak:
                SlumWorldState.GrantPassiveRelic(SlumWorldState.PassiveRelicType.GhostCloak);
                title = "KHĂN CHOÀNG BÓNG MA"; desc = "Bị động · Lướt (Dash) nhận khung bất tử (CD 3s)";
                break;
            case PickupKind.Active_ClockNeedle:
                SlumWorldState.GrantActiveTool(GameplayHUDController.ActiveItemType.ClockNeedle, 24);
                title = "KIM GIỜ (x24)"; desc = "Chủ động [R] · Phi kim đồng hồ gây 12 DMG";
                break;
            case PickupKind.Active_ReflectMirror:
                SlumWorldState.GrantActiveTool(GameplayHUDController.ActiveItemType.ReflectMirror);
                title = "GƯƠNG PHẢN CHIẾU (x5)"; desc = "Chủ động [R] · Phản xạ tia laser & đạn địch";
                break;
            case PickupKind.Active_AcidBomb:
                SlumWorldState.GrantActiveTool(GameplayHUDController.ActiveItemType.AcidBomb);
                title = "BOM AXIT (x3)"; desc = "Chủ động [R] · Tạo làn khói axit 10 HP/s trong 15s";
                break;
            case PickupKind.Active_CountdownWatch:
                SlumWorldState.GrantActiveTool(GameplayHUDController.ActiveItemType.CountdownWatch);
                title = "ĐỒNG HỒ ĐẾM NGƯỢC (x1)"; desc = "Chủ động [R] · 10s x2 DMG gây ra & x2 sát thương nhận";
                break;
            case PickupKind.Story_FathersKeepsake:
                SlumWorldState.GrantFathersKeepsake();
                title = "KỶ VẬT CỦA CHA"; desc = "Chiếc đồng hồ quả quýt ấm áp · Chìa khóa mở True Ending";
                break;
        }

        if (GameplayHUDController.Instance != null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            GameplayHUDController.Instance.ShowNotification(title, desc, sr != null ? sr.sprite : null);
        }

        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
        gameObject.SetActive(false);
    }

    public void Configure(PickupKind kind, string id)
    {
        pickupKind = kind;
        uniquePickupId = id;
    }
}
