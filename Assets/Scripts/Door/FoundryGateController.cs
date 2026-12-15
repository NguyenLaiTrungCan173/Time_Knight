
using UnityEngine;

public class FoundryGateController : MonoBehaviour
{
    [SerializeField] private Animator gateAnimator;
    [SerializeField] private Collider2D gateBlocker;

    private bool isOpened = false;

    public void OpenGate()
    {
        if (isOpened) return;

        isOpened = true;

        if (gateBlocker != null)
            gateBlocker.enabled = false;

        gateAnimator.SetTrigger("Open");
    }
}
