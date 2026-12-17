using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Trạng thái toàn cục xuyên suốt toàn bộ các khu vực Time Knight (Ổ Chuột, Cống Ngầm, Thang Máy, Nhà Máy, Thượng Lưu).
/// Quản lý cấp độ, Mảnh Thời Gian, kỹ năng mở khóa, 5 vật phẩm bị động, 4 vật phẩm chủ động, Mảnh Ký Ức, Boss và Save/Load JSON.
/// </summary>
public static class SlumWorldState
{
    public enum InventoryCategory
    {
        KeyItem,
        Consumable,
        Material,
        ActiveTool,
        PassiveRelic
    }

    public class InventoryItemEntry
    {
        public string Id;
        public string DisplayName;
        public string Description;
        public InventoryCategory Category;
        public int Quantity;
        public string IconKey;
    }

    public class EquippedToolSlot
    {
        public int SlotIndex;
        public string SlotLabel;
        public string ToolName;
        public string Description;
        public string IconKey;
        public bool IsEquipped;
    }

    public enum BossId
    {
        SlumsGolem,     // Boss Khu Ổ Chuột -> mở khóa Level tối đa lên 7 + Wall Jump + Mảnh Ký Ức #1
        FactoryMech,    // Boss Khu Nhà Máy -> mở khóa Level tối đa lên 10 + Double Jump + Thẻ Tầng 3 + Mảnh Ký Ức #2
        SewersDredger,  // Boss Phụ Cống Ngầm -> Mảnh Ký Ức #3 (mở khóa điều kiện True Ending)
        NobleLord       // Boss Cuối Khu Thượng Lưu (Baron Von Tempo) -> Mảnh Ký Ức #4 -> Ending
    }

    public enum PassiveRelicType
    {
        None = -1,
        MinuteHandJoint = 0,    // Khớp nối kim phút (+40% tầm đánh)
        GuardianBell = 1,       // Chuông bảo hộ (miễn 1 đòn chí mạng + đẩy lùi)
        AccelerationGear = 2,   // Bánh răng gia tốc (hồi 1 -> 1.5 mốc năng lượng)
        CuckooBird = 3,         // Chim cúc cu (mỗi 10s phóng tấn công 20 DMG)
        GhostCloak = 4          // Khăn choàng bóng ma (lướt có i-frame, CD 3s)
    }

    [Serializable]
    public class SaveSnapshot
    {
        public int slotIndex;
        public string savedAtIso;
        public string lastSceneName;
        public Vector3 checkpointPosition;
        public bool hasCheckpoint;
        public bool hasKey1;
        public bool hasKey2;
        public int silverCogs;
        public int timeShards;
        public int playerLevel;
        public int maxUnlockedLevel;
        public bool hasWallJump;
        public bool hasDoubleJump;
        public bool hasTier3ElevatorKey;
        public bool elevatorPowerRestored;
        public bool sewerLeftManholeOpened;
        public bool sewerFactoryShortcutOpened;
        public bool hasFathersKeepsake;
        public bool hasSeenIntroCutscene;
        public bool hasMinuteHandJoint;
        public bool hasGuardianBell;
        public bool hasAccelerationGear;
        public bool hasCuckooBird;
        public bool hasGhostCloak;
        public bool ownsClockNeedle;
        public bool ownsReflectMirror;
        public bool ownsAcidBomb;
        public bool ownsCountdownWatch;
        public int clockNeedleCount;
        public int reflectMirrorCharges;
        public int acidBombCharges;
        public int countdownWatchCharges;
        public int equippedActiveTool;
        public int equippedPassiveRelic = -1;
        public float savedHealth;
        public float savedClockTicks;
        public List<string> brokenWalls = new List<string>();
        public List<string> collectedIds = new List<string>();
        public List<int> defeatedBosses = new List<int>();
    }

    // Core progression
    public static bool HasKey1 { get; private set; }
    public static bool HasKey2 { get; private set; }
    public static int SilverCogs { get; private set; }
    public static int TimeShards { get; private set; }
    public static int PlayerLevel { get; private set; } = 1;
    public static int MaxUnlockedLevel { get; private set; } = InitialLevelCap;
    public static bool HasWallJump { get; private set; }
    public static bool HasDoubleJump { get; private set; }
    public static bool HasTier3ElevatorKey { get; private set; }
    public static bool ElevatorPowerRestored { get; private set; }
    public static int ElevatorCurrentFloor { get; private set; } = 1;
    public static bool SewerLeftManholeOpened { get; private set; }
    public static bool SewerFactoryShortcutOpened { get; private set; }
    public static bool HasFathersKeepsake { get; private set; }
    public static bool HasSeenIntroCutscene { get; private set; }
    public static int ActiveSaveSlot { get; set; } = 1;

    // 5 Passive Relics (GDD Phần 5.5A — chỉ kích hoạt khi gắn vào ô Trang bị Bị động duy nhất)
    public static bool HasMinuteHandJoint { get; private set; }
    public static bool HasGuardianBell { get; private set; }
    public static bool HasAccelerationGear { get; private set; }
    public static bool HasCuckooBird { get; private set; }
    public static bool HasGhostCloak { get; private set; }
    public static PassiveRelicType EquippedPassiveRelic { get; private set; } = PassiveRelicType.None;

    public static bool IsMinuteHandJointActive => HasMinuteHandJoint && EquippedPassiveRelic == PassiveRelicType.MinuteHandJoint;
    public static bool IsGuardianBellActive => HasGuardianBell && EquippedPassiveRelic == PassiveRelicType.GuardianBell;
    public static bool IsAccelerationGearActive => HasAccelerationGear && EquippedPassiveRelic == PassiveRelicType.AccelerationGear;
    public static bool IsCuckooBirdActive => HasCuckooBird && EquippedPassiveRelic == PassiveRelicType.CuckooBird;
    public static bool IsGhostCloakActive => HasGhostCloak && EquippedPassiveRelic == PassiveRelicType.GhostCloak;

    // 4 Active Tools (GDD Phần 5.5B)
    public const int MaxReflectMirrorCharges = 5;
    public const int MaxAcidBombCharges = 3;
    public const int MaxCountdownWatchCharges = 1;
    public const int ClockNeedleShopPrice = 5;

    public static bool OwnsClockNeedle { get; private set; } = true;
    public static bool OwnsReflectMirror { get; private set; }
    public static bool OwnsAcidBomb { get; private set; }
    public static bool OwnsCountdownWatch { get; private set; }
    public static int ClockNeedleCount { get; private set; } = 24;
    public static int ReflectMirrorCharges { get; private set; }
    public static int AcidBombCharges { get; private set; }
    public static int CountdownWatchCharges { get; private set; }
    public static GameplayHUDController.ActiveItemType EquippedActiveTool { get; private set; } = GameplayHUDController.ActiveItemType.ClockNeedle;

