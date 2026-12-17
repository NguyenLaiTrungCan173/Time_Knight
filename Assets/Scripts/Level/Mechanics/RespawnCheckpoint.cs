using UnityEngine;

public class RespawnCheckpoint : MonoBehaviour
{
    [SerializeField] private LavaHazard lavaHazard;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && lavaHazard != null)
        {
            lavaHazard.SetRespawnPoint(transform);
        }
    }
}