using UnityEngine;

/// <summary>
/// Vùng kích hoạt đấu trường Boss Cuối Khu Thượng Lưu (Baron Von Tempo — UPP-03):
/// - Cửa phòng Boss luôn MỞ mặc định.
/// - Chỉ đóng sập cửa khi người chơi bước vào bên trong phòng Boss và Boss còn sống.
/// - Khi tiêu diệt Boss (nghe cả HealthSystem.OnDeath lẫn SlumWorldState): mở lại cửa ngay lập tức.
/// - Khi người chơi chết / hồi sinh tại Checkpoint hoặc rời khỏi vùng phòng Boss: mở lại cửa và đặt Boss về vị trí ban đầu.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class RichBossArenaTrigger : MonoBehaviour
{
    [SerializeField] private SewerBossLockInDoor entranceDoor;
    [SerializeField] private BaronVonTempoBossAI bossAI;
    [SerializeField] private HealthSystem bossHealth;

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
        if (bossHealth != null) bossHealth.OnDeath.AddListener(HandleBossDied);
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;
        SlumWorldState.OnCheckpointRested -= HandleCheckpointOrRespawn;
        if (bossHealth != null) bossHealth.OnDeath.RemoveListener(HandleBossDied);
    }

    private void Start()
    {
        if (entranceDoor != null) entranceDoor.SetOpenImmediate();
    }

    private void Update()
    {
        if (!encounterActive) return;

        if (IsBossAlreadyDefeated())
        {
            EndEncounterAndOpenDoor();
            return;
        }

        if (activePlayer == null || (activePlayerHealth != null && activePlayerHealth.IsDead))
        {
            ResetEncounterAndOpenDoor();
            return;
        }

        if (arenaTriggerCollider != null)
        {
            Bounds b = arenaTriggerCollider.bounds;
            Vector3 p = activePlayer.transform.position;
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
        if (SlumWorldState.IsBossDefeated(SlumWorldState.BossId.NobleLord)) return true;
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

        if (entranceDoor != null) entranceDoor.SlamClosed();
        if (bossAI != null) bossAI.ActivateFromArena();
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                "PHÒNG NGAI VÀNG · ĐỨC ÔNG QUÝ TỘC",
                "Cửa phòng đã đóng — Đánh bại Chúa Tể Thời Gian để mở đường ra!");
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
        if (entranceDoor != null) entranceDoor.OpenDoor();
    }

    private void ResetEncounterAndOpenDoor()
    {
        encounterActive = false;
        activePlayer = null;
        activePlayerHealth = null;
        if (GameplayHUDController.Instance != null) GameplayHUDController.Instance.HideBossBar();
        if (bossAI != null && !IsBossAlreadyDefeated()) bossAI.ResetBossToHome();
        if (entranceDoor != null) entranceDoor.OpenDoor();
    }

    private void HandleCheckpointOrRespawn()
    {
        if (IsBossAlreadyDefeated()) return;
        if (bossAI != null) bossAI.ResetBossToHome();
        if (!encounterActive && (entranceDoor == null || !entranceDoor.IsLockedClosed)) return;
        ResetEncounterAndOpenDoor();
    }

    public void Configure(SewerBossLockInDoor door, BaronVonTempoBossAI ai, HealthSystem health)
    {
        entranceDoor = door;
        bossAI = ai;
        bossHealth = health;
    }
}
