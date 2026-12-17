using System;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Lightweight helper on Player for Slums/Sewers/Factory interactions:
/// - Tracks last safe permanent ground position for spike & acid lake respawn
///   (STRICTLY excludes SinkingBarrelPlatform, CollapsiblePlatform, CollapsibleTilemapManager,
///    PlatformEffector2D, moving/conveyor/elevator/temporary collision platforms, gates/doors, enemies, and hazards)
/// - Tracks Key 1, Key 2, and Silver Cog pickups
/// </summary>
public class SlumPlayerHelper : MonoBehaviour
{
    private static readonly string[] UnsafePlatformNameTokens =
    {
        "barrel",
        "platform",
        "collapsible",
        "moving",
        "conveyor",
        "elevator",
        "bridge",
        "plank",
        "scaffold",
        "gate",
        "door",
        "crate"
    };

    public bool HasKey1 => SlumWorldState.HasKey1;
    public bool HasKey2 => SlumWorldState.HasKey2;
    public int SilverCogs => SlumWorldState.SilverCogs;
    public bool HasSafePoint { get; private set; }
    public Vector3 LastSafePosition { get; private set; }

    private Rigidbody2D rb;
    private PlayerController controller;
    private BoxCollider2D playerBox;
    private float safeCheckTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        playerBox = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        // Lưu vị trí xuất phát ban đầu sau khi RoomSpawnPoint.Awake() đã đặt Player vào vị trí chuẩn
        LastSafePosition = transform.position;
        HasSafePoint = true;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        UpdateSafePosition();
    }

    private void UpdateSafePosition()
    {
        safeCheckTimer += Time.deltaTime;
        if (safeCheckTimer < 0.15f) return;
        safeCheckTimer = 0f;

        if (controller == null || rb == null) return;
        if (Mathf.Abs(rb.linearVelocity.y) > 0.25f || !controller.IsGrounded) return;

        Collider2D[] groundHits = controller.GetFootOverlaps(0.12f);
        if (groundHits == null || groundHits.Length == 0) return;

        bool foundSafePermanentGround = false;
        foreach (Collider2D g in groundHits)
        {
            if (g == null || g.isTrigger || g.transform.IsChildOf(transform) || g.gameObject == gameObject)
                continue;

            // Nếu chân đang chạm BẤT KỲ thùng barrel / collapsible platform / platform động / cửa / bẫy nào -> tuyệt đối không lưu!
            if (!IsSafePermanentGround(g))
                return;

            foundSafePermanentGround = true;
        }

        if (!foundSafePermanentGround) return;

        // Kiểm tra cả 2 mép chân (trái & phải) đều đứng vững trên mặt đất cố định, không đứng chênh vênh mép vực hay mép thùng
        if (!AreBothFeetOnSafePermanentGround()) return;

        // Tránh lưu ngay sát bẫy gai / hồ axit / dung nham (dùng OverlapCircleAll thay vì OverlapCircle để không bị sót collider)
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, 2.2f);
        for (int i = 0; i < nearbyColliders.Length; i++)
        {
            Collider2D c = nearbyColliders[i];
            if (c == null) continue;
            if (IsHazardCollider(c)) return;
        }

        LastSafePosition = transform.position;
        HasSafePoint = true;
    }

    private bool AreBothFeetOnSafePermanentGround()
    {
        float footY = playerBox != null ? playerBox.bounds.min.y : transform.position.y;
        float halfCheck = playerBox != null ? Mathf.Clamp(playerBox.bounds.extents.x * 0.65f, 0.2f, 0.6f) : 0.35f;
        float centerX = playerBox != null ? playerBox.bounds.center.x : transform.position.x;

        return HasSafeGroundBelowPoint(new Vector2(centerX - halfCheck, footY + 0.08f))
            && HasSafeGroundBelowPoint(new Vector2(centerX + halfCheck, footY + 0.08f));
    }

    private bool HasSafeGroundBelowPoint(Vector2 origin)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, 0.35f);
        bool foundSafe = false;
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i].collider;
            if (col == null || col.isTrigger || col.transform.IsChildOf(transform) || col.gameObject == gameObject)
                continue;

            if (!IsSafePermanentGround(col))
                return false;

            foundSafe = true;
        }
        return foundSafe;
    }

    public static bool IsSafePermanentGround(Collider2D col)
    {
        if (col == null || col.isTrigger) return false;

        // 1. Cấm tuyệt đối thùng phuy lún, platform sập, platform một chiều / effector, băng chuyền, thang máy, bánh răng động
        if (col.usedByEffector || col.GetComponentInParent<PlatformEffector2D>() != null) return false;
        if (col.GetComponentInParent<SinkingBarrelPlatform>() != null) return false;
        if (col.GetComponentInParent<CollapsiblePlatform>() != null) return false;
        if (col.GetComponentInParent<CollapsibleTilemapManager>() != null) return false;
        if (col.GetComponentInParent<ConveyorSlab>() != null) return false;
        if (col.GetComponentInParent<CogwheelMover>() != null) return false;
        if (col.GetComponentInParent<ElevatorController>() != null) return false;

        // 2. Cấm tường phá được, cổng / cửa boss, bẫy và kẻ địch
        if (col.GetComponentInParent<DestructibleWall>() != null) return false;
        if (col.GetComponentInParent<SewerBossLockInDoor>() != null) return false;
        if (col.GetComponentInParent<SewerProgressionGate>() != null) return false;
        if (col.GetComponentInParent<TwoKeyBossDoor>() != null) return false;
        if (col.GetComponentInParent<BossExitDoor>() != null) return false;
        if (col.GetComponentInParent<FoundryGateController>() != null) return false;
        if (IsHazardCollider(col)) return false;
        if (col.GetComponentInParent<EnemyHealth>() != null || col.GetComponentInParent<IDamageable>() != null) return false;

        // 3. Cấm mọi vật thể có Rigidbody2D động hoặc kinematic (platform di chuyển, vật rơi, v.v.)
        if (col.attachedRigidbody != null && col.attachedRigidbody.bodyType != RigidbodyType2D.Static) return false;

        // 4. Địa hình Tilemap tĩnh vĩnh viễn luôn hợp lệ (sau khi đã qua tất cả bộ lọc trên)
        if (col is TilemapCollider2D || col is CompositeCollider2D)
            return true;

        // 5. Với các collider rời (BoxCollider2D/PolygonCollider2D) không phải Tilemap:
        //    từ chối mọi object mang tên thùng/platform/cầu/cửa/thang máy để không bao giờ lưu điểm hồi sinh trên collision platform.
        string objName = col.gameObject.name;
        for (int i = 0; i < UnsafePlatformNameTokens.Length; i++)
        {
            if (objName.IndexOf(UnsafePlatformNameTokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
                return false;
        }

        return true;
    }

    private static bool IsHazardCollider(Collider2D col)
    {
        if (col == null) return false;
        return col.GetComponentInParent<HazardSpikes>() != null
            || col.GetComponentInParent<SpikeHazard>() != null
            || col.GetComponentInParent<AcidWaterHazard>() != null
            || col.GetComponentInParent<LavaHazard>() != null
            || col.GetComponentInParent<DamageZone>() != null;
    }

    public void CollectItem(CollectibleItem.ItemType itemType, string uniqueId = null)
    {
        SlumWorldState.CollectItem(itemType, uniqueId);
    }
}
