using UnityEngine;

/// <summary>
/// Pendulum swinging chain hazard for the Key 2 Scrap Loft corridor.
/// </summary>
public class SwingingHazard : MonoBehaviour
{
    [SerializeField] private float maxAngle = 36f;
    [SerializeField] private float cyclePeriod = 2.4f;
    [SerializeField] private float phaseOffset;

    private void Update()
    {
        float omega = (2f * Mathf.PI) / Mathf.Max(0.2f, cyclePeriod);
        float angle = Mathf.Sin(Time.time * omega + phaseOffset) * maxAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void Configure(float angle, float period, float phase)
    {
        maxAngle = angle;
        cyclePeriod = period;
        phaseOffset = phase;
    }
}
