
using UnityEngine;

public class CheckpointDetection : MonoBehaviour
{
    [Header("Checkpoint UI")]
    [SerializeField] private GameObject checkpointIcon;

    private void Start()
    {
        if (checkpointIcon != null)
        {
            checkpointIcon.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (checkpointIcon != null)
                checkpointIcon.SetActive(true);

            Debug.Log("Player đã đến Checkpoint!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (checkpointIcon != null)
                checkpointIcon.SetActive(false);
        }
    }
}
