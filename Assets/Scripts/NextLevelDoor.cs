using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class NextLevelDoor : MonoBehaviour
{
    [Header("1. Thiết lập Scene đích")]
    [Tooltip("Nhập tên Scene muốn chuyển tới (ví dụ: Level105). Nếu để trống sẽ tự chuyển sang Scene kế tiếp trong Build Settings.")]
    [SerializeField] private string nextSceneName = "";

    [Header("2. Tương tác phím [E]")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject promptUI;

    [Header("3. Hiệu ứng chuyển cảnh")]
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private UnityEvent onBeforeSceneLoad;

    private bool isPlayerInRange = false;
    private bool isTransitioning = false;
    private float fadeAlpha = 0f;
    private GameObject currentPlayer;
    private Texture2D blackTexture;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        blackTexture = new Texture2D(1, 1);
        blackTexture.SetPixel(0, 0, Color.black);
        blackTexture.Apply();
    }

    private void Update()
    {
        if (isTransitioning) return;

        if (isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            StartTransition();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning || !other.CompareTag("Player")) return;

        isPlayerInRange = true;
        currentPlayer = other.gameObject;

        if (promptUI != null)
        {
            promptUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        currentPlayer = null;

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void StartTransition()
    {
        isTransitioning = true;

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        // Xóa điểm Checkpoint của màn cũ để sang màn mới Player đứng đúng vị trí xuất phát
        PlayerPrefs.DeleteKey("Checkpoint_X");
        PlayerPrefs.DeleteKey("Checkpoint_Y");
        PlayerPrefs.Save();

        // Dừng vận tốc Player lúc màn hình tối dần
        if (currentPlayer != null)
        {
            Rigidbody2D rb = currentPlayer.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        onBeforeSceneLoad?.Invoke();
        StartCoroutine(FadeAndLoadScene());
    }

    private IEnumerator FadeAndLoadScene()
    {
        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeAlpha = Mathf.Clamp01(elapsed / fadeOutDuration);
            yield return null;
        }

        fadeAlpha = 1f;

        if (!string.IsNullOrWhiteSpace(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                Debug.LogWarning("Đã tới Scene cuối cùng trong Build Settings!");
            }
        }
    }

    private void OnGUI()
    {
        if (fadeAlpha <= 0f || blackTexture == null) return;

        GUI.color = new Color(0f, 0f, 0f, fadeAlpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackTexture);
        GUI.color = Color.white;
    }

    private void OnDestroy()
    {
        if (blackTexture != null)
        {
            Destroy(blackTexture);
        }
    }
}