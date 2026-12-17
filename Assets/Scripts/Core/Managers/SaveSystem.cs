using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Hệ thống Lưu / Tải tiến trình 3 ô Save File dạng JSON theo GDD Time Knight (Phần 7.1).
/// Tự động lưu khi ngồi tại Ghế Checkpoint hoặc hạ Boss.
/// </summary>
public static class SaveSystem
{
    public const int MaxSlots = 3;

    private static string SaveDir => Path.Combine(Application.persistentDataPath, "TimeKnightSaves");

    private static string GetSlotPath(int slotIndex)
    {
        int clamped = Mathf.Clamp(slotIndex, 1, MaxSlots);
        return Path.Combine(SaveDir, $"save_slot_{clamped}.json");
    }

    public static bool HasSave(int slotIndex)
    {
        return File.Exists(GetSlotPath(slotIndex));
    }

    public static void SaveSlot(int slotIndex)
    {
        try
        {
            Directory.CreateDirectory(SaveDir);
            string sceneName = SceneManager.GetActiveScene().name;
            SlumWorldState.SaveSnapshot snap = SlumWorldState.ExportSnapshot(slotIndex, sceneName);
            string json = JsonUtility.ToJson(snap, true);
            File.WriteAllText(GetSlotPath(slotIndex), json);
            Debug.Log($"[SaveSystem] Saved Slot {slotIndex} ({sceneName}, Lv.{snap.playerLevel}, {snap.timeShards} Shards).");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveSystem] Failed to save slot {slotIndex}: {ex.Message}");
        }
    }

    public static SlumWorldState.SaveSnapshot ReadSlotPreview(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (!File.Exists(path)) return null;
        try
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SlumWorldState.SaveSnapshot>(json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveSystem] Failed to read slot {slotIndex}: {ex.Message}");
            return null;
        }
    }

    public static bool LoadSlotAndTransition(int slotIndex, string fallbackStartScene = "Slum_Room_01")
    {
        SlumWorldState.SaveSnapshot snap = ReadSlotPreview(slotIndex);
        if (snap == null) return false;

        SlumWorldState.ImportSnapshot(snap);
        string targetScene = string.IsNullOrEmpty(snap.lastSceneName) ? fallbackStartScene : snap.lastSceneName;
        SceneFader.Instance.FadeToScene(targetScene, 0.5f);
        return true;
    }

    public static bool DeleteSlot(int slotIndex)
    {
        try
        {
            string path = GetSlotPath(slotIndex);
            if (!File.Exists(path)) return false;
            File.Delete(path);
            Debug.Log($"[SaveSystem] Deleted Slot {slotIndex} ({path}).");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveSystem] Failed to delete slot {slotIndex}: {ex.Message}");
            return false;
        }
    }
}