    // Player health, clock energy & checkpoint persistence across room scenes
    public const float HpPerHeart = 20f;
    public const int MaxPlayerLevel = 10;
    public const int InitialLevelCap = 4;
    public const int SlumsBossLevelCap = 7;
    public const int FactoryBossLevelCap = 10;

    private static readonly int[] UpgradeCostByLevel = { 0, 40, 90, 150, 230, 430, 550, 700, 850, 1000 };
    private static readonly float[] MaxHealthByLevel = { 100f, 100f, 120f, 120f, 140f, 140f, 160f, 160f, 180f, 200f };
    private static readonly int[] BaseDamageByLevel = { 15, 18, 21, 25, 29, 33, 37, 41, 45, 50 };

    public static bool HasSavedHealth { get; private set; }
    public static float SavedCurrentHealth { get; private set; } = 100f;
    public static float SavedClockTicks { get; private set; }
    public static bool GuardianBellUsed { get; private set; }

    public static bool HasCheckpoint { get; private set; }
    public static string CheckpointSceneName { get; private set; } = string.Empty;
    public static Vector3 CheckpointPosition { get; private set; }
    private static bool pendingCheckpointRespawn;

    public static event Action OnStateChanged;
    public static event Action<CollectibleItem.ItemType> OnItemCollected;
    public static event Action<int> OnTimeShardsGained;
    public static event Action OnCheckpointRested;
    public static event Action<BossId> OnBossFirstDefeated;

    private static readonly HashSet<string> BrokenWalls = new HashSet<string>();
    private static readonly HashSet<string> CollectedIds = new HashSet<string>();
    private static readonly HashSet<BossId> DefeatedBosses = new HashSet<BossId>();
    private static readonly List<InventoryItemEntry> InventoryItemList = new List<InventoryItemEntry>();
    private static readonly EquippedToolSlot[] ToolSlots = CreateDefaultToolSlots();

    public static IReadOnlyList<InventoryItemEntry> InventoryItems => InventoryItemList;
    public static IReadOnlyList<EquippedToolSlot> EquippedTools => ToolSlots;
    public static int MemoryShardsCollected => DefeatedBosses.Count;
    public static bool QualifiesForTrueEnding => IsBossDefeated(BossId.SlumsGolem) && IsBossDefeated(BossId.FactoryMech) && IsBossDefeated(BossId.SewersDredger) && IsBossDefeated(BossId.NobleLord) && HasFathersKeepsake;

    private static EquippedToolSlot[] CreateDefaultToolSlots()
    {
        return new EquippedToolSlot[]
        {
            new EquippedToolSlot
            {
                SlotIndex = 0,
                SlotLabel = "TRANG BỊ CHỦ ĐỘNG [R]",
                ToolName = "Kim Giờ (x24)",
                Description = "Phi kim đồng hồ về phía trước gây 12 DMG mỗi phát. Kích hoạt bằng phím [R] khi đang trang bị.",
                IconKey = "clock_needle",
                IsEquipped = true
            },
            new EquippedToolSlot
            {
                SlotIndex = 1,
                SlotLabel = "TRANG BỊ BỊ ĐỘNG (NỘI TẠI)",
                ToolName = "Chưa trang bị",
                Description = "Chọn một Cổ vật Bị động trong Hành trang để trang bị vào ô này. Chỉ cổ vật đang trang bị mới kích hoạt hiệu ứng.",
                IconKey = "tool_placeholder_sub",
                IsEquipped = false
            }
        };
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetAllStateForNewGame()
    {
        HasKey1 = false;
        HasKey2 = false;
        SilverCogs = 0;
        TimeShards = 0;
        PlayerLevel = 1;
        MaxUnlockedLevel = InitialLevelCap;
        HasWallJump = false;
        HasDoubleJump = false;
        HasTier3ElevatorKey = false;
        ElevatorPowerRestored = false;
        ElevatorCurrentFloor = 1;
        SewerLeftManholeOpened = false;
        SewerFactoryShortcutOpened = false;
        HasFathersKeepsake = false;
        HasSeenIntroCutscene = false;

        HasMinuteHandJoint = false;
        HasGuardianBell = false;
        HasAccelerationGear = false;
        HasCuckooBird = false;
        HasGhostCloak = false;
        EquippedPassiveRelic = PassiveRelicType.None;

        OwnsClockNeedle = true;
        OwnsReflectMirror = false;
        OwnsAcidBomb = false;
        OwnsCountdownWatch = false;
        ClockNeedleCount = 24;
        ReflectMirrorCharges = 0;
        AcidBombCharges = 0;
        CountdownWatchCharges = 0;
        EquippedActiveTool = GameplayHUDController.ActiveItemType.ClockNeedle;

        HasSavedHealth = false;
        SavedCurrentHealth = MaxHealthByLevel[0];
        SavedClockTicks = 0f;
        GuardianBellUsed = false;
        HasCheckpoint = false;
        CheckpointSceneName = string.Empty;
        CheckpointPosition = Vector3.zero;
        pendingCheckpointRespawn = false;

        BrokenWalls.Clear();
        CollectedIds.Clear();
        DefeatedBosses.Clear();
        InventoryItemList.Clear();

        EquippedToolSlot[] defaults = CreateDefaultToolSlots();
        for (int i = 0; i < ToolSlots.Length; i++) ToolSlots[i] = defaults[i];

        OnStateChanged = null;
        OnItemCollected = null;
        OnTimeShardsGained = null;
        OnCheckpointRested = null;
        OnBossFirstDefeated = null;

        SyncEquipmentInventoryEntries(notify: false);
    }

    public static void AddTimeShards(int amount)
    {
        if (amount <= 0) return;
        TimeShards += amount;
        OnTimeShardsGained?.Invoke(amount);
        OnStateChanged?.Invoke();
    }

    public static bool TrySpendTimeShards(int cost)
    {
        if (cost < 0 || TimeShards < cost) return false;
        TimeShards -= cost;
        OnStateChanged?.Invoke();
        return true;
    }

    public static void SetPlayerLevel(int level)
    {
        PlayerLevel = Mathf.Clamp(level, 1, MaxPlayerLevel);
        if (PlayerLevel > MaxUnlockedLevel) MaxUnlockedLevel = PlayerLevel;
        OnStateChanged?.Invoke();
    }

    public static void SetMaxUnlockedLevel(int maxLevel)
    {
        MaxUnlockedLevel = Mathf.Clamp(maxLevel, InitialLevelCap, MaxPlayerLevel);
        OnStateChanged?.Invoke();
    }

    public static void SetElevatorPowerRestored(bool restored)
    {
        ElevatorPowerRestored = restored;
        OnStateChanged?.Invoke();
    }

    public static void SetElevatorCurrentFloor(int floor)
    {
        ElevatorCurrentFloor = Mathf.Clamp(floor, 1, 3);
    }

    public static void SetSewerLeftManholeOpened(bool opened)
    {
        SewerLeftManholeOpened = opened;
        OnStateChanged?.Invoke();
    }

    public static void SetSewerFactoryShortcutOpened(bool opened)
    {
        SewerFactoryShortcutOpened = opened;
        OnStateChanged?.Invoke();
    }

    public static void MarkIntroCutsceneSeen()
    {
        if (HasSeenIntroCutscene) return;
        HasSeenIntroCutscene = true;
        OnStateChanged?.Invoke();
    }

    // ==================== DEBUG ABILITY OVERRIDES ====================
    public static void DebugSetWallJump(bool unlocked)
    {
        HasWallJump = unlocked;
        OnStateChanged?.Invoke();
    }

    public static void DebugSetDoubleJump(bool unlocked)
    {
        HasDoubleJump = unlocked;
        OnStateChanged?.Invoke();
    }

    public static void DebugSetTier3ElevatorKey(bool unlocked)
    {
        HasTier3ElevatorKey = unlocked;
        OnStateChanged?.Invoke();
    }

    public static void DebugSetBossKeys(bool hasKey1, bool hasKey2)
    {
        HasKey1 = hasKey1;
        HasKey2 = hasKey2;
        OnStateChanged?.Invoke();
    }

    public static void DebugUnlockAllAbilities()
    {
        HasWallJump = true;
        HasDoubleJump = true;
        HasTier3ElevatorKey = true;
        ElevatorPowerRestored = true;
        HasKey1 = true;
        HasKey2 = true;
        MaxUnlockedLevel = MaxPlayerLevel;

        GrantFathersKeepsake();
        GrantPassiveRelic(PassiveRelicType.MinuteHandJoint);
        GrantPassiveRelic(PassiveRelicType.GuardianBell);
        GrantPassiveRelic(PassiveRelicType.AccelerationGear);
        GrantPassiveRelic(PassiveRelicType.CuckooBird);
        GrantPassiveRelic(PassiveRelicType.GhostCloak);

        GrantActiveTool(GameplayHUDController.ActiveItemType.ClockNeedle, 24);
        GrantActiveTool(GameplayHUDController.ActiveItemType.ReflectMirror);
        GrantActiveTool(GameplayHUDController.ActiveItemType.AcidBomb);
        GrantActiveTool(GameplayHUDController.ActiveItemType.CountdownWatch);
        OnStateChanged?.Invoke();
    }

    public static void GrantFathersKeepsake()
    {
        if (HasFathersKeepsake) return;
        HasFathersKeepsake = true;
        AddInventoryItem(
            "fathers_keepsake",
            "Kỷ Vật Của Cha",
            "Chiếc đồng hồ quả quýt mạ vàng ấm áp — chìa khóa đánh thức ký ức trọn vẹn mở ra True Ending.",
            InventoryCategory.KeyItem,
            1,
            "fathers_keepsake");
        OnStateChanged?.Invoke();
    }

    public static bool OwnsPassiveRelic(PassiveRelicType relic)
    {
        return relic switch
        {
            PassiveRelicType.MinuteHandJoint => HasMinuteHandJoint,
            PassiveRelicType.GuardianBell => HasGuardianBell,
            PassiveRelicType.AccelerationGear => HasAccelerationGear,
            PassiveRelicType.CuckooBird => HasCuckooBird,
            PassiveRelicType.GhostCloak => HasGhostCloak,
            _ => false
        };
    }

    public static bool OwnsActiveTool(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => OwnsClockNeedle,
            GameplayHUDController.ActiveItemType.ReflectMirror => OwnsReflectMirror,
            GameplayHUDController.ActiveItemType.AcidBomb => OwnsAcidBomb,
            GameplayHUDController.ActiveItemType.CountdownWatch => OwnsCountdownWatch,
            _ => false
        };
    }

