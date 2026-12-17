using UnityEngine;

/// <summary>
/// Trình phát VFX Sprite Sheet một lần (one-shot) gọn nhẹ dành cho hiệu ứng xuất từ pixelfx.
/// Tự chạy tuần tự mảng frame theo đúng FPS và tự hủy GameObject khi kết thúc.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class OneShotSpriteVFX : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 30f;
    [SerializeField] private bool destroyOnFinish = true;

    private SpriteRenderer sr;
    private Transform followTarget;
    private Vector3 followOffset;
    private float elapsed;
    private int lastFrameIndex = -1;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0 && sr != null)
        {
            sr.sprite = frames[0];
            lastFrameIndex = 0;
        }
    }

    /// <summary>
    /// Tùy chỉnh hướng lật, góc xoay và mục tiêu bám theo (tùy chọn) ngay sau khi Instantiate.
    /// </summary>
    public void Setup(int facingDir = 1, float zRotationDeg = 0f, Transform targetToFollow = null, Vector3 localOffset = default)
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (facingDir >= 0 ? 1f : -1f);
        transform.localScale = s;

        if (Mathf.Abs(zRotationDeg) > 0.01f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, zRotationDeg);
        }

        followTarget = targetToFollow;
        followOffset = localOffset;
        if (followTarget != null)
        {
            transform.position = followTarget.position + followOffset;
        }
    }

    private void Update()
    {
        if (followTarget != null)
        {
            transform.position = followTarget.position + followOffset;
        }

        if (frames == null || frames.Length == 0)
        {
            if (destroyOnFinish) Destroy(gameObject);
            return;
        }

        elapsed += Time.deltaTime;
        int idx = Mathf.FloorToInt(elapsed * Mathf.Max(1f, fps));
        if (idx >= frames.Length)
        {
            if (destroyOnFinish)
            {
                Destroy(gameObject);
            }
            else
            {
                enabled = false;
            }
            return;
        }

        if (idx != lastFrameIndex)
        {
            lastFrameIndex = idx;
            if (sr != null) sr.sprite = frames[idx];
        }
    }
}
