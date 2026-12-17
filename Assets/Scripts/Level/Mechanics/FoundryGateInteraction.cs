
using UnityEngine;

public class FoundryGateInteraction : MonoBehaviour
{
    [SerializeField] private FoundryGateController gateController;
    [SerializeField] private bool closeOnExit = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Transform playerRoot = other.transform.root;
        if (!playerRoot.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null)
            return;

        if (gateController != null)
        {
            gateController.OpenGate();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!closeOnExit) return;

        Transform playerRoot = other.transform.root;
        if (!playerRoot.CompareTag("Player") && other.GetComponentInParent<PlayerController>() == null)
            return;

        if (gateController != null)
        {
            gateController.CloseGate();
        }
    }
}
