using UnityEngine;

/// <summary>
/// Mảnh Ký Ức Thời Gian rơi ra trên sàn đấu trường sau khi đánh bại Boss 3 màn chính:
/// - Boss 1 (Khu Ổ Chuột — SlumsGolem): item_memory_shard_slums -> phát hồi ức Ổ Chuột (2 tranh).
/// - Boss 2 (Khu Nhà Máy — FactoryMech): item_memory_shard_factory -> phát hồi ức Nhà Máy (2 tranh).
/// - Boss 3 (Khu Nhà Giàu — NobleLord): item_memory_shard_upper -> kích hoạt Hội Ngộ, Sự Thật & Ending A/B.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class MemoryFragmentItem : MonoBehaviour
{
    [SerializeField] private SlumWorldState.BossId bossId = SlumWorldState.BossId.NobleLord;
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private float bobHeight = 0.35f;
    [SerializeField] private bool triggerEndingOnCollect = true;

    private Vector3 startPos;
    private Vector3 baseScale = new Vector3(2.2f, 2.2f, 1f);
    private bool collected = false;

    public static MemoryFragmentItem SpawnForBoss(SlumWorldState.BossId targetBoss, Vector3 worldPos, Sprite fallbackSprite = null)
    {
        GameObject obj = new GameObject($"MemoryFragment_{targetBoss}");
        obj.transform.position = worldPos;
        MemoryFragmentItem item = obj.AddComponent<MemoryFragmentItem>();

        Sprite art = LoadShardSprite(targetBoss) ?? fallbackSprite;
        item.InitializeForBoss(targetBoss, art, triggerEnding: targetBoss == SlumWorldState.BossId.NobleLord);
        return item;
    }

    public static Sprite LoadShardSprite(SlumWorldState.BossId targetBoss)
    {
        string path = targetBoss switch
        {
            SlumWorldState.BossId.SlumsGolem => "Art/Story/item_memory_shard_slums",
            SlumWorldState.BossId.FactoryMech => "Art/Story/item_memory_shard_factory",
            SlumWorldState.BossId.NobleLord => "Art/Story/item_memory_shard_upper",
            _ => "Art/Story/item_memory_shard_slums"
        };
        return StoryCutsceneController.LoadStorySprite(path);
    }

    public void Initialize(Sprite fragmentSprite, bool triggerEnding = true)
    {
        Sprite preferred = LoadShardSprite(SlumWorldState.BossId.NobleLord) ?? fragmentSprite;
        InitializeForBoss(SlumWorldState.BossId.NobleLord, preferred, triggerEnding);
    }

    public void InitializeForBoss(SlumWorldState.BossId targetBoss, Sprite fragmentSprite, bool triggerEnding)
    {
        bossId = targetBoss;
        triggerEndingOnCollect = triggerEnding;
        startPos = transform.position;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (fragmentSprite != null) sr.sprite = fragmentSprite;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 15;
            sr.color = Color.white;
        }

        baseScale = new Vector3(2.4f, 2.4f, 1f);
        transform.localScale = baseScale;

        var col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.radius = 1.25f;
        }

        if (GameplayHUDController.Instance != null)
        {
            string title = targetBoss switch
            {
                SlumWorldState.BossId.SlumsGolem => "MẢNH KÝ ỨC KHU Ổ CHUỘT",
                SlumWorldState.BossId.FactoryMech => "MẢNH KÝ ỨC KHU NHÀ MÁY",
                SlumWorldState.BossId.NobleLord => "MẢNH KÝ ỨC THỜI GIAN CUỐI",
                _ => "MẢNH KÝ ỨC THỜI GIAN"
            };
            string subtitle = targetBoss == SlumWorldState.BossId.NobleLord
                ? "Tiến lại nhặt Mảnh Ký Ức để khép lại hành trình!"
                : "Tiến lại nhặt pha lê ký ức để đánh thức hồi ức cốt truyện!";
            GameplayHUDController.Instance.ShowNotification(title, subtitle);
        }
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        float t = Time.time;
        transform.position = startPos + new Vector3(0f, Mathf.Sin(t * bobSpeed) * bobHeight, 0f);
        float pulse = 1f + 0.06f * Mathf.Sin(t * 4.5f);
        transform.localScale = baseScale * pulse;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other == null) return;
        if (!other.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null) return;

        collected = true;
        SFXManager.Play("sfx_pickup_item", 0.95f);

        StoryCutsceneController.EnsureInstance().SuppressNextAutoBossMemory(bossId);
        SlumWorldState.MarkBossDefeated(bossId);
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

        if (bossId == SlumWorldState.BossId.NobleLord)
        {
            var exit = Object.FindFirstObjectByType<LevelExit>();
            if (exit != null) exit.UnlockExit();

            if (triggerEndingOnCollect)
            {
                EndingController.TriggerGameEnding();
            }
        }
        else
        {
            StoryCutsceneController.EnsureInstance().PlayBossMemory(bossId);
        }

        Destroy(gameObject, 0.08f);
    }
}
