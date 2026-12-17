using UnityEngine;

/// <summary>
/// Keeps BoxCollider2D dimensions synchronized with SpriteRenderer.size
/// when stretching Tiled hazard or platform prefabs in the Scene view.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class TiledBoxSync : MonoBehaviour
{
    [SerializeField] private bool syncWidth = true;
    [SerializeField] private float widthPadding;
    [SerializeField] private bool syncHeight;
    [SerializeField] private float heightPadding;

    private SpriteRenderer cachedRenderer;
    private BoxCollider2D cachedCollider;
    private Vector2 lastSyncedSize = new Vector2(-1f, -1f);

    private void Awake()
    {
        SyncNow();
    }

    private void OnValidate()
    {
        SyncNow();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Application.isPlaying) return;
        if (cachedRenderer == null) cachedRenderer = GetComponent<SpriteRenderer>();
        if (cachedRenderer != null && cachedRenderer.size != lastSyncedSize)
        {
            SyncNow();
        }
    }
#endif

    public void SyncNow()
    {
        if (cachedRenderer == null) cachedRenderer = GetComponent<SpriteRenderer>();
        if (cachedCollider == null) cachedCollider = GetComponent<BoxCollider2D>();
        if (cachedRenderer == null || cachedCollider == null) return;
        if (cachedRenderer.drawMode == SpriteDrawMode.Simple) return;

        Vector2 spriteSize = cachedRenderer.size;
        Vector2 colSize = cachedCollider.size;

        if (syncWidth)
        {
            colSize.x = Mathf.Max(0.1f, spriteSize.x + widthPadding);
        }

        if (syncHeight)
        {
            colSize.y = Mathf.Max(0.1f, spriteSize.y + heightPadding);
        }

        cachedCollider.size = colSize;
        lastSyncedSize = spriteSize;
    }
}
