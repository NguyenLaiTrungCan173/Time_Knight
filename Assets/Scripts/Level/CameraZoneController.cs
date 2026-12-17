using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Switches priority between upper and lower CinemachineCameras with hysteresis
/// so each vertical zone stays confined to its own RoomBounds.
/// </summary>
public class CameraZoneController : MonoBehaviour
{
    [Header("Target & Cameras")]
    [SerializeField] private Transform target;
    [SerializeField] private CinemachineCamera upperCam;
    [SerializeField] private CinemachineCamera lowerCam;

    [Header("Switch Thresholds (Y)")]
    [Tooltip("Switch to Lower camera when target drops below this Y.")]
    [SerializeField] private float switchDownY = 27.6f;
    [Tooltip("Switch back to Upper camera when target rises above this Y.")]
    [SerializeField] private float switchUpY = 33.6f;

    [Header("Priorities")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    private bool isLowerActive;

    public bool IsLowerActive => isLowerActive;

    private void Start()
    {
        if (target == null)
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null) target = player.transform;
        }

        if (target != null)
        {
            SetLowerZone(target.position.y < switchDownY);
        }
        else
        {
            SetLowerZone(false);
        }
    }

    private void Update()
    {
        if (target == null) return;

        float y = target.position.y;
        if (!isLowerActive && y < switchDownY)
        {
            SetLowerZone(true);
        }
        else if (isLowerActive && y > switchUpY)
        {
            SetLowerZone(false);
        }
    }

    public void SetLowerZone(bool useLower)
    {
        isLowerActive = useLower;
        if (upperCam != null) upperCam.Priority.Value = useLower ? inactivePriority : activePriority;
        if (lowerCam != null) lowerCam.Priority.Value = useLower ? activePriority : inactivePriority;
    }

    public void Configure(Transform targetTransform, CinemachineCamera upper, CinemachineCamera lower, float downY, float upY)
    {
        target = targetTransform;
        upperCam = upper;
        lowerCam = lower;
        switchDownY = downY;
        switchUpY = upY;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.8f);
        Gizmos.DrawLine(new Vector3(-10f, switchDownY, 0f), new Vector3(180f, switchDownY, 0f));
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.8f);
        Gizmos.DrawLine(new Vector3(-10f, switchUpY, 0f), new Vector3(180f, switchUpY, 0f));
    }
}
