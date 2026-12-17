using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Điều khiển Cabin Thang Máy 3 tầng trong Trục Thang Máy Trung Tâm (ElevatorShaft.unity):
/// - Kích hoạt ngay khi người chơi từ phòng Boss Khu Ổ Chuột đi sang phải tới thang máy (không cần gạt cầu dao).
/// - Tầng 1 (Y = floor1Y): Phòng Boss Ổ Chuột (trái) & khi thang máy đi lên sẽ để lộ lỗ hố bên dưới thông xuống Khu Cống Ngầm (Sewers_Combined).
/// - Tầng 2 (Y = floor2Y): Rẽ trái -> Khu Chợ (Slums_Combined) | Rẽ phải -> Khu Nhà Máy (Level101).
/// - Tầng 3 (Y = floor3Y): Rẽ trái -> Khu Nhà Giàu (RichDistrict_Outdoor) — mở khóa sau khi tiêu diệt Boss Khu Nhà Máy (BossId.FactoryMech).
/// </summary>
public class ElevatorController : MonoBehaviour
{
    [Header("Độ cao Y của tâm Cabin ở 3 điểm dừng")]
    [SerializeField] private float floor1Y = 3.75f;
    [SerializeField] private float floor2Y = 35.75f;
    [SerializeField] private float floor3Y = 67.75f;
    [SerializeField] private float moveSpeed = 16f;

    [Header("Dây cáp kéo thang máy (tùy chọn)")]
    [SerializeField] private Transform hoistCable;
    [SerializeField] private float cableTopY = 78f;
    [SerializeField] private float cabinTopOffsetY = 4.6f;

    private Rigidbody2D rb;
    private int currentFloor = 1;
    private float targetY;
    private bool isMoving;
    private bool playerInside;
    private Transform playerTransform;
    private Rigidbody2D playerRb;

    public int CurrentFloor => currentFloor;
    public bool IsMoving => isMoving;
    public static bool CanAccessTier3 =>
        SlumWorldState.IsBossDefeated(SlumWorldState.BossId.FactoryMech) || SlumWorldState.HasTier3ElevatorKey;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Start()
    {
        int savedFloor = Mathf.Clamp(SlumWorldState.ElevatorCurrentFloor, 1, CanAccessTier3 ? 3 : 2);
        currentFloor = savedFloor;
        targetY = GetFloorY(currentFloor);
        Vector3 pos = transform.position;
        pos.y = targetY;
        transform.position = pos;
        if (rb != null) rb.position = new Vector2(pos.x, pos.y);
        UpdateHoistCable();
    }

    private void FixedUpdate()
    {
        if (!isMoving) return;

        Vector2 curPos = rb != null ? rb.position : (Vector2)transform.position;
        float nextY = Mathf.MoveTowards(curPos.y, targetY, moveSpeed * Time.fixedDeltaTime);
        float deltaY = nextY - curPos.y;

        if (rb != null)
            rb.MovePosition(new Vector2(curPos.x, nextY));
        else
            transform.position = new Vector3(curPos.x, nextY, transform.position.z);

        if (playerInside && playerTransform != null)
        {
            if (playerRb != null)
                playerRb.position += new Vector2(0f, deltaY);
            else
                playerTransform.position += new Vector3(0f, deltaY, 0f);
        }

        UpdateHoistCable();

        if (Mathf.Abs(nextY - targetY) <= 0.01f)
        {
            if (rb != null) rb.MovePosition(new Vector2(curPos.x, targetY));
            else transform.position = new Vector3(curPos.x, targetY, transform.position.z);
            isMoving = false;
            UpdateHoistCable();
            if (playerInside) ShowCabinPrompt();
        }
    }

