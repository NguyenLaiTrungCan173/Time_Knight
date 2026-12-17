using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Điều phối đấu trường Boss:
/// - Khi người chơi bước vào vùng kích hoạt (sau cửa trái): kích hoạt Boss và ĐÓNG SẬP cửa bên trái.
/// - Cửa thoát bên phải giữ khóa kín suốt trận đấu; CHỈ mở khi Boss bị tiêu diệt (đồng thời mở lại cửa trái).
/// - Nếu người chơi chết và hồi sinh tại Checkpoint: reset trạng thái trận đấu và mở lại cửa trái để vào đánh lại.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class BossArenaController : MonoBehaviour
{
    [Header("Định danh Boss")]
    [SerializeField] private SlumWorldState.BossId bossId = SlumWorldState.BossId.SlumsGolem;
    [SerializeField] private string bossDisplayName = "GOLEM PHẾ THẢI";
    [SerializeField] private string bossSubtitle = "BOSS KHU Ổ CHUỘT";

    [Header("Cửa Đấu Trường")]
    [Tooltip("Cửa vào bên trái (TwoKeyBossDoor) — sẽ tự đóng sập lại khi Boss kích hoạt.")]
    [SerializeField] private TwoKeyBossDoor leftEntranceDoor;
    [Tooltip("Cửa thoát bên phải (BossExitDoor) — chỉ mở khi tiêu diệt Boss.")]
    [SerializeField] private BossExitDoor rightExitDoor;

    [Header("Boss (Tùy chọn — gán khi đã đặt Prefab Boss vào phòng)")]
    [SerializeField] private EnemyHealth bossEnemy;
    [SerializeField] private bool hideBossUntilActivated;

    [Header("Sự kiện mở rộng")]
    public UnityEvent onBossActivated;
    public UnityEvent onBossDefeated;
    public UnityEvent onEncounterReset;

    private bool isEncounterActive;
    private bool isBossDefeated;

    public bool IsEncounterActive => isEncounterActive;
    public bool IsBossDefeated => isBossDefeated || SlumWorldState.IsBossDefeated(bossId);

    private void Awake()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnEnable()
    {
        SlumWorldState.OnCheckpointRested += HandleCheckpointOrRespawn;
        SlumWorldState.OnStateChanged += HandleWorldStateChanged;

        if (bossEnemy != null)
        {
            bossEnemy.OnDamaged += HandleBossDamaged;
            bossEnemy.OnDied += HandleBossDied;
        }
    }

    private void OnDisable()
    {
        SlumWorldState.OnCheckpointRested -= HandleCheckpointOrRespawn;
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;

        if (bossEnemy != null)
        {
            bossEnemy.OnDamaged -= HandleBossDamaged;
            bossEnemy.OnDied -= HandleBossDied;
        }
    }

    private void Start()
    {
        if (SlumWorldState.IsBossDefeated(bossId))
        {
            isBossDefeated = true;
            if (rightExitDoor != null) rightExitDoor.OpenImmediate();
            if (bossEnemy != null) bossEnemy.gameObject.SetActive(false);
        }
        else
        {
            if (rightExitDoor != null) rightExitDoor.ForceCloseImmediate();
            if (bossEnemy != null && hideBossUntilActivated)
            {
                bossEnemy.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isEncounterActive || IsBossDefeated) return;
        if (other == null) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null && ph.IsDead) return;

        ActivateBossEncounter();
    }

    /// <summary>
    /// Kích hoạt Boss và đóng sập cửa bên trái lại.
    /// </summary>
    public void ActivateBossEncounter()
    {
        if (isEncounterActive || IsBossDefeated) return;

        isEncounterActive = true;

        // 1. Đóng cửa bên trái lại & giữ kín cửa bên phải
        if (leftEntranceDoor != null) leftEntranceDoor.LockForBossFight();
        if (rightExitDoor != null) rightExitDoor.ForceCloseImmediate();

        // 2. Kích hoạt Boss & hiện thanh máu Boss trên HUD (nếu đã gán Boss)
        if (bossEnemy != null)
        {
            if (!bossEnemy.gameObject.activeSelf) bossEnemy.gameObject.SetActive(true);
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowBossBar(bossDisplayName, bossSubtitle, bossEnemy.CurrentHp, bossEnemy.MaxHp);
            }
        }
        else if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                $"ĐẤU TRƯỜNG BOSS · {bossDisplayName}",
                "Cửa vào đã khóa — Tiêu diệt Boss để mở lối ra bên phải!");
        }

        onBossActivated?.Invoke();
    }

    /// <summary>
    /// Gọi khi Boss bị tiêu diệt: mở cửa thoát bên phải, mở lại cửa trái và mở khóa giới hạn Level.
    /// </summary>
    public void NotifyBossDefeated()
    {
        if (isBossDefeated) return;

        isBossDefeated = true;
        isEncounterActive = false;

        if (bossEnemy != null && (bossId == SlumWorldState.BossId.SlumsGolem || bossId == SlumWorldState.BossId.FactoryMech))
        {
            StoryCutsceneController.EnsureInstance().SuppressNextAutoBossMemory(bossId);
            Vector3 dropPos = bossEnemy.transform.position + new Vector3(0f, 1.4f, 0f);
            MemoryFragmentItem.SpawnForBoss(bossId, dropPos);
        }

        SlumWorldState.MarkBossDefeated(bossId);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideBossBar();
            string unlockBody = bossId == SlumWorldState.BossId.SlumsGolem
                ? "Mở khóa kỹ năng NHẢY BÁM TƯỜNG (Wall Jump) · Mở khóa Lv.7 & cửa thoát bên phải!"
                : "Cửa thoát bên phải đã mở · Giới hạn cường hóa đã được nâng cấp!";
            GameplayHUDController.Instance.ShowNotification(
                $"ĐÃ TIÊU DIỆT {bossDisplayName}",
                unlockBody);
        }

        if (rightExitDoor != null) rightExitDoor.OpenDoor();
        if (leftEntranceDoor != null) leftEntranceDoor.UnlockAndOpen();

        onBossDefeated?.Invoke();
    }

    private void HandleBossDamaged()
    {
        if (bossEnemy != null && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.UpdateBossHealth(bossEnemy.CurrentHp, bossEnemy.MaxHp);
        }
    }

    private void HandleBossDied()
    {
        NotifyBossDefeated();
    }

    private void HandleWorldStateChanged()
    {
        if (!isBossDefeated && SlumWorldState.IsBossDefeated(bossId))
        {
            NotifyBossDefeated();
        }
    }

    private void HandleCheckpointOrRespawn()
    {
        if (IsBossDefeated) return;

        // Mọi Boss chưa bị tiêu diệt luôn hồi đầy máu khi Player chết hoặc ngồi Checkpoint
        if (bossEnemy != null && !bossEnemy.IsDead)
        {
            bossEnemy.RespawnAtHome();
            if (hideBossUntilActivated) bossEnemy.gameObject.SetActive(false);
        }

        if (!isEncounterActive) return;

        // Player chết trong phòng Boss -> reset trận đấu & mở lại cửa trái để thử lại
        isEncounterActive = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideBossBar();
        }

        if (leftEntranceDoor != null) leftEntranceDoor.UnlockAndOpen();
        if (rightExitDoor != null) rightExitDoor.ForceCloseImmediate();

        onEncounterReset?.Invoke();
    }

    public void Configure(SlumWorldState.BossId id, TwoKeyBossDoor leftDoor, BossExitDoor rightDoor, EnemyHealth boss = null)
    {
        bossId = id;
        leftEntranceDoor = leftDoor;
        rightExitDoor = rightDoor;
        bossEnemy = boss;
    }

    [ContextMenu("Test: Activate Boss Encounter (Close Left Door)")]
    private void DebugActivateBoss()
    {
        ActivateBossEncounter();
    }

    [ContextMenu("Test: Defeat Boss (Open Right & Left Doors)")]
    private void DebugDefeatBoss()
    {
        NotifyBossDefeated();
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null) return;
        Gizmos.color = new Color(0.95f, 0.25f, 0.25f, 0.2f);
        Vector3 center = transform.TransformPoint(col.offset);
        Vector3 size = new Vector3(col.size.x * Mathf.Abs(transform.lossyScale.x), col.size.y * Mathf.Abs(transform.lossyScale.y), 0.1f);
        Gizmos.DrawCube(center, size);
        Gizmos.color = new Color(0.95f, 0.25f, 0.25f, 0.9f);
        Gizmos.DrawWireCube(center, size);
    }
}
