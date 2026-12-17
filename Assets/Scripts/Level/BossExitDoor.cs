using System.Collections;
using UnityEngine;

/// <summary>
/// Cửa thoát bên phải của phòng Boss — giống hệt cửa sắt bên trái nhưng CHỈ mở khi người chơi tiêu diệt Boss.
/// Tự lắng nghe SlumWorldState.IsBossDefeated(requiredBoss) và hỗ trợ mở trực tiếp qua BossArenaController.
/// </summary>
public class BossExitDoor : MonoBehaviour
{
    [Header("Cấu hình cửa thoát Boss")]
    [SerializeField] private SlumWorldState.BossId requiredBoss = SlumWorldState.BossId.SlumsGolem;
    [SerializeField] private Collider2D solidDoorCollider;
    [SerializeField] private float openHeight = 11.0f;
    [SerializeField] private float openSpeed = 9.0f;
    [SerializeField] private string lockedToastTitle = "CỬA THOÁT ĐANG KHÓA";
    [SerializeField] private string lockedToastBody = "Hãy tiêu diệt Boss Golem Phế Thải để mở cánh cửa này.";

    private Vector3 closedPos;
    private bool isOpen;
    private bool isMoving;
    private float lastToastTime = -10f;
    private Coroutine moveCoroutine;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        closedPos = transform.localPosition;
        if (solidDoorCollider == null)
        {
            Transform child = transform.Find("DoorSolidCollider");
            if (child != null) solidDoorCollider = child.GetComponent<Collider2D>();
        }
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += HandleWorldStateChanged;
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= HandleWorldStateChanged;
    }

    private void Start()
    {
        if (SlumWorldState.IsBossDefeated(requiredBoss))
        {
            OpenImmediate();
        }
        else
        {
            ForceCloseImmediate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen || isMoving) return;
        if (other == null) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        if (SlumWorldState.IsBossDefeated(requiredBoss))
        {
            OpenDoor();
            return;
        }

        if (Time.time - lastToastTime >= 2.5f && GameplayHUDController.Instance != null)
        {
            lastToastTime = Time.time;
            GameplayHUDController.Instance.ShowNotification(lockedToastTitle, lockedToastBody);
        }
    }

    private void HandleWorldStateChanged()
    {
        if (!isOpen && SlumWorldState.IsBossDefeated(requiredBoss))
        {
            OpenDoor();
        }
    }

    public void OpenDoor()
    {
        if (isOpen && !isMoving) return;
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveRoutine(open: true));
    }

    public void ForceCloseImmediate()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
        isOpen = false;
        isMoving = false;
        transform.localPosition = closedPos;
        if (solidDoorCollider != null) solidDoorCollider.enabled = true;
    }

    public void OpenImmediate()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
        isOpen = true;
        isMoving = false;
        transform.localPosition = closedPos + Vector3.up * openHeight;
        if (solidDoorCollider != null) solidDoorCollider.enabled = false;
    }

    private IEnumerator MoveRoutine(bool open)
    {
        isMoving = true;
        Vector3 targetPos = open ? closedPos + Vector3.up * openHeight : closedPos;

        if (!open && solidDoorCollider != null)
        {
            solidDoorCollider.enabled = true;
        }

        while (Vector3.Distance(transform.localPosition, targetPos) > 0.04f)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, openSpeed * Time.deltaTime);
            yield return null;
        }

        transform.localPosition = targetPos;
        if (solidDoorCollider != null) solidDoorCollider.enabled = !open;
        isOpen = open;
        isMoving = false;
        moveCoroutine = null;
    }

    public void Configure(SlumWorldState.BossId bossId, Collider2D solidCol)
    {
        requiredBoss = bossId;
        solidDoorCollider = solidCol;
    }
}
