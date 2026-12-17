using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Boss 1 iron gate requiring both Key 1 and Key 2 to slide open.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class TwoKeyBossDoor : MonoBehaviour
{
    [SerializeField] private Collider2D solidDoorCollider;
    [SerializeField] private Light2D key1Light;
    [SerializeField] private Light2D key2Light;
    [SerializeField] private float openHeight = 11.0f;
    [SerializeField] private float openSpeed = 9.0f;
    [SerializeField] private float closeSpeed = 18.0f;

    private bool isOpen;
    private bool isMoving;
    private bool isLockedForBoss;
    private Vector3 closedPos;
    private Coroutine moveCoroutine;

    public bool IsOpen => isOpen;
    public bool IsLockedForBoss => isLockedForBoss;

    private void Awake()
    {
        closedPos = transform.localPosition;
    }

    private void Start()
    {
        UpdateKeyLights();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen || isMoving || isLockedForBoss) return;

        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        UpdateKeyLights();

        if (SlumWorldState.HasKey1 && SlumWorldState.HasKey2)
        {
            StartMove(open: true, openSpeed);
        }
        else
        {
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowNotification(
                    "CỔNG BOSS ĐANG KHÓA",
                    $"Cần đủ 2 chìa khóa (Key 1: {(SlumWorldState.HasKey1 ? "Có" : "Thiếu")} · Key 2: {(SlumWorldState.HasKey2 ? "Có" : "Thiếu")})");
            }
        }
    }

    /// <summary>
    /// Đóng sập cửa bên trái và khóa cứng khi Boss được kích hoạt.
    /// </summary>
    public void LockForBossFight()
    {
        isLockedForBoss = true;
        if (solidDoorCollider != null) solidDoorCollider.enabled = true;
        StartMove(open: false, closeSpeed);
    }

    /// <summary>
    /// Mở khóa sau khi tiêu diệt Boss (hoặc reset khi Player chết/hồi sinh) và trượt cửa mở lại.
    /// </summary>
    public void UnlockAndOpen()
    {
        isLockedForBoss = false;
        if (SlumWorldState.HasKey1 && SlumWorldState.HasKey2)
        {
            StartMove(open: true, openSpeed);
        }
        else
        {
            // Nếu chưa đủ chìa (VD test teleport thẳng vào phòng), vẫn cho phép mở lại nếu đã từng mở
            StartMove(open: true, openSpeed);
        }
    }

    private void UpdateKeyLights()
    {
        if (key1Light != null) key1Light.intensity = SlumWorldState.HasKey1 ? 2.0f : 0.25f;
        if (key2Light != null) key2Light.intensity = SlumWorldState.HasKey2 ? 2.0f : 0.25f;
    }

    private void StartMove(bool open, float speed)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveDoorRoutine(open, speed));
    }

    private IEnumerator MoveDoorRoutine(bool open, float speed)
    {
        isMoving = true;
        Vector3 targetPos = open ? closedPos + Vector3.up * openHeight : closedPos;

        if (!open && solidDoorCollider != null)
        {
            solidDoorCollider.enabled = true;
        }

        while (Vector3.Distance(transform.localPosition, targetPos) > 0.04f)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, speed * Time.deltaTime);
            yield return null;
        }

        transform.localPosition = targetPos;
        if (solidDoorCollider != null) solidDoorCollider.enabled = !open;
        isOpen = open;
        isMoving = false;
        moveCoroutine = null;
    }

    public void Configure(Collider2D solidCol, Light2D k1, Light2D k2)
    {
        solidDoorCollider = solidCol;
        key1Light = k1;
        key2Light = k2;
    }
}
