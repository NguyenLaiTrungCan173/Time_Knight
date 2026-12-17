#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Cửa sổ Editor Debug (Tools > Time Knight > Debug Abilities) giúp bật/tắt nhanh
/// mọi khả năng chưa đạt điều kiện của nhân vật cả TRƯỚC và TRONG khi nhấn Play.
/// </summary>
public class TimeKnightDebugWindow : EditorWindow
{
    private Vector2 scrollPos;

    [MenuItem("Tools/Time Knight/Debug Abilities & Progression")]
    public static void ShowWindow()
    {
        var window = GetWindow<TimeKnightDebugWindow>("TK Debug Abilities");
        window.minSize = new Vector2(340f, 460f);
        window.Show();
    }

    private void OnInspectorUpdate()
    {
        if (EditorApplication.isPlaying) Repaint();
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        EditorGUILayout.LabelField("TIME KNIGHT · DEBUG ABILITIES TOOL", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            EditorApplication.isPlaying
                ? "Đang ở Play Mode: Bật/tắt có hiệu lực NGAY LẬP TỨC. Có thể nhấn phím F1 trong Game View để mở bảng nhanh."
                : "Đang ở Edit Mode: Tick 'Tự áp dụng khi nhấn Play' để tự mở các kỹ năng đã chọn ngay khi bấm Play ở bất kỳ Scene nào.",
            MessageType.Info);

        EditorGUILayout.Space(6f);

        if (!EditorApplication.isPlaying)
        {
            DrawEditModePrePlaySection();
        }
        else
        {
            DrawPlayModeLiveSection();
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawEditModePrePlaySection()
    {
        bool autoApply = EditorPrefs.GetBool(AbilityDebugOverlay.PrefAutoApply, false);
        bool newAutoApply = EditorGUILayout.ToggleLeft("Tự động áp dụng Debug Overrides khi nhấn Play", autoApply, EditorStyles.boldLabel);
        if (newAutoApply != autoApply) EditorPrefs.SetBool(AbilityDebugOverlay.PrefAutoApply, newAutoApply);

        EditorGUI.BeginDisabledGroup(!newAutoApply);
        EditorGUILayout.Space(4f);
        DrawPrefToggle(AbilityDebugOverlay.PrefWallJump, "Mở khóa Nhảy Bám Tường (Wall Jump · Boss 1)");
        DrawPrefToggle(AbilityDebugOverlay.PrefDoubleJump, "Mở khóa Nhảy Đôi (Double Jump · Boss 2)");
        DrawPrefToggle(AbilityDebugOverlay.PrefBossKeys, "Có sẵn Chìa khóa Boss 1 (Key1 + Key2)");
        DrawPrefToggle(AbilityDebugOverlay.PrefTier3Key, "Có sẵn Thẻ Thang Máy Tầng 3");
        DrawPrefToggle(AbilityDebugOverlay.PrefAllToolsRelics, "Mở khóa TẤT CẢ Cổ vật + Công cụ + Kỹ năng");
        DrawPrefToggle(AbilityDebugOverlay.PrefFullEnergy, "Vào game đầy Máu + 12/12 Năng lượng Đồng hồ");

        EditorGUILayout.Space(8f);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Chọn tất cả"))
        {
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefWallJump, true);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefDoubleJump, true);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefBossKeys, true);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefTier3Key, true);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefAllToolsRelics, true);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefFullEnergy, true);
        }
        if (GUILayout.Button("Tắt hết"))
        {
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefWallJump, false);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefDoubleJump, false);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefBossKeys, false);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefTier3Key, false);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefAllToolsRelics, false);
            EditorPrefs.SetBool(AbilityDebugOverlay.PrefFullEnergy, false);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUI.EndDisabledGroup();
    }

    private void DrawPlayModeLiveSection()
    {
        EditorGUILayout.LabelField("1. Kỹ năng Di chuyển (Bypass điều kiện Boss)", EditorStyles.boldLabel);
        bool wallJump = EditorGUILayout.Toggle("Nhảy Bám Tường (Wall Jump)", SlumWorldState.HasWallJump);
        if (wallJump != SlumWorldState.HasWallJump) SlumWorldState.DebugSetWallJump(wallJump);

        bool doubleJump = EditorGUILayout.Toggle("Nhảy Đôi (Double Jump)", SlumWorldState.HasDoubleJump);
        if (doubleJump != SlumWorldState.HasDoubleJump) SlumWorldState.DebugSetDoubleJump(doubleJump);

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField($"2. Chỉ số & Tài nguyên (Lv.{SlumWorldState.PlayerLevel}/{SlumWorldState.MaxUnlockedLevel} · {SlumWorldState.TimeShards} Mảnh)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Đầy Máu + 12 Mốc")) AbilityDebugOverlay.RefillHealthAndEnergy();
        if (GUILayout.Button("+500 Mảnh Thời Gian")) SlumWorldState.AddTimeShards(500);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Level +1")) SlumWorldState.SetPlayerLevel(SlumWorldState.PlayerLevel + 1);
        if (GUILayout.Button("Max Lv.10"))
        {
            SlumWorldState.SetMaxUnlockedLevel(SlumWorldState.MaxPlayerLevel);
            SlumWorldState.SetPlayerLevel(SlumWorldState.MaxPlayerLevel);
            AbilityDebugOverlay.RefillHealthAndEnergy();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("3. Cổ vật Bị động (Mở & Trang bị ngay)", EditorStyles.boldLabel);
        DrawLivePassive(SlumWorldState.PassiveRelicType.MinuteHandJoint, "Khớp Nối Kim Phút (+40% tầm đánh)");
        DrawLivePassive(SlumWorldState.PassiveRelicType.GuardianBell, "Chuông Bảo Hộ (Miễn 1 đòn chí mạng)");
        DrawLivePassive(SlumWorldState.PassiveRelicType.AccelerationGear, "Bánh Răng Gia Tốc (1.5 mốc/đòn)");
        DrawLivePassive(SlumWorldState.PassiveRelicType.CuckooBird, "Chim Cúc Cu (Phóng 20 DMG/10s)");
        DrawLivePassive(SlumWorldState.PassiveRelicType.GhostCloak, "Khăn Choàng Bóng Ma (Dash bất tử)");

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("4. Công cụ Chủ động [R] (Cấp & Trang bị)", EditorStyles.boldLabel);
        DrawLiveTool(GameplayHUDController.ActiveItemType.ClockNeedle, "Kim Giờ (+24)", 24);
        DrawLiveTool(GameplayHUDController.ActiveItemType.ReflectMirror, "Gương Phản Chiếu (x5)", 0);
        DrawLiveTool(GameplayHUDController.ActiveItemType.AcidBomb, "Bom Axit (x3)", 0);
        DrawLiveTool(GameplayHUDController.ActiveItemType.CountdownWatch, "Đồng Hồ Đếm Ngược (x1)", 0);

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("5. Chìa khóa & Boss", EditorStyles.boldLabel);
        bool keys = SlumWorldState.HasKey1 && SlumWorldState.HasKey2;
        bool newKeys = EditorGUILayout.Toggle("Chìa khóa Boss 1 (Key1+2)", keys);
        if (newKeys != keys) SlumWorldState.DebugSetBossKeys(newKeys, newKeys);

        bool t3 = EditorGUILayout.Toggle("Thẻ Thang Máy Tầng 3", SlumWorldState.HasTier3ElevatorKey);
        if (t3 != SlumWorldState.HasTier3ElevatorKey) SlumWorldState.DebugSetTier3ElevatorKey(t3);

        bool power = EditorGUILayout.Toggle("Điện Thang Máy", SlumWorldState.ElevatorPowerRestored);
        if (power != SlumWorldState.ElevatorPowerRestored) SlumWorldState.SetElevatorPowerRestored(power);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Đánh dấu Hạ Boss 1")) SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.SlumsGolem);
        if (GUILayout.Button("Đánh dấu Hạ Boss 2")) SlumWorldState.MarkBossDefeated(SlumWorldState.BossId.FactoryMech);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10f);
        GUI.backgroundColor = new Color(0.4f, 0.9f, 0.55f);
        if (GUILayout.Button("MỞ KHÓA TẤT CẢ KHẢ NĂNG & TRANG BỊ", GUILayout.Height(30f)))
        {
            SlumWorldState.DebugUnlockAllAbilities();
            AbilityDebugOverlay.RefillHealthAndEnergy();
        }
        GUI.backgroundColor = new Color(0.95f, 0.45f, 0.45f);
        if (GUILayout.Button("Reset toàn bộ về New Game"))
        {
            SlumWorldState.ResetAllStateForNewGame();
        }
        GUI.backgroundColor = Color.white;
    }

    private static void DrawPrefToggle(string prefKey, string label)
    {
        bool val = EditorPrefs.GetBool(prefKey, false);
        bool next = EditorGUILayout.ToggleLeft(label, val);
        if (next != val) EditorPrefs.SetBool(prefKey, next);
    }

    private static void DrawLivePassive(SlumWorldState.PassiveRelicType relic, string label)
    {
        bool equipped = SlumWorldState.EquippedPassiveRelic == relic && SlumWorldState.OwnsPassiveRelic(relic);
        string tag = equipped ? "[ĐANG GẮN] " : (SlumWorldState.OwnsPassiveRelic(relic) ? "[ĐÃ CÓ] " : "");
        if (GUILayout.Button(tag + label))
        {
            SlumWorldState.GrantPassiveRelic(relic);
            SlumWorldState.EquipPassiveRelic(relic);
        }
    }

    private static void DrawLiveTool(GameplayHUDController.ActiveItemType tool, string label, int amount)
    {
        bool equipped = SlumWorldState.EquippedActiveTool == tool && SlumWorldState.OwnsActiveTool(tool);
        string tag = equipped ? "[ĐANG CẦM] " : "";
        if (GUILayout.Button(tag + label))
        {
            SlumWorldState.GrantActiveTool(tool, amount);
            SlumWorldState.EquipActiveTool(tool);
        }
    }
}
#endif
