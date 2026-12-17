using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Đặt lên bất kỳ tile ghế / bệ / Checkpoint nào để cho phép Player ấn [F] ngồi nghỉ.
/// Tự động hiện gợi ý tương tác trên GameplayHUD, căn chỉnh Player vào đúng vị trí SeatAnchor,
/// gọi PlayerController.SetSitting(true), và cho phép đứng dậy bằng [F] hoặc A/D/Space.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class SitSpot : MonoBehaviour
{
    public enum FacingMode
    {
        KeepCurrent,
        FaceRight,
        FaceLeft
    }

    [Header("Vị trí & Hướng ngồi")]
    [Tooltip("Điểm neo chính xác nơi chân/người Player sẽ ngồi (để trống sẽ dùng tâm object này).")]
    [SerializeField] private Transform seatAnchor;
    [Tooltip("Tinh chỉnh vị trí ngồi theo trục X/Y để khớp sát mặt tile ghế.")]
    [SerializeField] private Vector2 seatOffset = Vector2.zero;
    [Tooltip("Hướng quay mặt của nhân vật khi ngồi xuống.")]
    [SerializeField] private FacingMode facingMode = FacingMode.FaceRight;
    [Tooltip("Thời gian lướt nhẹ Player vào đúng vị trí ngồi (giây).")]
    [SerializeField] private float snapDuration = 0.12f;

    [Header("Tương tác bằng phím")]
    [SerializeField] private Key interactKey = Key.F;
    [SerializeField] private string interactKeyLabel = "F";
    [SerializeField] private string sitPromptText = "Ngồi nghỉ";
    [SerializeField] private string standPromptText = "Đứng dậy";
    [SerializeField] private bool requireGrounded = true;

    [Header("Checkpoint (Tùy chọn)")]
    [Tooltip("Bật nếu đây là ghế Checkpoint: lưu điểm hồi sinh, hồi đầy máu và cho phép cường hóa trong Inventory khi đang ngồi.")]
    [SerializeField] private bool healFullOnSit = true;
    [Tooltip("Tiêu đề thông báo hiện trên HUD khi ngồi (để trống nếu không cần hiện).")]
    [SerializeField] private string restToastTitle = "CHECKPOINT";
    [SerializeField] private string restToastBody = "Đã hồi đầy máu · Mở Hành Trang [B / Tab] → Cường Hóa để nâng cấp";

    [Header("Sự kiện mở rộng")]
    public UnityEvent onSitStarted;
    public UnityEvent onStandUp;

    /// <summary>
    /// True khi Player đang ngồi trên một ghế Checkpoint (healFullOnSit == true).
    /// Dùng để mở khóa chức năng Cường Hóa trong tab Cường Hóa của Inventory.
    /// </summary>
    public static SitSpot ActiveCheckpointSpot { get; private set; }
    public static bool IsPlayerAtCheckpoint => ActiveCheckpointSpot != null && ActiveCheckpointSpot.IsOccupied && ActiveCheckpointSpot.healFullOnSit;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticCheckpointState()
    {
        ActiveCheckpointSpot = null;
    }

    private PlayerController playerInRange;
    private bool isOccupied;
    private Coroutine snapCoroutine;

    public bool IsOccupied => isOccupied;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.size = new Vector2(3.0f, 3.0f);
        }
    }

    private void Update()
    {
        if (playerInRange == null) return;
        if (Time.timeScale <= 0f) return;

        // Đồng bộ nếu Player tự đứng dậy bằng phím di chuyển / nhảy (A / D / Space)
        if (isOccupied && !playerInRange.IsSitting)
        {
            HandleStoodUp(stillInRange: true);
            return;
        }

        if (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (InventoryUIController.IsAnyOpen) return;

            if (isOccupied)
            {
                StandUp();
            }
            else
            {
                TrySitDown();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = ResolvePlayer(other);
        if (player == null) return;

        playerInRange = player;
        if (!isOccupied)
        {
            ShowPrompt(sitPromptText);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player = ResolvePlayer(other);
        if (player == null || player != playerInRange) return;

        if (isOccupied)
        {
            StandUp(hidePrompt: true);
        }
        else
        {
            HidePrompt();
        }

        playerInRange = null;
    }

    private void OnDisable()
    {
        if (snapCoroutine != null)
        {
            StopCoroutine(snapCoroutine);
            snapCoroutine = null;
        }

        if (isOccupied && playerInRange != null)
        {
            playerInRange.SetSitting(false);
            isOccupied = false;
        }

        if (ActiveCheckpointSpot == this)
        {
            ActiveCheckpointSpot = null;
        }

        if (playerInRange != null)
        {
            HidePrompt();
            playerInRange = null;
        }
    }

    public Vector3 GetSeatWorldPosition()
    {
        Vector3 basePos = seatAnchor != null ? seatAnchor.position : transform.position;
        return new Vector3(basePos.x + seatOffset.x, basePos.y + seatOffset.y, 0f);
    }

    public bool TrySitDown()
    {
        if (playerInRange == null || isOccupied) return false;
        if (requireGrounded && !playerInRange.IsGrounded) return false;

        isOccupied = true;
        SFXManager.Play("sfx_checkpoint_rest", 0.85f);
        ApplyFacing(playerInRange);
        playerInRange.SetSitting(true);

        if (snapCoroutine != null) StopCoroutine(snapCoroutine);
        snapCoroutine = StartCoroutine(SnapPlayerToSeatRoutine(playerInRange));

        if (healFullOnSit)
        {
            ActiveCheckpointSpot = this;
            // Lưu ghế này làm Checkpoint, lưu JSON Save File và kích hoạt hồi sinh quái thường theo GDD
            SlumWorldState.SetCheckpoint(gameObject.scene.name, GetSeatWorldPosition());
            SlumWorldState.NotifyCheckpointRested();
            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

            PlayerHealth playerHealth = playerInRange.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.HealFull();
            }
            else if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.SetHealth(
                    GameplayHUDController.Instance.MaxHealth,
                    GameplayHUDController.Instance.MaxHealth,
                    animate: true);
            }
        }

        if (!string.IsNullOrEmpty(restToastTitle) && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(restToastTitle, restToastBody);
        }

        ShowPrompt(standPromptText);
        onSitStarted?.Invoke();
        return true;
    }

    public void StandUp(bool hidePrompt = false)
    {
        if (!isOccupied) return;

        if (snapCoroutine != null)
        {
            StopCoroutine(snapCoroutine);
            snapCoroutine = null;
        }

        if (playerInRange != null && playerInRange.IsSitting)
        {
            playerInRange.SetSitting(false);
        }

        HandleStoodUp(stillInRange: !hidePrompt && playerInRange != null);
    }

    private void HandleStoodUp(bool stillInRange)
    {
        isOccupied = false;
        if (ActiveCheckpointSpot == this)
        {
            ActiveCheckpointSpot = null;
        }

        if (stillInRange)
        {
            ShowPrompt(sitPromptText);
        }
        else
        {
            HidePrompt();
        }

        onStandUp?.Invoke();
    }

    private IEnumerator SnapPlayerToSeatRoutine(PlayerController player)
    {
        Vector3 startPos = player.transform.position;
        Vector3 targetPos = GetSeatWorldPosition();
        targetPos.z = startPos.z;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (snapDuration <= 0.01f)
        {
            MovePlayer(player, rb, targetPos);
            snapCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < snapDuration && isOccupied && player != null && player.IsSitting)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / snapDuration));
            Vector3 next = Vector3.Lerp(startPos, targetPos, t);
            MovePlayer(player, rb, next);
            yield return null;
        }

        if (isOccupied && player != null && player.IsSitting)
        {
            MovePlayer(player, rb, targetPos);
        }

        snapCoroutine = null;
    }

    private static void MovePlayer(PlayerController player, Rigidbody2D rb, Vector3 pos)
    {
        player.transform.position = pos;
        if (rb != null)
        {
            rb.position = new Vector2(pos.x, pos.y);
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void ApplyFacing(PlayerController player)
    {
        if (facingMode == FacingMode.KeepCurrent) return;

        Vector3 scale = player.transform.localScale;
        float absX = Mathf.Abs(scale.x);
        scale.x = facingMode == FacingMode.FaceRight ? absX : -absX;
        player.transform.localScale = scale;
    }

    private void ShowPrompt(string text)
    {
        if (GameplayHUDController.Instance == null) return;
        string keyLabel = string.IsNullOrEmpty(interactKeyLabel) ? interactKey.ToString().ToUpperInvariant() : interactKeyLabel;
        string prompt = string.IsNullOrEmpty(text) ? "Ngồi nghỉ" : text;
        GameplayHUDController.Instance.ShowInteractPrompt(keyLabel, prompt);
    }

    private static void HidePrompt()
    {
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }
    }

    private static PlayerController ResolvePlayer(Collider2D other)
    {
        if (other == null) return null;
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) player = other.GetComponentInParent<PlayerController>();
        return player;
    }

    public void ConfigureAnchor(Transform anchor)
    {
        seatAnchor = anchor;
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.color = new Color(0.95f, 0.70f, 0.25f, 0.16f);
            Vector3 worldCenter = transform.TransformPoint(col.offset);
            Vector3 worldSize = new Vector3(col.size.x * Mathf.Abs(transform.lossyScale.x), col.size.y * Mathf.Abs(transform.lossyScale.y), 0.1f);
            Gizmos.DrawCube(worldCenter, worldSize);

            Gizmos.color = new Color(0.95f, 0.70f, 0.25f, 0.85f);
            Gizmos.DrawWireCube(worldCenter, worldSize);
        }

        Vector3 seat = GetSeatWorldPosition();
        Gizmos.color = new Color(0.25f, 0.92f, 1f, 0.95f);
        Gizmos.DrawSphere(seat, 0.18f);
        Gizmos.DrawLine(seat + Vector3.left * 0.45f, seat + Vector3.right * 0.45f);

        if (facingMode != FacingMode.KeepCurrent)
        {
            float dir = facingMode == FacingMode.FaceRight ? 1f : -1f;
            Vector3 arrowStart = seat + new Vector3(0f, 0.8f, 0f);
            Vector3 arrowEnd = arrowStart + new Vector3(dir * 0.9f, 0f, 0f);
            Gizmos.DrawLine(arrowStart, arrowEnd);
            Gizmos.DrawLine(arrowEnd, arrowEnd + new Vector3(-dir * 0.25f, 0.2f, 0f));
            Gizmos.DrawLine(arrowEnd, arrowEnd + new Vector3(-dir * 0.25f, -0.2f, 0f));
        }
    }
}
