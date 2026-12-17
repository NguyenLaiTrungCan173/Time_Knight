using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Manages per-room CinemachineCameras and RoomBounds across the combined Slums scene.
/// Preserves each original room's exact camera bounds, orthographic size, MainAlley's
/// upper/lower vertical camera split with hysteresis, and per-room Global Light 2D mood.
/// </summary>
public class SlumRoomCameraManager : MonoBehaviour
{
    [Serializable]
    public class RoomCameraZone
    {
        public string roomName = "Room";
        [Tooltip("World-space activation rectangle for this room (extends to doorway midpoints).")]
        public Rect zoneRect;
        public CinemachineCamera primaryCamera;

        [Header("Optional Vertical Split (e.g. MainAlley Upper/Lower)")]
        public bool hasVerticalSplit;
        public CinemachineCamera lowerCamera;
        public float switchDownY = 27.6f;
        public float switchUpY = 33.6f;

        [Header("Room Atmosphere")]
        public float globalLightIntensity = 0.38f;
        [Tooltip("Dynamic Parallax background theme for this room. Rooms sharing the same theme keep continuous parallax without fading.")]
        public RoomBackgroundTheme backgroundTheme;
        public Color gizmoColor = new Color(0.2f, 0.85f, 1f, 0.25f);
    }

    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Light2D globalLight;

    [Header("Switching Settings")]
    [Tooltip("Extra margin around the current room rect to prevent flickering at doorway edges.")]
    [SerializeField] private float roomHysteresis = 1.2f;
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;
    [SerializeField] private float lightBlendSpeed = 4.0f;
    [SerializeField] private float backgroundFadeDuration = 0.65f;

    [Header("Room Zones")]
    [SerializeField] private List<RoomCameraZone> zones = new List<RoomCameraZone>();

    private int activeZoneIndex = -1;
    private bool activeZoneUsingLower;
    private CinemachineCamera activeCamera;
    private RoomBackgroundTheme activeBackgroundTheme;
    private float targetLightIntensity = 0.38f;

    public string ActiveRoomName =>
        activeZoneIndex >= 0 && activeZoneIndex < zones.Count ? zones[activeZoneIndex].roomName : string.Empty;

    public CinemachineCamera ActiveCamera => activeCamera;
    public RoomBackgroundTheme ActiveBackgroundTheme => activeBackgroundTheme;
    public IReadOnlyList<RoomCameraZone> Zones => zones;

