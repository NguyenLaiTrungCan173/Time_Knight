using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý trạng thái game: Pause, Game Over, Victory.
/// Singleton persist qua scenes nếu cần.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Settings")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private bool isGameOver = false;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        CloseAllPanels();
        Time.timeScale = 1f;
    }

    private void Update()
    {
        // Pause bằng Escape (nhường cho PauseMenuController chuẩn nếu có)
        if (PauseMenuController.Instance != null) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !isGameOver)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    // ─── Pause ────────────────────────────────────────────

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    // ─── Game Over ────────────────────────────────────────

    public void TriggerGameOver()
    {
        isGameOver = true;
        Time.timeScale = 0.3f;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // ─── Victory ─────────────────────────────────────────

    public void TriggerVictory(int rewardFragments)
    {
        isGameOver = true;
        if (TimeFragmentSystem.Instance != null)
            TimeFragmentSystem.Instance.AddFragments(rewardFragments);

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // ─── Scene Management ────────────────────────────────

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void CloseAllPanels()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }
}
