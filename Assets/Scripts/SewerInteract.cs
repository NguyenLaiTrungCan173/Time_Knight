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

    [Header("Chuyển Map (Bật khi đã tạo xong Scene đích)")]
    [SerializeField] private bool loadSceneOnInteract = false;
    [SerializeField] private string targetSceneName = "Level100";

    [Header("Sự kiện mở rộng khi ấn E")]
    public UnityEvent onInteract;

    private bool playerInRange;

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
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        if (promptE != null)
        {
            promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (promptE != null)
        {
            promptE.SetActive(false);
        }
    }

    private void Interact()
    {
        Debug.Log("[SewerShortcut] Người chơi đã ấn E tương tác với ống cống!");
        onInteract?.Invoke();

        if (loadSceneOnInteract && !string.IsNullOrEmpty(targetSceneName))
        {
            SceneManager.LoadScene(targetSceneName);
        }
    }

    private bool IsEPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}