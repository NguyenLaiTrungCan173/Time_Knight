using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// HUD (Heads-Up Display) – hiển thị HP player, mảnh thời gian.
/// Gắn vào Canvas.
/// </summary>
public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Player HP")]
    [SerializeField] private Image[] heartImages;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;

    [Header("Time Fragments")]
    [SerializeField] private TextMeshProUGUI fragmentsText;

    [Header("Boss HP Bar")]
    [SerializeField] private GameObject bossHPPanel;
    [SerializeField] private Image bossHPFill;
    [SerializeField] private TextMeshProUGUI bossNameText;

    // ─────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // Subscribe events
        if (TimeFragmentSystem.Instance != null)
            TimeFragmentSystem.Instance.OnFragmentsChanged += UpdateFragmentsUI;

        UpdateFragmentsUI(TimeFragmentSystem.Instance != null ? TimeFragmentSystem.Instance.Fragments : 0);

        // Hide boss bar on start
        if (bossHPPanel != null) bossHPPanel.SetActive(false);
    }

    // ─── Player HP ────────────────────────────────────────

    /// <summary>Gọi khi HP player thay đổi. current và max tính theo "tim".</summary>
    public void UpdatePlayerHP(int currentHearts, int maxHearts)
    {
        if (heartImages == null) return;
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;
            heartImages[i].gameObject.SetActive(i < maxHearts);
            heartImages[i].sprite = i < currentHearts ? heartFull : heartEmpty;
        }
    }

    // ─── Fragments ────────────────────────────────────────

    private void UpdateFragmentsUI(int amount)
    {
        if (fragmentsText != null)
            fragmentsText.text = $"⏱ {amount}";
    }

    // ─── Boss HP Bar ─────────────────────────────────────

    public void ShowBossHPBar(string bossName, float fillAmount = 1f)
    {
        if (bossHPPanel != null) bossHPPanel.SetActive(true);
        if (bossNameText != null) bossNameText.text = bossName;
        UpdateBossHP(fillAmount);
    }

    public void HideBossHPBar()
    {
        if (bossHPPanel != null) bossHPPanel.SetActive(false);
    }

    public void UpdateBossHP(float fillPercent)
    {
        if (bossHPFill != null)
            bossHPFill.fillAmount = Mathf.Clamp01(fillPercent);
    }
}