    private void Start()
    {
        if (target == null)
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null) target = player.transform;
        }

        if (globalLight == null)
        {
            foreach (Light2D light2D in FindObjectsByType<Light2D>(FindObjectsInactive.Include))
            {
                if (light2D.lightType == Light2D.LightType.Global)
                {
                    globalLight = light2D;
                    break;
                }
            }
        }

        if (target != null)
        {
            BindTargetToAllCameras(target);
            SnapToTargetRoom();
        }
        else if (zones.Count > 0)
        {
            ActivateZone(0, false, snapImmediately: true);
        }
    }

    private void Update()
    {
        if (target == null || zones.Count == 0) return;

        Vector2 pos = target.position;
        int nextIndex = ResolveZoneIndex(pos);

        if (nextIndex != activeZoneIndex && nextIndex >= 0)
        {
            bool useLower = zones[nextIndex].hasVerticalSplit && pos.y < zones[nextIndex].switchDownY;
            ActivateZone(nextIndex, useLower, snapImmediately: false);
        }
        else if (activeZoneIndex >= 0)
        {
            RoomCameraZone current = zones[activeZoneIndex];
            if (current.hasVerticalSplit)
            {
                if (!activeZoneUsingLower && pos.y < current.switchDownY)
                {
                    ActivateZone(activeZoneIndex, true, snapImmediately: false);
                }
                else if (activeZoneUsingLower && pos.y > current.switchUpY)
                {
                    ActivateZone(activeZoneIndex, false, snapImmediately: false);
                }
            }
        }

        if (globalLight != null)
        {
            globalLight.intensity = Mathf.MoveTowards(
                globalLight.intensity,
                targetLightIntensity,
                lightBlendSpeed * Time.deltaTime);
        }
    }

    public void SnapToTargetRoom()
    {
        if (target == null || zones.Count == 0) return;

        Vector2 pos = target.position;
        int idx = FindContainingZone(pos);
        if (idx < 0) idx = FindNearestZone(pos);
        if (idx < 0) return;

        bool useLower = zones[idx].hasVerticalSplit && pos.y < zones[idx].switchDownY;
        ActivateZone(idx, useLower, snapImmediately: true);
    }

    private int ResolveZoneIndex(Vector2 pos)
    {
        if (activeZoneIndex >= 0 && activeZoneIndex < zones.Count)
        {
            // Keep current room while still inside its zoneRect (plus hysteresis unless deeply inside another room)
            Rect currentRect = zones[activeZoneIndex].zoneRect;
            if (currentRect.Contains(pos))
            {
                return activeZoneIndex;
            }

            // Player stepped outside currentRect: require leaving by hysteresis margin before switching
            Rect expanded = ExpandRect(currentRect, roomHysteresis);
            int containing = FindContainingZone(pos);
            if (containing >= 0 && containing != activeZoneIndex)
            {
                if (!expanded.Contains(pos))
                {
                    return containing;
                }

                // Also switch immediately if player entered deeper than hysteresis into the neighboring zone
                Rect innerTarget = ShrinkRect(zones[containing].zoneRect, roomHysteresis);
                if (innerTarget.width > 0f && innerTarget.height > 0f && innerTarget.Contains(pos))
                {
                    return containing;
                }
            }

            return activeZoneIndex;
        }

        int found = FindContainingZone(pos);
        return found >= 0 ? found : FindNearestZone(pos);
    }

    private int FindContainingZone(Vector2 pos)
    {
        for (int i = 0; i < zones.Count; i++)
        {
            if (zones[i].zoneRect.Contains(pos))
            {
                return i;
            }
        }
        return -1;
    }

    private int FindNearestZone(Vector2 pos)
    {
        int bestIndex = -1;
        float bestDistSq = float.MaxValue;

        for (int i = 0; i < zones.Count; i++)
        {
            Rect r = zones[i].zoneRect;
            float cx = Mathf.Clamp(pos.x, r.xMin, r.xMax);
            float cy = Mathf.Clamp(pos.y, r.yMin, r.yMax);
            float dx = pos.x - cx;
            float dy = pos.y - cy;
            float dSq = dx * dx + dy * dy;
            if (dSq < bestDistSq)
            {
                bestDistSq = dSq;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private void ActivateZone(int zoneIndex, bool useLower, bool snapImmediately)
    {
        activeZoneIndex = zoneIndex;
        activeZoneUsingLower = useLower;

        RoomCameraZone zone = zones[zoneIndex];
        CinemachineCamera chosen = (zone.hasVerticalSplit && useLower && zone.lowerCamera != null)
            ? zone.lowerCamera
            : zone.primaryCamera;

        activeCamera = chosen;
        targetLightIntensity = zone.globalLightIntensity;

        for (int i = 0; i < zones.Count; i++)
        {
            SetCameraPriority(zones[i].primaryCamera, zones[i].primaryCamera == chosen ? activePriority : inactivePriority);
            if (zones[i].lowerCamera != null)
            {
                SetCameraPriority(zones[i].lowerCamera, zones[i].lowerCamera == chosen ? activePriority : inactivePriority);
            }
        }

        if (snapImmediately)
        {
            if (chosen != null)
            {
                chosen.PreviousStateIsValid = false;
            }

            if (globalLight != null)
            {
                globalLight.intensity = targetLightIntensity;
            }
        }

        UpdateBackgroundTheme(zone.backgroundTheme, snapImmediately);
    }

    private void UpdateBackgroundTheme(RoomBackgroundTheme nextTheme, bool snapImmediately)
    {
        if (nextTheme == null) return;

        Transform camTransform = Camera.main != null ? Camera.main.transform : null;

        if (snapImmediately)
        {
            for (int i = 0; i < zones.Count; i++)
            {
                RoomBackgroundTheme t = zones[i].backgroundTheme;
                if (t != null && t != nextTheme)
                {
                    t.SetImmediate(false, camTransform);
                }
            }

            nextTheme.SetImmediate(true, camTransform);
            activeBackgroundTheme = nextTheme;
            return;
        }

        if (nextTheme == activeBackgroundTheme) return;

        if (activeBackgroundTheme != null)
        {
            activeBackgroundTheme.FadeOut(backgroundFadeDuration, holdOpaqueBaseUnderIncoming: true);
        }

        // Fade out any other lingering themes just in case of rapid room hopping
        for (int i = 0; i < zones.Count; i++)
        {
            RoomBackgroundTheme t = zones[i].backgroundTheme;
            if (t != null && t != nextTheme && t != activeBackgroundTheme && t.gameObject.activeSelf)
            {
                t.FadeOut(backgroundFadeDuration, holdOpaqueBaseUnderIncoming: false);
            }
        }

        nextTheme.FadeIn(backgroundFadeDuration, camTransform, renderAboveOutgoing: true);
        activeBackgroundTheme = nextTheme;
    }

    private void BindTargetToAllCameras(Transform trackingTarget)
    {
        for (int i = 0; i < zones.Count; i++)
        {
            if (zones[i].primaryCamera != null)
                zones[i].primaryCamera.Target.TrackingTarget = trackingTarget;

            if (zones[i].lowerCamera != null)
                zones[i].lowerCamera.Target.TrackingTarget = trackingTarget;
        }
    }

    private static void SetCameraPriority(CinemachineCamera cam, int priority)
    {
        if (cam == null) return;
        cam.Priority.Enabled = true;
        cam.Priority.Value = priority;
    }

    private static Rect ExpandRect(Rect r, float margin)
    {
        return new Rect(r.x - margin, r.y - margin, r.width + margin * 2f, r.height + margin * 2f);
    }

    private static Rect ShrinkRect(Rect r, float margin)
    {
        return new Rect(r.x + margin, r.y + margin, r.width - margin * 2f, r.height - margin * 2f);
    }

    public void Configure(Transform targetTransform, Light2D sceneGlobalLight, List<RoomCameraZone> configuredZones)
    {
        target = targetTransform;
        globalLight = sceneGlobalLight;
        zones = configuredZones ?? new List<RoomCameraZone>();
    }

    private void OnDrawGizmosSelected()
    {
        if (zones == null) return;

        foreach (RoomCameraZone zone in zones)
        {
            Rect r = zone.zoneRect;
            Vector3 center = new Vector3(r.center.x, r.center.y, 0f);
            Vector3 size = new Vector3(r.width, r.height, 0.1f);

            Gizmos.color = zone.gizmoColor;
            Gizmos.DrawCube(center, size);

            Gizmos.color = new Color(zone.gizmoColor.r, zone.gizmoColor.g, zone.gizmoColor.b, 0.95f);
            Gizmos.DrawWireCube(center, size);

            if (zone.hasVerticalSplit)
            {
                Gizmos.color = new Color(1f, 0.45f, 0.2f, 0.9f);
                Gizmos.DrawLine(new Vector3(r.xMin, zone.switchDownY, 0f), new Vector3(r.xMax, zone.switchDownY, 0f));
                Gizmos.color = new Color(0.2f, 0.95f, 1f, 0.9f);
                Gizmos.DrawLine(new Vector3(r.xMin, zone.switchUpY, 0f), new Vector3(r.xMax, zone.switchUpY, 0f));
            }
        }
    }
}
