using UnityEngine;

public class SteamBlastTrigger : MonoBehaviour
{
    private SteamValve parentValve;

    private void Awake()
    {
        parentValve = GetComponentInParent<SteamValve>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && parentValve != null)
        {
            parentValve.PushPlayer(other);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && parentValve != null)
        {
            parentValve.PushPlayer(other);
        }
    }
}