using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class RoomExit : MonoBehaviour
{
    [Header("Cấu hình chuyển phòng")]
    [Tooltip("Tên chính xác của Scene muốn chuyển tới (nhớ thêm Scene vào Build Profiles / Build Settings)")]
    public string targetSceneName;

    [Tooltip("Tên điểm xuất hiện ở phòng mới (tuỳ chọn, để trống nếu dùng vị trí mặc định)")]
    public string targetSpawnPointName;

    [Tooltip("Thời gian mờ dần khi chuyển cảnh (giây)")]
    public float fadeDuration = 0.5f;

    [Header("Tương tác bằng phím (tuỳ chọn)")]
    [Tooltip("Bật để hiện nút tương tác và yêu cầu nhấn phím (VD: F) thay vì tự động chuyển cảnh khi chạm")]
    public bool requireInteract;

    [Tooltip("Phím tương tác để kích hoạt cửa")]
    public Key interactKey = Key.F;

    [Tooltip("Ký tự phím hiển thị trên nút gợi ý")]
    public string interactKeyLabel = "F";

    [Tooltip("Nội dung hiển thị trên nút gợi ý (VD: Vào nhà / Ra ngoài)")]
    public string interactPromptText = "Vào nhà";

    [Header("Mở khóa lối tắt (tuỳ chọn)")]
    [Tooltip("Bật trên cổng Cống → Nhà Máy: khi đi từ Cống lên Nhà Máy lần đầu sẽ mở vĩnh viễn lối qua lại 2 chiều.")]
    public bool unlockSewerFactoryShortcut;

    private bool hasTriggered;
    private bool playerInRange;
    private float enableTime;
    private const float AutoTriggerSpawnGrace = 0.35f;

    void OnEnable()
    {
        enableTime = Time.time;
    }

    void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void Update()
    {
        if (!requireInteract || !playerInRange || hasTriggered) return;
        if (Time.timeScale <= 0f) return;

        if (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            TriggerTransition();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!IsPlayer(other)) return;

        if (requireInteract)
        {
            playerInRange = true;
            if (GameplayHUDController.Instance != null)
            {
                string keyLabel = string.IsNullOrEmpty(interactKeyLabel) ? interactKey.ToString().ToUpperInvariant() : interactKeyLabel;
                string prompt = string.IsNullOrEmpty(interactPromptText) ? "Vào" : interactPromptText;
                GameplayHUDController.Instance.ShowInteractPrompt(keyLabel, prompt);
            }
            return;
        }

        if (Time.time - enableTime < AutoTriggerSpawnGrace) return;
        TriggerTransition();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!requireInteract || !playerInRange) return;
        if (!IsPlayer(other)) return;

        playerInRange = false;
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }
    }

    void OnDisable()
    {
        if (playerInRange && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }
        playerInRange = false;
    }

    public void TriggerTransition()
    {
        if (hasTriggered) return;

        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning($"[RoomExit] Chưa nhập Target Scene Name trên {gameObject.name}!", this);
            return;
        }

        hasTriggered = true;
        playerInRange = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }

        if (unlockSewerFactoryShortcut && !SlumWorldState.SewerFactoryShortcutOpened)
        {
            SlumWorldState.SetSewerFactoryShortcutOpened(true);
            SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowNotification(
                    "ĐÃ THÔNG LỐI CỐNG ↔ NHÀ MÁY!",
                    "Từ giờ bạn có thể qua lại tự do 2 chiều giữa Nhà Máy và Khu Cống Ngầm.");
            }
        }

        if (!string.IsNullOrEmpty(targetSpawnPointName))
        {
            PlayerPrefs.SetString("NextSpawnPoint", targetSpawnPointName);
        }

        SceneFader.Instance.FadeToScene(targetSceneName, fadeDuration);
    }

    private static bool IsPlayer(Collider2D other)
    {
        return other.CompareTag("Player") || other.GetComponent<PlayerController>() != null;
    }
}
