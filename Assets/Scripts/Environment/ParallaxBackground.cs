using UnityEngine;

/// <summary>
/// Quản lý Parallax 5 lớp cho Area 04 - Rich District.
/// Tự động di chuyển các lớp theo Camera với tỉ lệ khác nhau.
/// Hỗ trợ lặp lại hình (infinite horizontal wrap).
/// </summary>
public class ParallaxBackground : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public string layerName;
        public Transform layerTransform;
        [Range(0f, 1f)]
        [Tooltip("0 = đứng yên hoàn toàn (skybox), 1 = đi theo camera 100%")]
        public float parallaxFactorX;
        [Range(0f, 1f)]
        public float parallaxFactorY;
        [Tooltip("Chiều rộng của sprite để thực hiện seamless wrap nếu cần")]
        public float textureWidth = 21.5f; // 1376px / 64 PPU ≈ 21.5 units
        public bool infiniteHorizontal = true;

        [HideInInspector] public Vector3 startPos;
    }

    [Header("Camera Reference")]
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax Layers (Sắp xếp từ xa nhất đến gần nhất)")]
    [SerializeField] private ParallaxLayer[] layers;

    private Vector3 previousCameraPosition;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            previousCameraPosition = cameraTransform.position;
        }

        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
            {
                layer.startPos = layer.layerTransform.position;
            }
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 cameraDelta = cameraTransform.position - previousCameraPosition;

        foreach (var layer in layers)
        {
            if (layer.layerTransform == null) continue;

            // Di chuyển layer dựa theo độ dịch chuyển của Camera
            float moveX = cameraDelta.x * layer.parallaxFactorX;
            float moveY = cameraDelta.y * layer.parallaxFactorY;

            layer.layerTransform.position += new Vector3(moveX, moveY, 0f);

            // Infinite horizontal tiling
            if (layer.infiniteHorizontal && layer.textureWidth > 0f)
            {
                float relativeDistance = cameraTransform.position.x - layer.layerTransform.position.x;
                if (Mathf.Abs(relativeDistance) >= layer.textureWidth)
                {
                    float offset = (relativeDistance > 0 ? 1 : -1) * layer.textureWidth;
                    layer.layerTransform.position += new Vector3(offset, 0f, 0f);
                }
            }
        }

        previousCameraPosition = cameraTransform.position;
    }
}
