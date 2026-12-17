using System.Collections;
using UnityEngine;

/// <summary>
/// Cửa khóa vào đấu trường Boss Cống Ngầm:
/// - Luôn MỞ mặc định (nằm ở vị trí kéo lên trần, tắt collider) cả ở Edit Mode lẫn khi bắt đầu Play.
/// - Chỉ đóng sập xuống vị trí closedLocalPosition khi người chơi đã đi vào bên trong phòng Boss và Boss còn sống.
/// - Khi tiêu diệt Boss (hoặc người chơi rời phòng / hồi sinh tại Checkpoint): mở lên lại và tắt collider.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class SewerBossLockInDoor : MonoBehaviour
{
    [Header("Vị trí đóng / mở (Local)")]
    [SerializeField] private bool useExplicitPositions = true;
    [SerializeField] private Vector3 closedLocalPosition = new Vector3(169.5f, 6.0f, 0f);
    [SerializeField] private Vector3 openLocalPosition = new Vector3(169.5f, 18.5f, 0f);
    [SerializeField] private float openOffsetY = 12.5f;

    [Header("Tốc độ đóng / mở")]
    [SerializeField] private float slamSpeed = 30f;
    [SerializeField] private float openSpeed = 14f;

    private BoxCollider2D doorCollider;
    private Coroutine moveCoroutine;
    private bool isLockedClosed;

    public bool IsLockedClosed => isLockedClosed;

    private Vector3 ResolvedClosedPos => useExplicitPositions ? closedLocalPosition : transform.localPosition;
    private Vector3 ResolvedOpenPos => useExplicitPositions ? openLocalPosition : (closedLocalPosition + Vector3.up * openOffsetY);

    private void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        if (!useExplicitPositions)
        {
            closedLocalPosition = transform.localPosition;
            openLocalPosition = closedLocalPosition + Vector3.up * openOffsetY;
            useExplicitPositions = true;
        }
    }

    private void Start()
    {
        // Luôn mở khi khởi tạo scene
        SetOpenImmediate();
    }

    public void SlamClosed()
    {
        if (isLockedClosed) return;
        isLockedClosed = true;
        if (doorCollider != null) doorCollider.enabled = true;
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveTo(ResolvedClosedPos, slamSpeed, disableColliderOnArrive: false));
    }

    public void OpenDoor()
    {
        if (!isLockedClosed && Vector3.Distance(transform.localPosition, ResolvedOpenPos) <= 0.05f)
        {
            if (doorCollider != null) doorCollider.enabled = false;
            return;
        }

        isLockedClosed = false;
        if (doorCollider != null) doorCollider.enabled = false;
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveTo(ResolvedOpenPos, openSpeed, disableColliderOnArrive: true));
    }

    public void SetOpenImmediate()
    {
        if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
        isLockedClosed = false;
        transform.localPosition = ResolvedOpenPos;
        if (doorCollider != null) doorCollider.enabled = false;
    }

    private IEnumerator MoveTo(Vector3 target, float speed, bool disableColliderOnArrive)
    {
        while (Vector3.Distance(transform.localPosition, target) > 0.05f)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
            yield return null;
        }
        transform.localPosition = target;
        if (disableColliderOnArrive && doorCollider != null) doorCollider.enabled = false;
        moveCoroutine = null;
    }

    public void Configure(Vector3 closedPos, float openHeight)
    {
        useExplicitPositions = true;
        closedLocalPosition = closedPos;
        openOffsetY = openHeight;
        openLocalPosition = closedPos + Vector3.up * openHeight;
    }
}
