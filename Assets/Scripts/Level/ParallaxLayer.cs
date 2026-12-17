using UnityEngine;

/// <summary>
/// Seamless horizontal + damped vertical parallax background layer with 3-tile wrapping.
/// followFactor = 1.0 locks to camera (infinitely far), 0.0 locks to world.
/// Supports dynamic room theme snapping via SnapToCamera().
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField] private Transform cameraTransform;
    [Tooltip("How closely this layer follows the camera (0.85 = far background, 0.35 = near, -0.10 = foreground)")]
    [SerializeField] private Vector2 followFactor = new Vector2(0.6f, 0.99f);
    [SerializeField] private bool infiniteHorizontal = true;
    [SerializeField] private float spriteWorldWidth = 66.048f;
    [Tooltip("Vertical offset relative to the camera center when snapped.")]
    [SerializeField] private float verticalOffset;

    private Vector3 startPos;
    private Vector3 camStartPos;
    private bool initialized;

    private void Start()
    {
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (initialized) return;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (spriteWorldWidth <= 0.01f)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                spriteWorldWidth = sr.bounds.size.x;
            }
        }

        if (cameraTransform != null)
        {
            camStartPos = cameraTransform.position;
        }
        startPos = transform.position;
        initialized = true;
    }

    /// <summary>
    /// Recenters this parallax layer around the active camera before fading a room theme in.
    /// </summary>
    public void SnapToCamera(Transform camOverride = null)
    {
        if (camOverride != null) cameraTransform = camOverride;
        else if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

        if (spriteWorldWidth <= 0.01f)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                spriteWorldWidth = sr.bounds.size.x;
            }
        }

        if (cameraTransform != null)
        {
            camStartPos = cameraTransform.position;
            startPos = new Vector3(cameraTransform.position.x, cameraTransform.position.y + verticalOffset, transform.position.z);
            transform.position = startPos;
        }
        else
        {
            startPos = transform.position;
        }

        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized) EnsureInitialized();
        if (cameraTransform == null) return;

        Vector3 camDelta = cameraTransform.position - camStartPos;
        float newX = startPos.x + camDelta.x * followFactor.x;
        float newY = startPos.y + camDelta.y * followFactor.y;

        if (infiniteHorizontal && spriteWorldWidth > 0.01f)
        {
            float relativeX = cameraTransform.position.x - newX;
            if (Mathf.Abs(relativeX) >= spriteWorldWidth)
            {
                float offset = Mathf.Round(relativeX / spriteWorldWidth) * spriteWorldWidth;
                startPos.x += offset;
                newX += offset;
            }
        }

        transform.position = new Vector3(newX, newY, transform.position.z);
    }

    public void Configure(Transform cam, Vector2 factor, float width, float yOffset = 0f)
    {
        cameraTransform = cam;
        followFactor = factor;
        spriteWorldWidth = width;
        verticalOffset = yOffset;
    }
}