    public static string GetPassiveRelicDisplayName(PassiveRelicType relic)
    {
        return relic switch
        {
            PassiveRelicType.MinuteHandJoint => "Khớp Nối Kim Phút",
            PassiveRelicType.GuardianBell => "Chuông Bảo Hộ",
            PassiveRelicType.AccelerationGear => "Bánh Răng Gia Tốc",
            PassiveRelicType.CuckooBird => "Chim Cúc Cu",
            PassiveRelicType.GhostCloak => "Khăn Choàng Bóng Ma",
            _ => "Chưa trang bị"
        };
    }

    public static string GetPassiveRelicDescription(PassiveRelicType relic)
    {
        return relic switch
        {
            PassiveRelicType.MinuteHandJoint => "Tăng +40% tầm đánh của kiếm kim đồng hồ khi được trang bị ở ô Bị động.",
            PassiveRelicType.GuardianBell => "Miễn 1 đòn chí mạng, tạo sóng đẩy lùi kẻ địch trong bán kính 5.5 units + 0.6s bất tử. Tự nạp lại khi ngồi Ghế Checkpoint.",
            PassiveRelicType.AccelerationGear => "Tăng năng lượng hồi mỗi đòn chém trúng đích từ 1 lên 1.5 mốc đồng hồ.",
            PassiveRelicType.CuckooBird => "Tự động phóng ra tấn công kẻ địch gần nhất mỗi 10 giây gây 20 DMG.",
            PassiveRelicType.GhostCloak => "Cấp khung bất tử (i-frame) trong suốt thời gian Lướt (Dash), nội tại hồi chiêu 3 giây.",
            _ => "Chọn một Cổ vật Bị động trong Hành trang để trang bị vào ô này. Chỉ cổ vật đang trang bị mới kích hoạt hiệu ứng."
        };
    }

    public static string GetPassiveRelicIconKey(PassiveRelicType relic)
    {
        return relic switch
        {
            PassiveRelicType.MinuteHandJoint => "minute_hand",
            PassiveRelicType.GuardianBell => "guardian_bell",
            PassiveRelicType.AccelerationGear => "accel_gear",
            PassiveRelicType.CuckooBird => "cuckoo_bird",
            PassiveRelicType.GhostCloak => "ghost_cloak",
            _ => "tool_placeholder_sub"
        };
    }

