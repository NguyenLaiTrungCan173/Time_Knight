using UnityEngine;

/// <summary>
/// Vùng kích hoạt đấu trường Boss Cống Ngầm (đặt hoàn toàn bên trong phòng Boss, sau cửa trái):
/// - Cửa phòng Boss luôn mở mặc định.
/// - Chỉ đóng sập cửa khi người chơi bước vào bên trong vùng này và Boss chưa bị tiêu diệt.
/// - Khi tiêu diệt Boss (nghe cả bossHealth.OnDied lẫn SlumWorldState): tự động mở lại cửa phòng Boss.
/// - Khi người chơi chết / hồi sinh ở Checkpoint hoặc ra khỏi vùng đấu trường: tự động mở lại cửa.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class SewerBossArenaTrigger : MonoBehaviour
{
    [SerializeField] private SewerBossLockInDoor leftEntranceDoor;
    [SerializeField] private SewersDredgerBossAI bossAI;
    [SerializeField] private EnemyHealth bossHealth;

    private BoxCollider2D arenaTriggerCollider;
    private PlayerController activePlayer;
    private PlayerHealth activePlayerHealth;
    private bool encounterActive;

    private void Awake()
    {
        arenaTriggerCollider = GetComponent<BoxCollider2D>();
        if (arenaTriggerCollider != null) arenaTriggerCollider.isTrigger = true;
    }

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += HandleWorldStateChanged;
        SlumWorldState.OnCheckpointRested += HandleCheckpointOrRespawn;
        if (bossHealth != null) bossHealth.OnDied += HandleBossDied;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;
        SlumWorldState.OnCheckpointRested -= HandleCheckpointOrRespawn;
        if (bossHealth != null) bossHealth.OnDied -= HandleBossDied;
    }

    private void Start()
    {
        // Cửa phòng Boss luôn mở khi mới vào scene
        if (leftEntranceDoor != null) leftEntranceDoor.SetOpenImmediate();
    }

    private void Update()
    {
        if (!encounterActive) return;

        // 1. Nếu Boss đã chết -> mở cửa ngay lập tức
        if (IsBossAlreadyDefeated())
        {
            EndEncounterAndOpenDoor();
            return;
        }

        // 2. Nếu Player đã chết hoặc rời khỏi vùng phòng Boss (VD: teleport/respawn ra ngoài) -> mở cửa lại
        if (activePlayer == null || (activePlayerHealth != null && activePlayerHealth.IsDead))
        {
            ResetEncounterAndOpenDoor();
            return;
        }

        if (arenaTriggerCollider != null)
        {
            Bounds b = arenaTriggerCollider.bounds;
            Vector3 p = activePlayer.transform.position;
            // Nới biên nhẹ 4 đơn vị (tới tận sát mép cửa trái/phải) để tránh mở nhầm khi Player đứng sát cửa đánh Boss
            if (p.x < b.min.x - 5.5f || p.x > b.max.x + 5.5f || p.y < b.min.y - 4f || p.y > b.max.y + 6f)
            {
                ResetEncounterAndOpenDoor();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other) => TryTriggerEncounter(other);
    private void OnTriggerStay2D(Collider2D other) => TryTriggerEncounter(other);

    private bool IsBossAlreadyDefeated()
    {
        if (SlumWorldState.IsBossDefeated(SlumWorldState.BossId.SewersDredger)) return true;
        if (bossHealth != null && bossHealth.IsDead) return true;
        return false;
    }

    private void TryTriggerEncounter(Collider2D other)
    {
        if (encounterActive) return;
        if (IsBossAlreadyDefeated()) return;
        if (other == null) return;

        PlayerController pc = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
        if (pc == null) return;

        PlayerHealth ph = pc.GetComponent<PlayerHealth>();
        if (ph != null && ph.IsDead) return;

        activePlayer = pc;
        activePlayerHealth = ph;
        encounterActive = true;

        if (leftEntranceDoor != null) leftEntranceDoor.SlamClosed();
        if (bossAI != null) bossAI.ActivateFromArena();
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                "ĐẤU TRƯỜNG BOSS · KẺ NẠO VÉT",
                "Cửa phòng đã đóng — Tiêu diệt Boss để mở đường ra!");
        }
    }

    private void HandleBossDied()
    {
        EndEncounterAndOpenDoor();
    }

    private void HandleWorldStateChanged()
    {
        if (IsBossAlreadyDefeated())
        {
            EndEncounterAndOpenDoor();
        }
    }

    private void EndEncounterAndOpenDoor()
    {
        encounterActive = false;
        if (leftEntranceDoor != null) leftEntranceDoor.OpenDoor();
    }

    private void ResetEncounterAndOpenDoor()
    {
        encounterActive = false;
        activePlayer = null;
        activePlayerHealth = null;
        if (GameplayHUDController.Instance != null) GameplayHUDController.Instance.HideBossBar();
        if (leftEntranceDoor != null) leftEntranceDoor.OpenDoor();
    }

    private void HandleCheckpointOrRespawn()
    {
        if (IsBossAlreadyDefeated()) return;
        if (bossHealth != null && !bossHealth.IsDead) bossHealth.RespawnAtHome();
        if (!encounterActive && (leftEntranceDoor == null || !leftEntranceDoor.IsLockedClosed)) return;

        ResetEncounterAndOpenDoor();
    }

    public void Configure(SewerBossLockInDoor door, SewersDredgerBossAI ai, EnemyHealth health)
    {
        leftEntranceDoor = door;
        bossAI = ai;
        bossHealth = health;
    }
}
