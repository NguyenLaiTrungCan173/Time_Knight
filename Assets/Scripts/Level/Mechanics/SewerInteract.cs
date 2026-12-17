using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SewerInteract : MonoBehaviour
{
    [Header("Hiển thị nút tương tác")]
    [SerializeField] private GameObject promptE; // Kéo object PromptE vào đây

    [Header("Khóa lưới sắt rỉ sét (Tùy chọn theo tài liệu Nhà Máy)")]
    [SerializeField] private DestructibleWall requiredBrokenGrate;

    [Header("Chuyển Map (Bật khi đã tạo xong Scene đích)")]
    [SerializeField] private bool loadSceneOnInteract = false;
    [SerializeField] private string targetSceneName = "Level100";

    [Header("Sự kiện mở rộng khi ấn E")]
    public UnityEvent onInteract;

    [Header("Khóa một chiều từ dưới Cống lên")]
    [Tooltip("Chỉ cho phép từ Nhà Máy xuống Cống sau khi người chơi đã hạ Boss Cống và leo từ Cống lên Nhà Máy lần đầu.")]
    [SerializeField] private bool requireSewerAscentFirst = true;

    private bool playerInRange;

    private bool IsGrateUnlocked =>
        (!requireSewerAscentFirst || SlumWorldState.SewerFactoryShortcutOpened) &&
        (requiredBrokenGrate == null || requiredBrokenGrate.IsBroken);

    private void Awake()
    {
        if (promptE != null)
        {
            promptE.SetActive(false); // Ẩn chữ E lúc đầu
        }
    }

    private void Update()
    {
        if (!playerInRange) return;

        if (IsEPressed())
        {
            Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null) return;

        playerInRange = true;
        RefreshPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null) return;

        playerInRange = false;
        if (promptE != null) promptE.SetActive(false);
        if (GameplayHUDController.Instance != null) GameplayHUDController.Instance.HideInteractPrompt();
    }

    private void OnDisable()
    {
        if (playerInRange && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }
        playerInRange = false;
    }

    private void RefreshPrompt()
    {
        if (promptE != null) promptE.SetActive(IsGrateUnlocked);
        if (GameplayHUDController.Instance != null)
        {
            if (IsGrateUnlocked)
                GameplayHUDController.Instance.ShowInteractPrompt("F", "Xuống Nắp Cống Ngầm");
            else if (requireSewerAscentFirst && !SlumWorldState.SewerFactoryShortcutOpened)
                GameplayHUDController.Instance.ShowInteractPrompt("!", "Nắp cống bị chốt từ bên dưới (Cần leo từ Cống lên trước)");
            else
                GameplayHUDController.Instance.ShowInteractPrompt("J", "Chém vỡ lưới sắt rỉ sét để mở Nắp Cống");
        }
    }

    private void Interact()
    {
        if (!IsGrateUnlocked)
        {
            RefreshPrompt();
            if (GameplayHUDController.Instance != null)
            {
                if (requireSewerAscentFirst && !SlumWorldState.SewerFactoryShortcutOpened)
                {
                    GameplayHUDController.Instance.ShowNotification(
                        "NẮP CỐNG BỊ CHỐT TỪ DƯỚI",
                        "Hãy hạ Boss Cống Ngầm và leo từ Cống lên Nhà Máy lần đầu để mở lối qua lại 2 chiều!");
                }
                else
                {
                    GameplayHUDController.Instance.ShowNotification(
                        "LƯỚI SẮT RỈ SÉT",
                        "Chém 3 nhát để đập vỡ lưới sắt và mở đường tắt xuống Cống Ngầm!");
                }
            }
            return;
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.HideInteractPrompt();
        }

        onInteract?.Invoke();

        string dest = string.IsNullOrEmpty(targetSceneName) || targetSceneName == "Level100"
            ? "Sewers_Combined"
            : targetSceneName;
        if (loadSceneOnInteract)
        {
            PlayerPrefs.SetString("NextSpawnPoint", "FromFactory");
            SceneFader.Instance.FadeToScene(dest, 0.45f);
        }
    }

    private bool IsEPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F);
#endif
    }
}