    public static string GetActiveToolDisplayName(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => "Kim Giờ",
            GameplayHUDController.ActiveItemType.ReflectMirror => "Gương Phản Chiếu",
            GameplayHUDController.ActiveItemType.AcidBomb => "Bom Axit",
            GameplayHUDController.ActiveItemType.CountdownWatch => "Đồng Hồ Đếm Ngược",
            _ => "Chưa trang bị"
        };
    }

    public static string GetActiveToolDescription(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => "Kích hoạt [R]: Phi thẳng kim đồng hồ về phía trước gây 12 DMG mỗi phát. Có thể mua thêm tại Chợ Đen.",
            GameplayHUDController.ActiveItemType.ReflectMirror => "Kích hoạt [R] (5 lượt/Checkpoint): Tạo màn chắn gương phản xạ tia laser & đạn của kẻ địch dội ngược lại gây sát thương.",
            GameplayHUDController.ActiveItemType.AcidBomb => "Kích hoạt [R] (3 lượt/Checkpoint): Ném bình axit tạo làn sương độc tồn tại 15 giây, gây 10 HP/giây cho mọi kẻ địch trong vùng.",
            GameplayHUDController.ActiveItemType.CountdownWatch => "Kích hoạt [R] (1 lượt/Checkpoint): Trong 10 giây gây x2 sát thương và nhận x2 sát thương. Nếu hết 10s không gây sát thương lên địch sẽ tử vong ngay!",
            _ => "Chọn một Công cụ Chủ động trong Hành trang để trang bị vào ô [R]. Chỉ công cụ đang trang bị mới sử dụng được."
        };
    }

    public static string GetActiveToolIconKey(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => "clock_needle",
            GameplayHUDController.ActiveItemType.ReflectMirror => "reflect_mirror",
            GameplayHUDController.ActiveItemType.AcidBomb => "acid_bomb",
            GameplayHUDController.ActiveItemType.CountdownWatch => "countdown_watch",
            _ => "tool_placeholder_main"
        };
    }

    public static bool TryParseEquipmentId(string itemId, out GameplayHUDController.ActiveItemType activeTool, out PassiveRelicType passiveRelic)
    {
        activeTool = GameplayHUDController.ActiveItemType.None;
        passiveRelic = PassiveRelicType.None;
        if (string.IsNullOrEmpty(itemId)) return false;

        switch (itemId)
        {
            case "tool_clock_needle": activeTool = GameplayHUDController.ActiveItemType.ClockNeedle; return true;
            case "tool_reflect_mirror": activeTool = GameplayHUDController.ActiveItemType.ReflectMirror; return true;
            case "tool_acid_bomb": activeTool = GameplayHUDController.ActiveItemType.AcidBomb; return true;
            case "tool_countdown_watch": activeTool = GameplayHUDController.ActiveItemType.CountdownWatch; return true;
            case "relic_minute_hand": passiveRelic = PassiveRelicType.MinuteHandJoint; return true;
            case "relic_guardian_bell": passiveRelic = PassiveRelicType.GuardianBell; return true;
            case "relic_accel_gear": passiveRelic = PassiveRelicType.AccelerationGear; return true;
            case "relic_cuckoo_bird": passiveRelic = PassiveRelicType.CuckooBird; return true;
            case "relic_ghost_cloak": passiveRelic = PassiveRelicType.GhostCloak; return true;
            default: return false;
        }
    }

    public static bool TryParseMemoryShardBossId(string itemId, out BossId boss)
    {
        switch (itemId)
        {
            case "memory_shard_slums": boss = BossId.SlumsGolem; return true;
            case "memory_shard_factory": boss = BossId.FactoryMech; return true;
            case "memory_shard_sewers": boss = BossId.SewersDredger; return true;
            case "memory_shard_upper": boss = BossId.NobleLord; return true;
            default: boss = BossId.SlumsGolem; return false;
        }
    }

    public static void GrantPassiveRelic(PassiveRelicType relic)
    {
        if (relic == PassiveRelicType.None) return;
        switch (relic)
        {
            case PassiveRelicType.MinuteHandJoint: HasMinuteHandJoint = true; break;
            case PassiveRelicType.GuardianBell: HasGuardianBell = true; GuardianBellUsed = false; break;
            case PassiveRelicType.AccelerationGear: HasAccelerationGear = true; break;
            case PassiveRelicType.CuckooBird: HasCuckooBird = true; break;
            case PassiveRelicType.GhostCloak: HasGhostCloak = true; break;
        }
        SyncEquipmentInventoryEntries(notify: false);
        RefreshPassiveSlotView();
        OnStateChanged?.Invoke();
    }

    public static void EquipPassiveRelic(PassiveRelicType relic)
    {
        if (relic != PassiveRelicType.None && !OwnsPassiveRelic(relic)) return;
        EquippedPassiveRelic = relic;
        RefreshPassiveSlotView();
        OnStateChanged?.Invoke();
    }

    public static void UnequipPassiveRelic() => EquipPassiveRelic(PassiveRelicType.None);

    private static void RefreshPassiveSlotView()
    {
        bool equipped = EquippedPassiveRelic != PassiveRelicType.None && OwnsPassiveRelic(EquippedPassiveRelic);
        PassiveRelicType effective = equipped ? EquippedPassiveRelic : PassiveRelicType.None;
        ToolSlots[1].SlotLabel = "TRANG BỊ BỊ ĐỘNG (NỘI TẠI)";
        ToolSlots[1].ToolName = GetPassiveRelicDisplayName(effective);
        ToolSlots[1].Description = GetPassiveRelicDescription(effective);
        ToolSlots[1].IconKey = GetPassiveRelicIconKey(effective);
        ToolSlots[1].IsEquipped = equipped;
    }

    public static void GrantActiveTool(GameplayHUDController.ActiveItemType tool, int amount = 0)
    {
        switch (tool)
        {
            case GameplayHUDController.ActiveItemType.ClockNeedle:
                OwnsClockNeedle = true;
                ClockNeedleCount += amount > 0 ? amount : 24;
                break;
            case GameplayHUDController.ActiveItemType.ReflectMirror:
                OwnsReflectMirror = true;
                ReflectMirrorCharges = MaxReflectMirrorCharges;
                break;
            case GameplayHUDController.ActiveItemType.AcidBomb:
                OwnsAcidBomb = true;
                AcidBombCharges = MaxAcidBombCharges;
                break;
            case GameplayHUDController.ActiveItemType.CountdownWatch:
                OwnsCountdownWatch = true;
                CountdownWatchCharges = MaxCountdownWatchCharges;
                break;
        }
        SyncEquipmentInventoryEntries(notify: false);
        RefreshActiveSlotView();
        SyncHudActiveTool();
        OnStateChanged?.Invoke();
    }

    public static void EquipActiveTool(GameplayHUDController.ActiveItemType tool)
    {
        if (tool != GameplayHUDController.ActiveItemType.None && !OwnsActiveTool(tool)) return;
        EquippedActiveTool = tool;
        RefreshActiveSlotView();
        SyncHudActiveTool();
        OnStateChanged?.Invoke();
    }

    public static void UnequipActiveTool() => EquipActiveTool(GameplayHUDController.ActiveItemType.None);

    private static void RefreshActiveSlotView()
    {
        bool equipped = EquippedActiveTool != GameplayHUDController.ActiveItemType.None && OwnsActiveTool(EquippedActiveTool);
        GameplayHUDController.ActiveItemType effective = equipped ? EquippedActiveTool : GameplayHUDController.ActiveItemType.None;
        int count = GetActiveToolCount(effective);
        ToolSlots[0].SlotLabel = "TRANG BỊ CHỦ ĐỘNG [R]";
        ToolSlots[0].ToolName = equipped ? $"{GetActiveToolDisplayName(effective)} (x{count})" : "Chưa trang bị";
        ToolSlots[0].Description = GetActiveToolDescription(effective);
        ToolSlots[0].IconKey = GetActiveToolIconKey(effective);
        ToolSlots[0].IsEquipped = equipped;
    }

    public static GameplayHUDController.ActiveItemType CycleActiveTool()
    {
        // Chỉ đổi nhanh nếu đang có 1 công cụ chủ động được trang bị (không tự ý gắn khi ô đang trống)
        if (EquippedActiveTool == GameplayHUDController.ActiveItemType.None) return GameplayHUDController.ActiveItemType.None;
        var owned = new List<GameplayHUDController.ActiveItemType>();
        if (OwnsClockNeedle) owned.Add(GameplayHUDController.ActiveItemType.ClockNeedle);
        if (OwnsReflectMirror) owned.Add(GameplayHUDController.ActiveItemType.ReflectMirror);
        if (OwnsAcidBomb) owned.Add(GameplayHUDController.ActiveItemType.AcidBomb);
        if (OwnsCountdownWatch) owned.Add(GameplayHUDController.ActiveItemType.CountdownWatch);
        if (owned.Count <= 1) return EquippedActiveTool;

        int idx = owned.IndexOf(EquippedActiveTool);
        int nextIdx = (idx + 1) % owned.Count;
        EquipActiveTool(owned[nextIdx]);
        return EquippedActiveTool;
    }

    public static int GetActiveToolCount(GameplayHUDController.ActiveItemType tool)
    {
        return tool switch
        {
            GameplayHUDController.ActiveItemType.ClockNeedle => ClockNeedleCount,
            GameplayHUDController.ActiveItemType.ReflectMirror => ReflectMirrorCharges,
            GameplayHUDController.ActiveItemType.AcidBomb => AcidBombCharges,
            GameplayHUDController.ActiveItemType.CountdownWatch => CountdownWatchCharges,
            _ => 0
        };
    }

    public static bool TryConsumeActiveTool(GameplayHUDController.ActiveItemType tool)
    {
        if (tool == GameplayHUDController.ActiveItemType.None || EquippedActiveTool != tool) return false;
        switch (tool)
        {
            case GameplayHUDController.ActiveItemType.ClockNeedle:
                if (!OwnsClockNeedle || ClockNeedleCount <= 0) return false;
                ClockNeedleCount--;
                break;
            case GameplayHUDController.ActiveItemType.ReflectMirror:
                if (!OwnsReflectMirror || ReflectMirrorCharges <= 0) return false;
                ReflectMirrorCharges--;
                break;
            case GameplayHUDController.ActiveItemType.AcidBomb:
                if (!OwnsAcidBomb || AcidBombCharges <= 0) return false;
                AcidBombCharges--;
                break;
            case GameplayHUDController.ActiveItemType.CountdownWatch:
                if (!OwnsCountdownWatch || CountdownWatchCharges <= 0) return false;
                CountdownWatchCharges--;
                break;
            default:
                return false;
        }
        SyncEquipmentInventoryEntries(notify: false);
        RefreshActiveSlotView();
        SyncHudActiveTool();
        OnStateChanged?.Invoke();
        return true;
    }

    public static void SyncHudActiveTool()
    {
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetActiveItem(EquippedActiveTool, GetActiveToolCount(EquippedActiveTool));
        }
    }

    private static void UpsertInventoryItemExact(string id, string displayName, string description, InventoryCategory category, int exactQuantity, string iconKey)
    {
        for (int i = 0; i < InventoryItemList.Count; i++)
        {
            if (InventoryItemList[i].Id == id)
            {
                InventoryItemList[i].DisplayName = displayName;
                InventoryItemList[i].Description = description;
                InventoryItemList[i].Category = category;
                InventoryItemList[i].Quantity = exactQuantity;
                InventoryItemList[i].IconKey = iconKey;
                return;
            }
        }
        InventoryItemList.Add(new InventoryItemEntry
        {
            Id = id,
            DisplayName = displayName,
            Description = description,
            Category = category,
            Quantity = exactQuantity,
            IconKey = iconKey
        });
    }

    public static void SyncEquipmentInventoryEntries(bool notify = true)
    {
        // Active Tools (giữ trong Hành trang ngay cả khi tạm hết lượt = 0 để người chơi vẫn xem/trang bị lại)
        if (OwnsClockNeedle)
            UpsertInventoryItemExact("tool_clock_needle", GetActiveToolDisplayName(GameplayHUDController.ActiveItemType.ClockNeedle), GetActiveToolDescription(GameplayHUDController.ActiveItemType.ClockNeedle), InventoryCategory.ActiveTool, ClockNeedleCount, "clock_needle");
        if (OwnsReflectMirror)
            UpsertInventoryItemExact("tool_reflect_mirror", GetActiveToolDisplayName(GameplayHUDController.ActiveItemType.ReflectMirror), GetActiveToolDescription(GameplayHUDController.ActiveItemType.ReflectMirror), InventoryCategory.ActiveTool, ReflectMirrorCharges, "reflect_mirror");
        if (OwnsAcidBomb)
            UpsertInventoryItemExact("tool_acid_bomb", GetActiveToolDisplayName(GameplayHUDController.ActiveItemType.AcidBomb), GetActiveToolDescription(GameplayHUDController.ActiveItemType.AcidBomb), InventoryCategory.ActiveTool, AcidBombCharges, "acid_bomb");
        if (OwnsCountdownWatch)
            UpsertInventoryItemExact("tool_countdown_watch", GetActiveToolDisplayName(GameplayHUDController.ActiveItemType.CountdownWatch), GetActiveToolDescription(GameplayHUDController.ActiveItemType.CountdownWatch), InventoryCategory.ActiveTool, CountdownWatchCharges, "countdown_watch");

        // Passive Relics
        if (HasMinuteHandJoint)
            UpsertInventoryItemExact("relic_minute_hand", GetPassiveRelicDisplayName(PassiveRelicType.MinuteHandJoint), GetPassiveRelicDescription(PassiveRelicType.MinuteHandJoint), InventoryCategory.PassiveRelic, 1, "minute_hand");
        if (HasGuardianBell)
            UpsertInventoryItemExact("relic_guardian_bell", GetPassiveRelicDisplayName(PassiveRelicType.GuardianBell), GetPassiveRelicDescription(PassiveRelicType.GuardianBell), InventoryCategory.PassiveRelic, 1, "guardian_bell");
        if (HasAccelerationGear)
            UpsertInventoryItemExact("relic_accel_gear", GetPassiveRelicDisplayName(PassiveRelicType.AccelerationGear), GetPassiveRelicDescription(PassiveRelicType.AccelerationGear), InventoryCategory.PassiveRelic, 1, "accel_gear");
        if (HasCuckooBird)
            UpsertInventoryItemExact("relic_cuckoo_bird", GetPassiveRelicDisplayName(PassiveRelicType.CuckooBird), GetPassiveRelicDescription(PassiveRelicType.CuckooBird), InventoryCategory.PassiveRelic, 1, "cuckoo_bird");
        if (HasGhostCloak)
            UpsertInventoryItemExact("relic_ghost_cloak", GetPassiveRelicDisplayName(PassiveRelicType.GhostCloak), GetPassiveRelicDescription(PassiveRelicType.GhostCloak), InventoryCategory.PassiveRelic, 1, "ghost_cloak");

        if (notify) OnStateChanged?.Invoke();
    }

    public static void MarkBossDefeated(BossId boss)
    {
        bool firstClear = DefeatedBosses.Add(boss);
        if (boss == BossId.SlumsGolem)
        {
            if (MaxUnlockedLevel < SlumsBossLevelCap) MaxUnlockedLevel = SlumsBossLevelCap;
            HasWallJump = true;
            if (firstClear)
            {
                AddInventoryItem(
                    "memory_shard_slums",
                    "Mảnh Ký Ức #1 — Hơi Ấm Gác Mái (Ổ Chuột)",
                    "Pha lê ký ức hổ phách rơi ra từ Golem Phế Thải, lưu giữ ký ức ngày cha trao chú chó nhỏ và những buổi chiều chia nhau mẩu bánh trên mái tôn. Mở khóa Lv.7 & Nhảy Bám Tường.",
                    InventoryCategory.KeyItem,
                    1,
                    "memory_shard_slums");
            }
        }
        else if (boss == BossId.FactoryMech)
        {
            if (MaxUnlockedLevel < FactoryBossLevelCap) MaxUnlockedLevel = FactoryBossLevelCap;
            HasDoubleJump = true;
            HasTier3ElevatorKey = true;
            if (firstClear)
            {
                AddInventoryItem(
                    "memory_shard_factory",
                    "Mảnh Ký Ức #2 — Nhịp Lò Nung (Nhà Máy)",
                    "Pha lê ký ức lõi lửa rơi ra từ Quái Vật Cơ Khí, lưu giữ ký ức chạy dưới mưa chiều và sưởi ấm bên thùng lửa dưới chân ống khói. Mở khóa Lv.10, Nhảy Đôi & Thẻ Thang Máy Tầng 3.",
                    InventoryCategory.KeyItem,
                    1,
                    "memory_shard_factory");
            }
        }
        else if (boss == BossId.SewersDredger)
        {
            if (firstClear)
            {
                AddInventoryItem(
                    "memory_shard_sewers",
                    "Mảnh Ký Ức #3 — Đêm Đông Giữ Ấm (Cống Ngầm)",
                    "Mảnh ký ức ẩn từ Kẻ Nạo Vét dưới hồ axit — ký ức đêm đông chú chó cuộn tròn giữ ấm cho cậu bé bị sốt. Điều kiện quan trọng mở khóa True Ending.",
                    InventoryCategory.KeyItem,
                    1,
                    "memory_shard_sewers");
            }
        }
        else if (boss == BossId.NobleLord)
        {
            if (firstClear)
            {
                AddInventoryItem(
                    "memory_shard_upper",
                    "Mảnh Ký Ức Cuối — Vương Miện Thời Gian (Thượng Lưu)",
                    "Pha lê lam mang vương miện vàng rơi ra từ Đức Ông Quý Tộc (Baron Von Tempo) — ghép trọn vòng tròn ký ức và hé lộ sự thật sau giấc mơ thời gian.",
                    InventoryCategory.KeyItem,
                    1,
                    "memory_shard_upper");
            }
        }
        if (firstClear)
        {
            OnBossFirstDefeated?.Invoke(boss);
        }
        OnStateChanged?.Invoke();
    }

    public static bool IsBossDefeated(BossId boss) => DefeatedBosses.Contains(boss);

    public static int GetUpgradeCostForLevel(int targetLevel) => UpgradeCostByLevel[Mathf.Clamp(targetLevel, 1, UpgradeCostByLevel.Length) - 1];
    public static int GetNextUpgradeCost() => PlayerLevel >= MaxPlayerLevel ? 0 : GetUpgradeCostForLevel(PlayerLevel + 1);

    public static string GetRequiredBossNameForLevel(int targetLevel)
    {
        if (targetLevel <= InitialLevelCap) return string.Empty;
        if (targetLevel <= SlumsBossLevelCap) return "Golem Phế Thải (Boss Khu Ổ Chuột)";
        return "Quái Vật Cơ Khí (Boss Khu Nhà Máy)";
    }

    public static bool CanUpgradePlayerLevel(out string blockReason)
    {
        if (PlayerLevel >= MaxPlayerLevel)
        {
            blockReason = "Đã đạt cấp tối đa (Lv.10)";
            return false;
        }
        int nextLevel = PlayerLevel + 1;
        if (nextLevel > MaxUnlockedLevel)
        {
            blockReason = $"Cần đánh bại {GetRequiredBossNameForLevel(nextLevel)} để mở khóa Lv.{nextLevel}";
            return false;
        }
        int cost = GetUpgradeCostForLevel(nextLevel);
        if (TimeShards < cost)
        {
            blockReason = $"Thiếu {cost - TimeShards} Mảnh Thời Gian (cần {cost})";
            return false;
        }
        blockReason = string.Empty;
        return true;
    }

    public static bool TryUpgradePlayerLevel(out string failureReason)
    {
        if (!CanUpgradePlayerLevel(out failureReason)) return false;
        int nextLevel = PlayerLevel + 1;
        int cost = GetUpgradeCostForLevel(nextLevel);
        if (!TrySpendTimeShards(cost))
        {
            failureReason = $"Không đủ {cost} Mảnh Thời Gian";
            return false;
        }
        PlayerLevel = nextLevel;
        OnStateChanged?.Invoke();
        return true;
    }

    public static float GetMaxHealthForLevel(int level) => MaxHealthByLevel[Mathf.Clamp(level, 1, MaxHealthByLevel.Length) - 1];
    public static int GetBaseDamageForLevel(int level) => BaseDamageByLevel[Mathf.Clamp(level, 1, BaseDamageByLevel.Length) - 1];

    public static void SavePlayerHealth(float currentHealth)
    {
        SavedCurrentHealth = Mathf.Clamp(currentHealth, 0f, GetMaxHealthForLevel(PlayerLevel));
        HasSavedHealth = true;
    }

    public static void SaveClockTicks(float ticks) => SavedClockTicks = Mathf.Clamp(ticks, 0f, 12f);
    public static void SetGuardianBellUsed(bool used) => GuardianBellUsed = used;

    public static void SetCheckpoint(string sceneName, Vector3 position)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        HasCheckpoint = true;
        CheckpointSceneName = sceneName;
        CheckpointPosition = position;
    }

    public static void RequestCheckpointRespawn() => pendingCheckpointRespawn = HasCheckpoint;

    public static bool ConsumePendingCheckpointRespawn(string currentSceneName, out Vector3 position)
    {
        if (pendingCheckpointRespawn && HasCheckpoint && CheckpointSceneName == currentSceneName)
        {
            pendingCheckpointRespawn = false;
            position = CheckpointPosition;
            return true;
        }
        position = Vector3.zero;
        return false;
    }

    public static void NotifyCheckpointRested()
    {
        GuardianBellUsed = false;
        if (OwnsReflectMirror) ReflectMirrorCharges = MaxReflectMirrorCharges;
        if (OwnsAcidBomb) AcidBombCharges = MaxAcidBombCharges;
        if (OwnsCountdownWatch) CountdownWatchCharges = MaxCountdownWatchCharges;
        SyncEquipmentInventoryEntries(notify: false);
        RefreshActiveSlotView();
        SyncHudActiveTool();
        OnCheckpointRested?.Invoke();
        OnStateChanged?.Invoke();
    }

    public static void SetEquippedTool(int slotIndex, string toolName, string description, string iconKey, bool isEquipped = true)
    {
        if (slotIndex < 0 || slotIndex >= ToolSlots.Length) return;
        ToolSlots[slotIndex].ToolName = string.IsNullOrEmpty(toolName) ? "Chưa trang bị" : toolName;
        ToolSlots[slotIndex].Description = description ?? string.Empty;
        ToolSlots[slotIndex].IconKey = iconKey ?? string.Empty;
        ToolSlots[slotIndex].IsEquipped = isEquipped;
        OnStateChanged?.Invoke();
    }

    public static void AddInventoryItem(string id, string displayName, string description, InventoryCategory category, int amount = 1, string iconKey = "")
    {
        if (string.IsNullOrEmpty(id) || amount <= 0) return;
        for (int i = 0; i < InventoryItemList.Count; i++)
        {
            if (InventoryItemList[i].Id == id)
            {
                InventoryItemList[i].Quantity += amount;
                if (!string.IsNullOrEmpty(displayName)) InventoryItemList[i].DisplayName = displayName;
                if (!string.IsNullOrEmpty(description)) InventoryItemList[i].Description = description;
                if (!string.IsNullOrEmpty(iconKey)) InventoryItemList[i].IconKey = iconKey;
                OnStateChanged?.Invoke();
                return;
            }
        }
        InventoryItemList.Add(new InventoryItemEntry
        {
            Id = id,
            DisplayName = string.IsNullOrEmpty(displayName) ? id : displayName,
            Description = description ?? string.Empty,
            Category = category,
            Quantity = amount,
            IconKey = iconKey ?? string.Empty
        });
        OnStateChanged?.Invoke();
    }

    public static bool RemoveInventoryItem(string id, int amount = 1)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0) return false;
        for (int i = 0; i < InventoryItemList.Count; i++)
        {
            if (InventoryItemList[i].Id != id) continue;
            if (InventoryItemList[i].Quantity < amount) return false;
            InventoryItemList[i].Quantity -= amount;
            if (InventoryItemList[i].Quantity <= 0) InventoryItemList.RemoveAt(i);
            OnStateChanged?.Invoke();
            return true;
        }
        return false;
    }

    public static int GetItemCount(string id)
    {
        if (string.IsNullOrEmpty(id)) return 0;
        for (int i = 0; i < InventoryItemList.Count; i++)
            if (InventoryItemList[i].Id == id) return InventoryItemList[i].Quantity;
        return 0;
    }

    public static void CollectItem(CollectibleItem.ItemType itemType, string uniqueId)
    {
        if (!string.IsNullOrEmpty(uniqueId)) CollectedIds.Add(uniqueId);
        switch (itemType)
        {
            case CollectibleItem.ItemType.Key1_RustedGear:
                HasKey1 = true;
                AddInventoryItem("key1_rusted_gear", "Chìa Bánh Răng Rỉ", "Chìa khóa thứ nhất tìm thấy dưới Bãi Rác Đáy Vực. Cần đủ 2 chìa khóa để mở cổng sắt dẫn vào đấu trường Golem Phế Thải.", InventoryCategory.KeyItem, 1, "key1");
                break;
            case CollectibleItem.ItemType.Key2_BrassBoiler:
                HasKey2 = true;
                AddInventoryItem("key2_brass_boiler", "Chìa Van Đồng Thau", "Chìa khóa thứ hai giấu trên Gác Lửng Kho Hàng. Kết hợp với Chìa Bánh Răng Rỉ để mở khóa cổng Boss Khu ổ chuột.", InventoryCategory.KeyItem, 1, "key2");
                break;
            case CollectibleItem.ItemType.SilverCog:
                SilverCogs++;
                AddTimeShards(25);
                AddInventoryItem("silver_cog", "Bánh Răng Bạc", "Linh kiện đồng hồ quý hiếm (+25 Mảnh Thời Gian).", InventoryCategory.Material, 1, "silver_cog");
                break;
        }
        OnItemCollected?.Invoke(itemType);
        OnStateChanged?.Invoke();
    }

    public static void MarkCollected(string uniqueId)
    {
        if (!string.IsNullOrEmpty(uniqueId)) CollectedIds.Add(uniqueId);
    }

    public static bool IsCollected(string uniqueId) => !string.IsNullOrEmpty(uniqueId) && CollectedIds.Contains(uniqueId);

    public static void MarkWallBroken(string uniqueId)
    {
        if (!string.IsNullOrEmpty(uniqueId)) BrokenWalls.Add(uniqueId);
    }

    public static bool IsWallBroken(string uniqueId) => !string.IsNullOrEmpty(uniqueId) && BrokenWalls.Contains(uniqueId);

    public static SaveSnapshot ExportSnapshot(int slotIndex, string currentSceneName)
    {
        var snap = new SaveSnapshot
        {
            slotIndex = slotIndex,
            savedAtIso = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            lastSceneName = HasCheckpoint ? CheckpointSceneName : currentSceneName,
            checkpointPosition = CheckpointPosition,
            hasCheckpoint = HasCheckpoint,
            hasKey1 = HasKey1,
            hasKey2 = HasKey2,
            silverCogs = SilverCogs,
            timeShards = TimeShards,
            playerLevel = PlayerLevel,
            maxUnlockedLevel = MaxUnlockedLevel,
            hasWallJump = HasWallJump,
            hasDoubleJump = HasDoubleJump,
            hasTier3ElevatorKey = HasTier3ElevatorKey,
            elevatorPowerRestored = ElevatorPowerRestored,
            sewerLeftManholeOpened = SewerLeftManholeOpened,
            sewerFactoryShortcutOpened = SewerFactoryShortcutOpened,
            hasFathersKeepsake = HasFathersKeepsake,
            hasSeenIntroCutscene = HasSeenIntroCutscene,
            hasMinuteHandJoint = HasMinuteHandJoint,
            hasGuardianBell = HasGuardianBell,
            hasAccelerationGear = HasAccelerationGear,
            hasCuckooBird = HasCuckooBird,
            hasGhostCloak = HasGhostCloak,
            ownsClockNeedle = OwnsClockNeedle,
            ownsReflectMirror = OwnsReflectMirror,
            ownsAcidBomb = OwnsAcidBomb,
            ownsCountdownWatch = OwnsCountdownWatch,
            clockNeedleCount = ClockNeedleCount,
            reflectMirrorCharges = ReflectMirrorCharges,
            acidBombCharges = AcidBombCharges,
            countdownWatchCharges = CountdownWatchCharges,
            equippedActiveTool = (int)EquippedActiveTool,
            equippedPassiveRelic = (int)EquippedPassiveRelic,
            savedHealth = SavedCurrentHealth,
            savedClockTicks = SavedClockTicks,
            brokenWalls = new List<string>(BrokenWalls),
            collectedIds = new List<string>(CollectedIds),
            defeatedBosses = new List<int>()
        };
        foreach (BossId b in DefeatedBosses) snap.defeatedBosses.Add((int)b);
        return snap;
    }

    public static void ImportSnapshot(SaveSnapshot snap)
    {
        if (snap == null) return;
        ResetAllStateForNewGame();
        ActiveSaveSlot = snap.slotIndex;
        HasCheckpoint = snap.hasCheckpoint;
        CheckpointSceneName = snap.lastSceneName ?? string.Empty;
        CheckpointPosition = snap.checkpointPosition;
        HasKey1 = snap.hasKey1;
        HasKey2 = snap.hasKey2;
        SilverCogs = snap.silverCogs;
        TimeShards = snap.timeShards;
        PlayerLevel = Mathf.Clamp(snap.playerLevel, 1, MaxPlayerLevel);
        MaxUnlockedLevel = Mathf.Clamp(snap.maxUnlockedLevel, InitialLevelCap, MaxPlayerLevel);
        HasWallJump = snap.hasWallJump;
        HasDoubleJump = snap.hasDoubleJump;
        HasTier3ElevatorKey = snap.hasTier3ElevatorKey;
        ElevatorPowerRestored = snap.elevatorPowerRestored;
        SewerLeftManholeOpened = snap.sewerLeftManholeOpened;
        SewerFactoryShortcutOpened = snap.sewerFactoryShortcutOpened;
        HasFathersKeepsake = snap.hasFathersKeepsake;
        HasSeenIntroCutscene = snap.hasSeenIntroCutscene;
        HasMinuteHandJoint = snap.hasMinuteHandJoint;
        HasGuardianBell = snap.hasGuardianBell;
        HasAccelerationGear = snap.hasAccelerationGear;
        HasCuckooBird = snap.hasCuckooBird;
        HasGhostCloak = snap.hasGhostCloak;
        OwnsClockNeedle = snap.ownsClockNeedle;
        OwnsReflectMirror = snap.ownsReflectMirror;
        OwnsAcidBomb = snap.ownsAcidBomb;
        OwnsCountdownWatch = snap.ownsCountdownWatch;
        ClockNeedleCount = snap.clockNeedleCount;
        ReflectMirrorCharges = snap.reflectMirrorCharges;
        AcidBombCharges = snap.acidBombCharges;
        CountdownWatchCharges = snap.countdownWatchCharges;
        SavedCurrentHealth = snap.savedHealth > 0 ? snap.savedHealth : GetMaxHealthForLevel(PlayerLevel);
        HasSavedHealth = true;
        SavedClockTicks = snap.savedClockTicks;
        if (snap.brokenWalls != null) foreach (string w in snap.brokenWalls) BrokenWalls.Add(w);
        if (snap.collectedIds != null) foreach (string c in snap.collectedIds) CollectedIds.Add(c);
        if (snap.defeatedBosses != null) foreach (int b in snap.defeatedBosses) DefeatedBosses.Add((BossId)b);
        if (DefeatedBosses.Contains(BossId.SlumsGolem)) HasWallJump = true;
        if (DefeatedBosses.Contains(BossId.FactoryMech))
        {
            HasDoubleJump = true;
            HasTier3ElevatorKey = true;
        }
        SyncEquipmentInventoryEntries(notify: false);
        if (HasKey1) UpsertInventoryItemExact("key1_rusted_gear", "Chìa Bánh Răng Rỉ", "Chìa khóa thứ nhất tìm thấy dưới Bãi Rác Đáy Vực.", InventoryCategory.KeyItem, 1, "key1");
        if (HasKey2) UpsertInventoryItemExact("key2_brass_boiler", "Chìa Van Đồng Thau", "Chìa khóa thứ hai giấu trên Gác Lửng Kho Hàng.", InventoryCategory.KeyItem, 1, "key2");
        if (SilverCogs > 0) UpsertInventoryItemExact("silver_cog", "Bánh Răng Bạc", "Linh kiện đồng hồ quý hiếm (+25 Mảnh Thời Gian).", InventoryCategory.Material, SilverCogs, "silver_cog");
        if (HasFathersKeepsake) UpsertInventoryItemExact("fathers_keepsake", "Kỷ Vật Của Cha", "Chiếc đồng hồ quả quýt mạ vàng ấm áp.", InventoryCategory.KeyItem, 1, "fathers_keepsake");
        if (DefeatedBosses.Contains(BossId.SlumsGolem))
            UpsertInventoryItemExact("memory_shard_slums", "Mảnh Ký Ức #1 — Hơi Ấm Gác Mái (Ổ Chuột)", "Pha lê ký ức hổ phách rơi ra từ Golem Phế Thải, lưu giữ ký ức ngày cha trao chú chó nhỏ và những buổi chiều chia nhau mẩu bánh trên mái tôn.", InventoryCategory.KeyItem, 1, "memory_shard_slums");
        if (DefeatedBosses.Contains(BossId.FactoryMech))
            UpsertInventoryItemExact("memory_shard_factory", "Mảnh Ký Ức #2 — Nhịp Lò Nung (Nhà Máy)", "Pha lê ký ức lõi lửa rơi ra từ Quái Vật Cơ Khí, lưu giữ ký ức chạy dưới mưa chiều và sưởi ấm bên thùng lửa dưới chân ống khói.", InventoryCategory.KeyItem, 1, "memory_shard_factory");
        if (DefeatedBosses.Contains(BossId.SewersDredger))
            UpsertInventoryItemExact("memory_shard_sewers", "Mảnh Ký Ức #3 — Đêm Đông Giữ Ấm (Cống Ngầm)", "Mảnh ký ức ẩn từ Kẻ Nạo Vét dưới hồ axit — ký ức đêm đông chú chó cuộn tròn giữ ấm cho cậu bé bị sốt.", InventoryCategory.KeyItem, 1, "memory_shard_sewers");
        if (DefeatedBosses.Contains(BossId.NobleLord))
            UpsertInventoryItemExact("memory_shard_upper", "Mảnh Ký Ức Cuối — Vương Miện Thời Gian (Thượng Lưu)", "Pha lê lam mang vương miện vàng rơi ra từ Đức Ông Quý Tộc (Baron Von Tempo) — ghép trọn vòng tròn ký ức.", InventoryCategory.KeyItem, 1, "memory_shard_upper");
        EquipActiveTool((GameplayHUDController.ActiveItemType)snap.equippedActiveTool);
        EquipPassiveRelic((PassiveRelicType)snap.equippedPassiveRelic);
        if (HasCheckpoint) RequestCheckpointRespawn();
        OnStateChanged?.Invoke();
    }
}
