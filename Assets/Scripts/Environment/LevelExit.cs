using UnityEngine;

/// <summary>
/// Cổng kết thúc màn chơi Area 04 - Rich District.
/// Kích hoạt khi Boss bị đánh bại và Player có Chìa Khóa Thời Gian.
/// </summary>
public class LevelExit : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool requiresBossDefeated = true;
    [SerializeField] private int completionRewardFragments = 380;

    private bool isUnlocked = false;

    public void UnlockExit()
    {
        isUnlocked = true;
        Debug.Log("Area 04 Level Exit UNLOCKED! Gates are open.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isUnlocked || !requiresBossDefeated)
            {
                TriggerLevelComplete();
            }
            else
            {
                Debug.Log("The Manor Gate is locked by temporal magic! Defeat Baron Von Tempo to proceed.");
            }
        }
    }

    private void TriggerLevelComplete()
    {
        Debug.Log("LEVEL COMPLETED! Congratulations, Player has cleared Area 04: Rich District!");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerVictory(completionRewardFragments);
        }
    }
}
