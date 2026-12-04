using UnityEngine;

/// <summary>
/// Chìa Khóa Thời Gian (Temporal Key) rơi ra khi Baron Von Tempo bị đánh bại.
/// Nhặt chìa khóa sẽ mở cổng thoát màn chơi (LevelExit) tại Zone 5.
/// </summary>
public class TemporalKeyItem : MonoBehaviour
{
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private float bobHeight = 0.25f;

    private Vector3 startPos;
    private bool collected = false;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + new Vector3(0, Mathf.Sin(Time.time * bobSpeed) * bobHeight, 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            Debug.Log("PLAYER COLLECTED THE TEMPORAL KEY! Manor gates are now open!");

            // Unlock Level Exit
            var exit = Object.FindFirstObjectByType<LevelExit>();
            if (exit != null) exit.UnlockExit();

            Destroy(gameObject, 0.1f);
        }
    }
}
