using UnityEngine;

public class RoomSpawnPoint : MonoBehaviour
{
    [Header("Cấu hình điểm Spawn")]
    [Tooltip("Tên định danh của điểm spawn (phải khớp với Target Spawn Point Name ở RoomExit phòng trước)")]
    public string spawnPointName = "Start";

    [Tooltip("Tick chọn nếu đây là điểm xuất hiện mặc định khi mới bắt đầu Scene")]
    public bool isDefaultSpawn = true;

    private static ulong? processedSceneHandle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        processedSceneHandle = null;
    }

    void Awake()
    {
        ulong currentHandle = gameObject.scene.handle.GetRawData();
        if (processedSceneHandle == currentHandle) return;
        processedSceneHandle = currentHandle;

        SpawnPlayerInScene();
    }

    void OnDestroy()
    {
        if (processedSceneHandle == gameObject.scene.handle.GetRawData())
        {
            processedSceneHandle = null;
        }
    }

    private void SpawnPlayerInScene()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player == null) return;

        // 0. Nếu vừa hồi sinh từ Checkpoint thuộc Scene này -> đặt thẳng tại ghế Checkpoint
        if (SlumWorldState.ConsumePendingCheckpointRespawn(gameObject.scene.name, out Vector3 checkpointPos))
        {
            player.transform.position = checkpointPos;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = new Vector2(checkpointPos.x, checkpointPos.y);
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        string nextSpawn = PlayerPrefs.GetString("NextSpawnPoint", string.Empty);
        if (!string.IsNullOrEmpty(nextSpawn))
        {
            PlayerPrefs.DeleteKey("NextSpawnPoint");
        }

        RoomSpawnPoint[] allPoints = FindObjectsByType<RoomSpawnPoint>();
        RoomSpawnPoint chosenPoint = null;

        // 1. Ưu tiên tìm điểm spawn khớp với cửa vừa đi vào
        if (!string.IsNullOrEmpty(nextSpawn))
        {
            foreach (RoomSpawnPoint point in allPoints)
            {
                if (point.spawnPointName == nextSpawn)
                {
                    chosenPoint = point;
                    break;
                }
            }
        }

        // 2. Nếu mới bắt đầu game (chưa có NextSpawnPoint) -> dùng điểm mặc định
        if (chosenPoint == null)
        {
            foreach (RoomSpawnPoint point in allPoints)
            {
                if (point.isDefaultSpawn)
                {
                    chosenPoint = point;
                    break;
                }
            }
        }

        if (chosenPoint != null)
        {
            player.transform.position = chosenPoint.transform.position;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isDefaultSpawn ? Color.green : Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.7f);
        Gizmos.DrawLine(transform.position + Vector3.left * 0.4f, transform.position + Vector3.right * 0.4f);
        Gizmos.DrawLine(transform.position + Vector3.down * 0.4f, transform.position + Vector3.up * 0.4f);
    }
}
