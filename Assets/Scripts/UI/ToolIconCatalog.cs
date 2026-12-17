using UnityEngine;

/// <summary>
/// Danh mục tập trung 9 biểu tượng trang bị cắt từ Assets/Art/UI/TimeKnight_Tools.aseprite.
/// Lưu tại Assets/Resources/ToolIconCatalog.asset để mọi UI (Shop, Inventory, HUD) và PlayerRelicSystem
/// tự động lấy đúng sprite trong cả Editor lẫn bản Build.
/// </summary>
[CreateAssetMenu(fileName = "ToolIconCatalog", menuName = "Time Knight/Tool Icon Catalog")]
public class ToolIconCatalog : ScriptableObject
{
    private static ToolIconCatalog cachedInstance;
    public static ToolIconCatalog Instance
    {
        get
        {
            if (cachedInstance == null)
            {
                cachedInstance = Resources.Load<ToolIconCatalog>("ToolIconCatalog");
            }
            return cachedInstance;
        }
    }

    [Header("5 Cổ vật Bị động (Passive Relics)")]
    public Sprite minuteHandJoint;   // Frame_0
    public Sprite guardianBell;      // Frame_1
    public Sprite accelerationGear;  // Frame_2
    public Sprite ghostCloak;        // Frame_3
    public Sprite cuckooBird;        // Frame_4

    [Header("4 Công cụ Chủ động (Active Tools)")]
    public Sprite clockNeedle;       // Frame_5
    public Sprite countdownWatch;    // Frame_6
    public Sprite reflectMirror;     // Frame_7
    public Sprite acidBomb;          // Frame_8

    public Sprite GetActiveToolSprite(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => clockNeedle,
            GameplayHUDController.ActiveItemType.CountdownWatch => countdownWatch,
            GameplayHUDController.ActiveItemType.ReflectMirror => reflectMirror,
            GameplayHUDController.ActiveItemType.AcidBomb => acidBomb,
            _ => null
        };
    }

    public Sprite GetPassiveRelicSprite(SlumWorldState.PassiveRelicType relic)
    {
        return relic switch
        {
            SlumWorldState.PassiveRelicType.MinuteHandJoint => minuteHandJoint,
            SlumWorldState.PassiveRelicType.GuardianBell => guardianBell,
            SlumWorldState.PassiveRelicType.AccelerationGear => accelerationGear,
            SlumWorldState.PassiveRelicType.CuckooBird => cuckooBird,
            SlumWorldState.PassiveRelicType.GhostCloak => ghostCloak,
            _ => null
        };
    }

    public Sprite GetByKey(string iconKey)
    {
        if (string.IsNullOrEmpty(iconKey)) return null;
        return iconKey switch
        {
            "minute_hand" or "minute_hand_joint" or "relic_minute_hand" => minuteHandJoint,
            "guardian_bell" or "relic_guardian_bell" => guardianBell,
            "accel_gear" or "acceleration_gear" or "relic_accel_gear" => accelerationGear,
            "cuckoo_bird" or "relic_cuckoo_bird" => cuckooBird,
            "ghost_cloak" or "relic_ghost_cloak" => ghostCloak,
            "clock_needle" or "tool_clock_needle" => clockNeedle,
            "countdown_watch" or "tool_countdown_watch" => countdownWatch,
            "mirror" or "reflect_mirror" or "tool_reflect_mirror" => reflectMirror,
            "acid_bomb" or "tool_acid_bomb" => acidBomb,
            _ => null
        };
    }
}
