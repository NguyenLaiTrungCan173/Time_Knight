#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Runtime Debug Overlay cho phép bật/tắt nhanh mọi kỹ năng, cổ vật, công cụ và tiến trình
/// chưa đạt điều kiện của nhân vật trong Play Mode (nhấn phím F1 để ẩn/hiện).
/// Tự động áp dụng các cấu hình bật sẵn từ Editor Window (Tools > Time Knight > Debug Abilities).
/// </summary>
public class AbilityDebugOverlay : MonoBehaviour
{
    public const string PrefAutoApply = "TK_Debug_AutoApply";
    public const string PrefWallJump = "TK_Debug_WallJump";
    public const string PrefDoubleJump = "TK_Debug_DoubleJump";
    public const string PrefTier3Key = "TK_Debug_Tier3Key";
    public const string PrefBossKeys = "TK_Debug_BossKeys";
    public const string PrefAllToolsRelics = "TK_Debug_AllToolsRelics";
    public const string PrefFullEnergy = "TK_Debug_FullEnergy";

    private static AbilityDebugOverlay instance;
    private bool isOpen;
    private Rect windowRect = new Rect(18f, 18f, 350f, 560f);
    private Vector2 scrollPos;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;

        GameObject host = new GameObject("[TimeKnight_DebugOverlay]");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<AbilityDebugOverlay>();
        instance.ApplyStartupEditorOverrides();
    }

    private void ApplyStartupEditorOverrides()
    {
#if UNITY_EDITOR
        if (!EditorPrefs.GetBool(PrefAutoApply, false)) return;

        if (EditorPrefs.GetBool(PrefWallJump, false)) SlumWorldState.DebugSetWallJump(true);
        if (EditorPrefs.GetBool(PrefDoubleJump, false)) SlumWorldState.DebugSetDoubleJump(true);
        if (EditorPrefs.GetBool(PrefTier3Key, false)) SlumWorldState.DebugSetTier3ElevatorKey(true);
        if (EditorPrefs.GetBool(PrefBossKeys, false)) SlumWorldState.DebugSetBossKeys(true, true);
        if (EditorPrefs.GetBool(PrefAllToolsRelics, false)) SlumWorldState.DebugUnlockAllAbilities();
        if (EditorPrefs.GetBool(PrefFullEnergy, false)) RefillHealthAndEnergy();
#endif
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            isOpen = !isOpen;
        }
    }

    private void OnGUI()
    {
        // Ẩn overlay debug trong lúc đang phát cutscene / ending toàn màn hình
        if (!isOpen && (StoryCutsceneController.IsAnyPlaying || EndingController.IsAnyShowing))
            return;

        // Gợi ý nhỏ góc trên phải khi đóng để dễ nhớ phím F1
        if (!isOpen)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.55f);
            GUI.Label(new Rect(Screen.width - 175f, 8f, 168f, 22f), "[F1] Debug Abilities");
            GUI.color = Color.white;
            return;
        }

        windowRect.height = Mathf.Min(600f, Screen.height - 36f);
        windowRect = GUI.Window(849102, windowRect, DrawWindow, "TIME KNIGHT · DEBUG ABILITIES [F1]");
    }

    private void DrawWindow(int id)
    {
        scrollPos = GUILayout.BeginScrollView(scrollPos);

        // 1. Kỹ năng di chuyển
        GUILayout.Label("<b>1. KỸ NĂNG DI CHUYỂN (BYPASS BOSS)</b>", RichLabel());
        bool wallJump = GUILayout.Toggle(SlumWorldState.HasWallJump, " Nhảy Bám Tường (Wall Jump · Boss 1)");
        if (wallJump != SlumWorldState.HasWallJump) SlumWorldState.DebugSetWallJump(wallJump);

        bool doubleJump = GUILayout.Toggle(SlumWorldState.HasDoubleJump, " Nhảy Đôi (Double Jump · Boss 2)");
        if (doubleJump != SlumWorldState.HasDoubleJump) SlumWorldState.DebugSetDoubleJump(doubleJump);

        if (GUILayout.Button("Mở cả Wall Jump + Double Jump"))
        {
            SlumWorldState.DebugSetWallJump(true);
            SlumWorldState.DebugSetDoubleJump(true);
        }

        GUILayout.Space(8f);

        // 2. Chỉ số & Tài nguyên
        GUILayout.Label($"<b>2. CHỈ SỐ (Lv.{SlumWorldState.PlayerLevel}/{SlumWorldState.MaxUnlockedLevel} · {SlumWorldState.TimeShards} Mảnh)</b>", RichLabel());
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Đầy Máu + 12 Mốc")) RefillHealthAndEnergy();
        if (GUILayout.Button("+500 Mảnh")) SlumWorldState.AddTimeShards(500);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Level +1")) SlumWorldState.SetPlayerLevel(SlumWorldState.PlayerLevel + 1);
        if (GUILayout.Button("Max Lv.10"))
        {
            SlumWorldState.SetMaxUnlockedLevel(SlumWorldState.MaxPlayerLevel);
            SlumWorldState.SetPlayerLevel(SlumWorldState.MaxPlayerLevel);
            RefillHealthAndEnergy();
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);

        // 3. Cổ vật bị động (Mở & Gắn luôn)
        GUILayout.Label("<b>3. CỔ VẬT BỊ ĐỘNG (MỞ & TRANG BỊ)</b>", RichLabel());
        DrawPassiveButton(SlumWorldState.PassiveRelicType.MinuteHandJoint, "Khớp Nối Kim Phút (+40% tầm kiếm)");
        DrawPassiveButton(SlumWorldState.PassiveRelicType.GuardianBell, "Chuông Bảo Hộ (Miễn 1 đòn chí mạng)");
        DrawPassiveButton(SlumWorldState.PassiveRelicType.AccelerationGear, "Bánh Răng Gia Tốc (1.5 mốc/đòn)");
        DrawPassiveButton(SlumWorldState.PassiveRelicType.CuckooBird, "Chim Cúc Cu (Tự bắn 20 DMG/10s)");
        DrawPassiveButton(SlumWorldState.PassiveRelicType.GhostCloak, "Khăn Choàng Bóng Ma (Dash bất tử)");

        GUILayout.Space(8f);

        // 4. Công cụ chủ động [R]
        GUILayout.Label("<b>4. CÔNG CỤ CHỦ ĐỘNG [R] (CẤP & TRANG BỊ)</b>", RichLabel());
        DrawActiveToolButton(GameplayHUDController.ActiveItemType.ClockNeedle, "Kim Giờ (+24)", 24);
        DrawActiveToolButton(GameplayHUDController.ActiveItemType.ReflectMirror, "Gương Phản Chiếu (x5)", 0);
        DrawActiveToolButton(GameplayHUDController.ActiveItemType.AcidBomb, "Bom Axit (x3)", 0);
        DrawActiveToolButton(GameplayHUDController.ActiveItemType.CountdownWatch, "Đồng Hồ Đếm Ngược (x1)", 0);

        GUILayout.Space(8f);

        // 5. Chìa khóa & Tiến trình
        GUILayout.Label("<b>5. CHÌA KHÓA & TIẾN TRÌNH</b>", RichLabel());
        bool keys = SlumWorldState.HasKey1 && SlumWorldState.HasKey2;
        bool newKeys = GUILayout.Toggle(keys, " Chìa khóa Boss 1 (Key1 + Key2)");
        if (newKeys != keys) SlumWorldState.DebugSetBossKeys(newKeys, newKeys);

        bool t3 = GUILayout.Toggle(SlumWorldState.HasTier3ElevatorKey, " Thẻ Thang Máy Tầng 3");
        if (t3 != SlumWorldState.HasTier3ElevatorKey) SlumWorldState.DebugSetTier3ElevatorKey(t3);

        bool power = GUILayout.Toggle(SlumWorldState.ElevatorPowerRestored, " Đã khôi phục Điện Thang Máy");
        if (power != SlumWorldState.ElevatorPowerRestored) SlumWorldState.SetElevatorPowerRestored(power);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Hạ Boss 1 (Slums)")) SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.SlumsGolem);
        if (GUILayout.Button("Hạ Boss 2 (Factory)")) SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.FactoryMech);
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);

        // 6. Tác vụ nhanh
        GUI.backgroundColor = new Color(0.35f, 0.85f, 0.55f);
        if (GUILayout.Button("MỞ KHÓA TẤT CẢ KHẢ NĂNG & ĐỒ", GUILayout.Height(28f)))
        {
            SlumWorldState.DebugUnlockAllAbilities();
            RefillHealthAndEnergy();
        }
        GUI.backgroundColor = new Color(0.95f, 0.45f, 0.45f);
        if (GUILayout.Button("Reset toàn bộ trạng thái về New Game"))
        {
            SlumWorldState.ResetAllStateForNewGame();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.EndScrollView();
        GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
    }

    private void DrawPassiveButton(SlumWorldState.PassiveRelicType relic, string label)
    {
        bool equipped = SlumWorldState.EquippedPassiveRelic == relic && SlumWorldState.OwnsPassiveRelic(relic);
        string prefix = equipped ? "[ĐANG GẮN] " : (SlumWorldState.OwnsPassiveRelic(relic) ? "[ĐÃ CÓ] " : "");
        if (GUILayout.Button(prefix + label))
        {
            SlumWorldState.GrantPassiveRelic(relic);
            SlumWorldState.EquipPassiveRelic(relic);
        }
    }

    private void DrawActiveToolButton(GameplayHUDController.ActiveItemType tool, string label, int amount)
    {
        bool equipped = SlumWorldState.EquippedActiveTool == tool && SlumWorldState.OwnsActiveTool(tool);
        string prefix = equipped ? "[ĐANG CẦM] " : "";
        if (GUILayout.Button(prefix + label))
        {
            SlumWorldState.GrantActiveTool(tool, amount);
            SlumWorldState.EquipActiveTool(tool);
        }
    }

    public static void RefillHealthAndEnergy()
    {
        PlayerHealth ph = FindAnyObjectByType<PlayerHealth>();
        if (ph != null) ph.HealFull();

        PlayerClockEnergy energy = FindAnyObjectByType<PlayerClockEnergy>();
        if (energy != null) energy.SetTicks(energy.MaxTicks);
    }

    private static GUIStyle RichLabel()
    {
        return new GUIStyle(GUI.skin.label) { richText = true };
    }
}
#endif
