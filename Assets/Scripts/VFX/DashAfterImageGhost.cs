using UnityEngine;

/// <summary>
/// Lớp VFX thứ 2 khi Dash: nhân bản đúng sprite hiện tại của nhân vật làm dư ảnh (after-image ghost trail)
/// với màu xanh ngọc thời gian mờ dần rồi tự hủy.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class DashAfterImageGhost : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color startColor;
    private Color endColor;
    private float lifetime;
    private float elapsed;

    public static DashAfterImageGhost Spawn(
        SpriteRenderer source,
        Material overrideMaterial,
        Color startTint,
        Color endTint,
        float duration)
    {
        if (source == null || source.sprite == null) return null;

        GameObject go = new GameObject("DashGhost");
        go.transform.position = source.transform.position;
        go.transform.rotation = source.transform.rotation;
        go.transform.localScale = source.transform.lossyScale;

        SpriteRenderer ghostSr = go.AddComponent<SpriteRenderer>();
        ghostSr.sprite = source.sprite;
        ghostSr.flipX = source.flipX;
        ghostSr.flipY = source.flipY;
        ghostSr.sortingLayerID = source.sortingLayerID;
        ghostSr.sortingOrder = source.sortingOrder - 1;
        ghostSr.sharedMaterial = overrideMaterial != null ? overrideMaterial : source.sharedMaterial;
        ghostSr.color = startTint;

        DashAfterImageGhost ghost = go.AddComponent<DashAfterImageGhost>();
        ghost.sr = ghostSr;
        ghost.startColor = startTint;
        ghost.endColor = endTint;
        ghost.lifetime = Mathf.Max(0.05f, duration);
        return ghost;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / lifetime);
        if (sr != null)
        {
            sr.color = Color.Lerp(startColor, endColor, t * t);
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
