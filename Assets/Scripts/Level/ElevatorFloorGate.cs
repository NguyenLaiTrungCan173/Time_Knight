using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Cửa ngăn cách hành lang tầng (VD: lối vào Khu Nhà Máy ở Tầng 2) với trục thang máy:
/// - Chỉ mở khi Cabin thang máy đang đậu đúng ở tầng requiredFloor (không di chuyển).
/// - Khi thang máy ở tầng khác hoặc đang chạy -> cửa đóng kín chặn lối qua lại.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class ElevatorFloorGate : MonoBehaviour
{
    [SerializeField] private ElevatorController elevator;
    [SerializeField] private int requiredFloor = 2;
    [SerializeField] private Vector3 closedPosition;
    [SerializeField] private Vector3 openPosition;
    [SerializeField] private float slideSpeed = 18f;
    [SerializeField] private SpriteRenderer statusLampRenderer;
    [SerializeField] private Light2D statusLampLight;

    private static readonly Color LockedColor = new Color(1f, 0.25f, 0.22f, 1f);
    private static readonly Color OpenColor = new Color(0.28f, 0.96f, 0.48f, 1f);

    private BoxCollider2D gateCollider;
    private bool initialized;
    private bool lastOpenState;

    private void Awake()
    {
        gateCollider = GetComponent<BoxCollider2D>();
        if (elevator == null) elevator = FindAnyObjectByType<ElevatorController>();
    }

    private void Start()
    {
        if (elevator == null) elevator = FindAnyObjectByType<ElevatorController>();
        bool openNow = ShouldBeOpen();
        lastOpenState = openNow;
        transform.position = openNow ? openPosition : closedPosition;
        if (gateCollider != null) gateCollider.enabled = !openNow;
        ApplyStatusVisual(openNow);
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;
        if (elevator == null) elevator = FindAnyObjectByType<ElevatorController>();

        bool openNow = ShouldBeOpen();
        if (openNow != lastOpenState)
        {
            lastOpenState = openNow;
            SFXManager.Play("sfx_gate_slide", 0.85f, 0.04f);
        }
        Vector3 target = openNow ? openPosition : closedPosition;
        if (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, slideSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = target;
        }

        if (gateCollider != null)
        {
            if (openNow)
            {
                gateCollider.enabled = false;
            }
            else if (!gateCollider.enabled)
            {
                // Chỉ bật lại collider đóng cửa khi Player không đứng kẹt ngay trong khe cửa
                Vector2 boxSize = Vector2.Scale(
                    gateCollider.size,
                    new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));
                Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, boxSize * 0.9f, 0f);
                bool playerBlocking = false;
                for (int i = 0; i < hits.Length; i++)
                {
                    if (hits[i] != null && (hits[i].CompareTag("Player") || hits[i].GetComponent<PlayerController>() != null))
                    {
                        playerBlocking = true;
                        break;
                    }
                }
                if (!playerBlocking) gateCollider.enabled = true;
            }
        }

        ApplyStatusVisual(openNow);
    }

    private bool ShouldBeOpen()
    {
        if (elevator == null || elevator.IsMoving) return false;
        return elevator.CurrentFloor == requiredFloor
            || Mathf.Abs(elevator.transform.position.y - elevator.GetFloorY(requiredFloor)) <= 0.35f;
    }

    private void ApplyStatusVisual(bool open)
    {
        Color c = open ? OpenColor : LockedColor;
        if (statusLampRenderer != null) statusLampRenderer.color = c;
        if (statusLampLight != null) statusLampLight.color = c;
    }

    public void Configure(
        ElevatorController ctrl,
        int floor,
        Vector3 closedPos,
        Vector3 openPos,
        SpriteRenderer lampSr = null,
        Light2D lampLight = null)
    {
        elevator = ctrl;
        requiredFloor = Mathf.Clamp(floor, 1, 3);
        closedPosition = closedPos;
        openPosition = openPos;
        statusLampRenderer = lampSr;
        statusLampLight = lampLight;
    }
}
