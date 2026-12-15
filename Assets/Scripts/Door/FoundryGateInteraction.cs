
using UnityEngine;

public class FoundryGateInteraction : MonoBehaviour
{
    [SerializeField] private FoundryGateController gateController;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[Gate] Trigger detected: " + other.name);

        Transform playerRoot = other.transform.root;

        if (!playerRoot.CompareTag("Player"))
        {
            Debug.Log("[Gate] Object is not Player: " + playerRoot.name);
            return;
        }

        Debug.Log("[Gate] Player detected!");

        if (activated) return;

        if (gateController == null)
        {
            Debug.LogError("[Gate] GateController is missing!");
            return;
        }

        activated = true;
        gateController.OpenGate();

        Debug.Log("[Gate] OpenGate called!");
    }
}
