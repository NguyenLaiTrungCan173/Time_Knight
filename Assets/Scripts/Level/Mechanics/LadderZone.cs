
using UnityEngine;

public class LadderZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        LadderClimb player = other.GetComponentInParent<LadderClimb>();

        if (player != null)
        {
            player.SetNearbyLadder(transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        LadderClimb player = other.GetComponentInParent<LadderClimb>();

        if (player != null)
        {
            player.ClearNearbyLadder(transform);
        }
    }
}

