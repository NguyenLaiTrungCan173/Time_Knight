using UnityEngine;

/// <summary>
/// Mảnh Kí Ức Thời Gian (phần thưởng rơi ra khi đánh bại Boss Đức ông quý tộc).
/// Mở khóa cổng thoát màn chơi (LevelExit) khi Player nhặt.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class MemoryFragmentItem : MonoBehaviour
{
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private float bobHeight = 0.25f;

    private Vector3 startPos;
    private bool collected = false;

    public void Initialize(Sprite fragmentSprite)
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (fragmentSprite != null) sr.sprite = fragmentSprite;
            sr.sortingOrder = 12;
        }

        var col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            col.radius = 0.7f;
        }
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * bobSpeed) * bobHeight, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        Debug.Log("Người chơi đã nhận được Mảnh Kí Ức Thời Gian!");

        var exit = Object.FindFirstObjectByType<LevelExit>();
        if (exit != null) exit.UnlockExit();

        Destroy(gameObject, 0.1f);
    }
}
