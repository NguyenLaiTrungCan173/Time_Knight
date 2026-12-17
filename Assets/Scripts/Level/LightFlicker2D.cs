using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Subtle flickering effect for slum incandescent bulbs, fire barrels, and neon signs.
/// </summary>
[RequireComponent(typeof(Light2D))]
public class LightFlicker2D : MonoBehaviour
{
    [SerializeField] private float minIntensity = 0.85f;
    [SerializeField] private float maxIntensity = 1.35f;
    [SerializeField] private float flickerSpeed = 6f;
    [SerializeField] private float occasionalDipChance = 0.02f;

    private Light2D targetLight;
    private float noiseOffset;

    private void Awake()
    {
        targetLight = GetComponent<Light2D>();
        noiseOffset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        if (targetLight == null) return;

        float t = Time.time * flickerSpeed + noiseOffset;
        float n = Mathf.PerlinNoise(t, 0.5f);
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, n);

        if (occasionalDipChance > 0f && Random.value < occasionalDipChance * Time.deltaTime * 60f)
        {
            intensity *= 0.45f;
        }

        targetLight.intensity = intensity;
    }

    public void Configure(float min, float max, float speed, float dipChance = 0.02f)
    {
        minIntensity = min;
        maxIntensity = max;
        flickerSpeed = speed;
        occasionalDipChance = dipChance;
    }
}
