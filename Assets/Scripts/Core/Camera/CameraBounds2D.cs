using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraBounds2D : MonoBehaviour
{
    [Header("Mục tiêu & Background")]
    [SerializeField] private Transform target; // Kéo Player vào đây
    [SerializeField] private SpriteRenderer backgroundRenderer; // Kéo object chứa ảnh Background vào đây

    [Header("Độ mượt khi bám theo")]
    [SerializeField] private float smoothSpeed = 8f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        ResolveTargetIfMissing();
        if (target != null && backgroundRenderer != null)
        {
            transform.position = ComputeClampedPosition();
        }
    }

    private void LateUpdate()
    {
        if (target == null) ResolveTargetIfMissing();
        if (target == null || backgroundRenderer == null) return;

        Vector3 desiredPos = ComputeClampedPosition();
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }

    private void ResolveTargetIfMissing()
    {
        if (target != null) return;
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null) target = pObj.transform;
        }
    }

    private Vector3 ComputeClampedPosition()
    {
        // Tính nửa chiều cao và nửa chiều rộng vùng nhìn thấy của Camera
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        // Lấy biên thực tế của tấm Background
        Bounds bgBounds = backgroundRenderer.bounds;

        float minX = bgBounds.min.x + camHalfWidth;
        float maxX = bgBounds.max.x - camHalfWidth;
        float minY = bgBounds.min.y + camHalfHeight;
        float maxY = bgBounds.max.y - camHalfHeight;

        // Nếu Background nhỏ hơn khung Camera ở trục nào thì khóa cứng tâm trục đó
        float clampedX = (minX > maxX) ? bgBounds.center.x : Mathf.Clamp(target.position.x, minX, maxX);
        float clampedY = (minY > maxY) ? bgBounds.center.y : Mathf.Clamp(target.position.y, minY, maxY);

        return new Vector3(clampedX, clampedY, transform.position.z);
    }
}