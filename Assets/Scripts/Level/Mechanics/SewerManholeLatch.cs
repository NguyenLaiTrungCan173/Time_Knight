using UnityEngine;

/// <summary>Chốt Nắp Cống Trái: chém 3 nhát từ dưới lên (SEW-04) để mở vĩnh viễn lối tắt về Nhà (Slum_Room_01).</summary>
[RequireComponent(typeof(Collider2D))]
public class SewerManholeLatch : MonoBehaviour, IDamageable
{
    [SerializeField] private int hitsRequired = 3;
    [SerializeField] private RoomExit linkedExit;
    private int currentHits;

    private void Start()
    {
        if (SlumWorldState.SewerLeftManholeOpened)
        {
            UnlockImmediate();
        }
        else if (linkedExit != null)
        {
            linkedExit.gameObject.SetActive(false);
        }
    }

    public bool TakeDamage(int amount, Vector2 attackerPosition, float knockbackForce = 8f)
    {
        if (SlumWorldState.SewerLeftManholeOpened) return false;
        currentHits++;
        if (currentHits >= hitsRequired)
        {
            SlumWorldState.SetSewerLeftManholeOpened(true);
            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
            UnlockImmediate();
            if (GameplayHUDController.Instance != null)
                GameplayHUDController.Instance.ShowNotification("ĐÃ MỞ NẮP CỐNG TRÁI!", "Lối tắt dẫn thẳng về Nhà (Slum_Room_01) đã thông!");
        }
        return true;
    }

    private void UnlockImmediate()
    {
        if (linkedExit != null) linkedExit.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
