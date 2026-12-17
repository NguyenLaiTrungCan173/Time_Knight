using UnityEngine;

/// <summary>
/// Cửa chắn cơ khí trong Khu Cống Ngầm tự mở vĩnh viễn khi đạt mốc tiến trình:
/// - AfterSewersBoss: mở cửa dưới-phải Phòng Boss sau khi hạ Sunken Dredger.
/// - AfterFactoryShortcut: mở cổng hành lang nóc Phòng Boss sau khi đã leo từ Cống lên Nhà Máy lần đầu.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class SewerProgressionGate : MonoBehaviour
{
    public enum UnlockCondition
    {
        AfterSewersBoss,
        AfterFactoryShortcut
    }

    [SerializeField] private UnlockCondition condition = UnlockCondition.AfterSewersBoss;
    [SerializeField] private string unlockToastTitle = "CỬA VAN ĐÃ MỞ!";
    [SerializeField] private string unlockToastBody = "Lối lên trục ống dẫn tới Nhà Máy đã thông!";

    private bool opened;

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += EvaluateState;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= EvaluateState;
    }

    private void Start()
    {
        EvaluateStateSilent();
    }

    private bool IsConditionMet()
    {
        return condition == UnlockCondition.AfterSewersBoss
            ? SlumWorldState.IsBossDefeated(SlumWorldState.BossId.SewersDredger)
            : SlumWorldState.SewerFactoryShortcutOpened;
    }

    private void EvaluateStateSilent()
    {
        if (IsConditionMet())
        {
            opened = true;
            gameObject.SetActive(false);
        }
    }

    private void EvaluateState()
    {
        if (opened || !IsConditionMet()) return;
        opened = true;
        if (GameplayHUDController.Instance != null && !string.IsNullOrEmpty(unlockToastTitle))
        {
            GameplayHUDController.Instance.ShowNotification(unlockToastTitle, unlockToastBody);
        }
        gameObject.SetActive(false);
    }

    public void Configure(UnlockCondition cond, string title, string body)
    {
        condition = cond;
        unlockToastTitle = title;
        unlockToastBody = body;
    }
}
