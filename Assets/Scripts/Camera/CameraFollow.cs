using UnityEngine;

/// <summary>
/// Camera follow player với damping và bounds.
/// Hỗ trợ offset, deadzone và look-ahead.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);

    [Header("Deadzone (không follow khi trong vùng này)")]
    [SerializeField] private bool useDeadzone = true;
    [SerializeField] private float deadzoneX = 0.5f;
    [SerializeField] private float deadzoneY = 0.3f;

    [Header("Camera Bounds (giới hạn di chuyển camera)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX = -50f;
    [SerializeField] private float maxX = 50f;
    [SerializeField] private float minY = -10f;
    [SerializeField] private float maxY = 20f;

    private Vector3 velocity = Vector3.zero;
    private Vector3 desiredPosition;

    private void Awake()
    {
        // Auto-find player nếu không assign
        if (target == null)
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position + offset;

        // Deadzone check
        if (useDeadzone)
        {
            float dx = Mathf.Abs(targetPos.x - transform.position.x + offset.x) - deadzoneX;
            float dy = Mathf.Abs(targetPos.y - transform.position.y + offset.y) - deadzoneY;
            if (dx <= 0 && dy <= 0) return;
        }

        desiredPosition = targetPos;

        // Clamp to bounds
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        desiredPosition.z = offset.z;

        // Smooth move
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            1f / smoothSpeed
        );
    }

    /// <summary>Snap camera ngay đến target (dùng khi load scene/checkpoint).</summary>
    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        velocity = Vector3.zero;
    }

    public void SetTarget(Transform newTarget) => target = newTarget;
}
