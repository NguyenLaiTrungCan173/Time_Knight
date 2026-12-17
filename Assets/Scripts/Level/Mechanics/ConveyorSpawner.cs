using UnityEngine;

public class ConveyorSpawner : MonoBehaviour
{
    [Header("Prefab & Điểm kết thúc")]
    [SerializeField] private ConveyorSlab slabPrefab;
    [SerializeField] private Transform endPoint;

    [Header("Thông số băng chuyền")]
    [SerializeField] private float slabSpeed = 2.3f;
    [SerializeField] private float spawnInterval = 2.2f;
    [SerializeField] private bool prewarmOnStart = true;

    private float timer;

    private void Start()
    {
        if (prewarmOnStart && slabPrefab != null && endPoint != null)
        {
            PrewarmConveyor();
        }
    }

    private void Update()
    {
        if (slabPrefab == null || endPoint == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnSlabAt(transform.position.x);
        }
    }

    private void PrewarmConveyor()
    {
        float startX = transform.position.x;
        float endX = endPoint.position.x;
        float totalDistance = Mathf.Abs(endX - startX);
        float direction = Mathf.Sign(endX - startX); // Tự động = -1 khi trôi từ phải sang trái
        float spacing = slabSpeed * spawnInterval;

        for (float dist = spacing; dist < totalDistance; dist += spacing)
        {
            SpawnSlabAt(startX + direction * dist);
        }
    }

    private void SpawnSlabAt(float posX)
    {
        Vector3 spawnPos = new Vector3(posX, transform.position.y, transform.position.z);
        ConveyorSlab newSlab = Instantiate(slabPrefab, spawnPos, Quaternion.identity, transform);
        newSlab.Init(slabSpeed, endPoint.position.x);
    }
}