    private void Update()
    {
        UpdateHoistCable();

        if (isMoving || !playerInside || Keyboard.current == null || Time.timeScale <= 0f) return;

        var kb = Keyboard.current;
        if (kb.digit1Key.wasPressedThisFrame)
        {
            MoveToFloor(1);
        }
        else if (kb.digit2Key.wasPressedThisFrame)
        {
            MoveToFloor(2);
        }
        else if (kb.digit3Key.wasPressedThisFrame)
        {
            TryMoveToTier3();
        }
        else if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            if (currentFloor == 1) MoveToFloor(2);
            else if (currentFloor == 2) TryMoveToTier3();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            if (currentFloor > 1) MoveToFloor(currentFloor - 1);
        }
        else if (kb.fKey.wasPressedThisFrame)
        {
            int maxFloor = CanAccessTier3 ? 3 : 2;
            int nextFloor = currentFloor >= maxFloor ? 1 : currentFloor + 1;
            MoveToFloor(nextFloor);
        }
    }

    private void TryMoveToTier3()
    {
        if (CanAccessTier3)
        {
            MoveToFloor(3);
        }
        else if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                "TẦNG 3 ĐANG KHÓA · KHU NHÀ GIÀU",
                "Hãy tiêu diệt Boss Quái Vật Cơ Khí ở Khu Nhà Máy để mở khóa thang máy lên Tầng 3!");
        }
    }

    public void MoveToFloor(int floor)
    {
        int clamped = Mathf.Clamp(floor, 1, 3);
        if (clamped == 3 && !CanAccessTier3)
        {
            TryMoveToTier3();
            return;
        }
        if (clamped == currentFloor && !isMoving && Mathf.Abs(transform.position.y - GetFloorY(clamped)) < 0.05f)
            return;

        int prevFloor = currentFloor;
        currentFloor = clamped;
        targetY = GetFloorY(currentFloor);
        isMoving = true;
        SlumWorldState.SetElevatorCurrentFloor(currentFloor);
        SFXManager.Play("sfx_elevator_move", 0.85f, 0.03f);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
            string floorName = currentFloor == 3
                ? "TẦNG 3 · KHU NHÀ GIÀU (Rẽ Trái)"
                : (currentFloor == 2
                    ? "TẦNG 2 · KHU CHỢ (Trái) · NHÀ MÁY (Phải)"
                    : "TẦNG 1 · PHÒNG BOSS Ổ CHUỘT");
            string sub = (prevFloor == 1 && currentFloor > 1)
                ? $"Đang lên {floorName} — Hầm thông xuống Cống Ngầm bên dưới đã lộ ra!"
                : $"Đang di chuyển tới {floorName}...";
            GameplayHUDController.Instance.ShowNotification("THANG MÁY TRUNG TÂM", sub);
        }
    }

    public float GetFloorY(int floor)
    {
        return floor == 3 ? floor3Y : (floor == 2 ? floor2Y : floor1Y);
    }

    private void UpdateHoistCable()
    {
        if (hoistCable == null) return;
        float top = cableTopY;
        float bottom = transform.position.y + cabinTopOffsetY;
        float len = Mathf.Max(0.2f, top - bottom);
        hoistCable.position = new Vector3(transform.position.x, bottom + len * 0.5f, hoistCable.position.z);
        Vector3 s = hoistCable.localScale;
        s.y = len;
        hoistCable.localScale = s;
    }

    private void ShowCabinPrompt()
    {
        if (GameplayHUDController.Instance == null) return;
        string hint;
        if (CanAccessTier3)
        {
            hint = "Đổi tầng [F] · Lên/Xuống [W/S] · Chọn [1/2/3]";
        }
        else
        {
            hint = currentFloor == 1
                ? "Lên Tầng 2: Chợ / Nhà Máy [F / W]"
                : "Xuống Tầng 1: Boss Ổ Chuột [F / S] · Tầng 3 cần hạ Boss Nhà Máy";
        }
        GameplayHUDController.Instance.ShowInteractPrompt("F", hint);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInside = true;
        playerTransform = other.transform;
        playerRb = other.GetComponent<Rigidbody2D>();
        if (!isMoving) ShowCabinPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInside = false;
        playerTransform = null;
        playerRb = null;
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.HideInteractPrompt();
    }

    public void Configure(float f1Y, float f2Y, float f3Y, Transform cable = null, float topCableY = 78f, float speed = 16f)
    {
        floor1Y = f1Y;
        floor2Y = f2Y;
        floor3Y = f3Y;
        hoistCable = cable;
        cableTopY = topCableY;
        moveSpeed = speed;
    }
}
