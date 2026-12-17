using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class LadderClimbZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }
}
