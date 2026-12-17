using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Converts contiguous horizontal tile runs painted on a Tilemap into independent
/// CollapsiblePlatform instances at runtime, allowing designers to paint collapsible
/// bridges directly in Tile Palette just like Tilemap_Hazards.
/// </summary>
[RequireComponent(typeof(Tilemap), typeof(TilemapRenderer))]
public class CollapsibleTilemapManager : MonoBehaviour
{
    [Header("Collapsible Timing")]
    [SerializeField] private float collapseDelay = 1.5f;
    [SerializeField] private float respawnDelay = 3.0f;
    [SerializeField] private float shakeMagnitude = 0.12f;

    [Header("Platform Collider")]
    [SerializeField] private float colliderHeight = 0.7f;
    [SerializeField] private float colliderOffsetY = 0.64f;

    private void Awake()
    {
        BuildCollapsibleSegments();
    }

    private void BuildCollapsibleSegments()
    {
        Tilemap tilemap = GetComponent<Tilemap>();
        TilemapRenderer tmRenderer = GetComponent<TilemapRenderer>();
        if (tilemap == null) return;

        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;
        if (bounds.size.x <= 0 || bounds.size.y <= 0) return;

        int groundLayer = LayerMask.NameToLayer("Ground ");
        if (groundLayer < 0) groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer < 0) groundLayer = gameObject.layer != 0 ? gameObject.layer : 8;

        float cellWidth = tilemap.layoutGrid != null ? tilemap.layoutGrid.cellSize.x : 2f;
        int sortingLayerId = tmRenderer != null ? tmRenderer.sortingLayerID : 0;
        int sortingOrder = tmRenderer != null ? tmRenderer.sortingOrder : 2;

        for (int z = bounds.zMin; z < bounds.zMax; z++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                int x = bounds.xMin;
                while (x < bounds.xMax)
                {
                    Vector3Int startCell = new Vector3Int(x, y, z);
                    if (!tilemap.HasTile(startCell))
                    {
                        x++;
                        continue;
                    }

                    int startX = x;
                    Vector3 prevPos = GetTileLocalPosition(tilemap, startCell);

                    while (x + 1 < bounds.xMax)
                    {
                        Vector3Int nextCell = new Vector3Int(x + 1, y, z);
                        if (!tilemap.HasTile(nextCell)) break;

                        Vector3 nextPos = GetTileLocalPosition(tilemap, nextCell);
                        if (Mathf.Abs(nextPos.y - prevPos.y) > 0.05f ||
                            Mathf.Abs((nextPos.x - prevPos.x) - cellWidth) > 0.05f)
                        {
                            break;
                        }

                        prevPos = nextPos;
                        x++;
                    }
                    int endX = x;

                    CreateSegment(tilemap, startX, endX, y, z, cellWidth, groundLayer, sortingLayerId, sortingOrder);
                    x++;
                }
            }
        }

        if (tmRenderer != null)
        {
            tmRenderer.enabled = false;
        }
    }

    private static Vector3 GetTileLocalPosition(Tilemap tilemap, Vector3Int cell)
    {
        Matrix4x4 mtx = tilemap.GetTransformMatrix(cell);
        return tilemap.GetCellCenterLocal(cell) + new Vector3(mtx.m03, mtx.m13, mtx.m23);
    }

    private void CreateSegment(
        Tilemap tilemap,
        int startX,
        int endX,
        int y,
        int z,
        float cellWidth,
        int layer,
        int sortingLayerId,
        int sortingOrder)
    {
        Vector3 startCenter = GetTileLocalPosition(tilemap, new Vector3Int(startX, y, z));
        Vector3 endCenter = GetTileLocalPosition(tilemap, new Vector3Int(endX, y, z));
        Vector3 segmentCenter = (startCenter + endCenter) * 0.5f;

        var segmentObj = new GameObject($"Collapsible_{y}_{startX}_{endX}");
        segmentObj.layer = layer;
        segmentObj.transform.SetParent(transform, false);
        segmentObj.transform.localPosition = segmentCenter;

        for (int cx = startX; cx <= endX; cx++)
        {
            Vector3Int cell = new Vector3Int(cx, y, z);
            Sprite sp = tilemap.GetSprite(cell);
            Matrix4x4 mtx = tilemap.GetTransformMatrix(cell);
            Color col = tilemap.GetColor(cell);

            if (sp != null)
            {
                var tileObj = new GameObject($"Tile_{cx}");
                tileObj.layer = layer;
                tileObj.transform.SetParent(segmentObj.transform, false);
                tileObj.transform.localPosition = GetTileLocalPosition(tilemap, cell) - segmentCenter;
                tileObj.transform.localRotation = mtx.rotation;
                tileObj.transform.localScale = mtx.lossyScale;

                var sr = tileObj.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.color = col;
                sr.sortingLayerID = sortingLayerId;
                sr.sortingOrder = sortingOrder;
            }

            tilemap.SetTile(cell, null);
        }

        int tileCount = endX - startX + 1;
        var box = segmentObj.AddComponent<BoxCollider2D>();
        box.size = new Vector2(tileCount * cellWidth, colliderHeight);
        box.offset = new Vector2(0f, colliderOffsetY);

        var cp = segmentObj.AddComponent<CollapsiblePlatform>();
        cp.Configure(collapseDelay, respawnDelay, shakeMagnitude);
    }
}
