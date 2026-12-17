using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Level105EncounterManager : MonoBehaviour
{
    [Header("1. Danh sách quái Elite cần tiêu diệt trước")]
    [Tooltip("Kéo Monster và Monster2 từ Hierarchy vào đây")]
    [SerializeField] private List<GameObject> eliteMonsters = new List<GameObject>();

    [Header("2. Boss & Delay xuất hiện")]
    [Tooltip("Kéo object Boss trong Hierarchy vào đây (script sẽ tự ẩn Boss lúc đầu)")]
    [SerializeField] private GameObject bossObject;
    [SerializeField] private float bossSpawnDelay = 1.5f;

    [Header("3. Vùng Trigger qua màn sau khi Boss chết")]
    [Tooltip("Kéo object cổng/vùng Trigger chuyển màn vào đây (script sẽ tự tắt lúc đầu)")]
    [SerializeField] private GameObject nextLevelTriggerObject;
    [SerializeField] private float triggerActivateDelay = 1.5f;

    [Header("4. Sự kiện mở rộng (Âm thanh, Rung camera, Hiệu ứng...)")]
    public UnityEvent onBossSpawned;
    public UnityEvent onLevelCleared;

    private bool bossSpawned = false;
    private bool levelCleared = false;
    private BossHealth bossHealth;

    private void Awake()
    {
        // Đảm bảo Boss ẩn hoàn toàn lúc mới vào màn
        if (bossObject != null)
        {
            bossHealth = bossObject.GetComponent<BossHealth>();
            bossObject.SetActive(false);
        }

        // Đảm bảo vùng Trigger qua màn bị khóa/ẩn lúc đầu
        if (nextLevelTriggerObject != null)
        {
            nextLevelTriggerObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (bossHealth != null)
        {
            bossHealth.OnBossDied += HandleBossDied;
        }
    }

    private void OnDisable()
    {
        if (bossHealth != null)
        {
            bossHealth.OnBossDied -= HandleBossDied;
        }
    }

    private void Update()
    {
        if (bossSpawned || levelCleared) return;

        // Xóa các phần tử null (khi quái bị Destroy) hoặc kiểm tra đã tắt Active chưa
        eliteMonsters.RemoveAll(monster => monster == null || !monster.activeInHierarchy);

        if (eliteMonsters.Count == 0)
        {
            bossSpawned = true;
            StartCoroutine(SpawnBossRoutine());
        }
    }

    private IEnumerator SpawnBossRoutine()
    {
        yield return new WaitForSeconds(bossSpawnDelay);

        if (bossObject != null)
        {
            bossObject.SetActive(true);
            onBossSpawned?.Invoke();
        }
    }

    private void HandleBossDied()
    {
        if (levelCleared) return;
        levelCleared = true;
        StartCoroutine(ActivateNextLevelTriggerRoutine());
    }

    private IEnumerator ActivateNextLevelTriggerRoutine()
    {
        yield return new WaitForSeconds(triggerActivateDelay);

        if (nextLevelTriggerObject != null)
        {
            nextLevelTriggerObject.SetActive(true);
        }

        onLevelCleared?.Invoke();
    }
}