using System.Collections;
using UnityEngine;

/// <summary>
/// Rotten wooden scaffolding that shakes and collapses after standing on it, then respawns.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CollapsiblePlatform : MonoBehaviour
{
    [SerializeField] private float collapseDelay = 1.5f;
    [SerializeField] private float respawnDelay = 3.0f;
    [SerializeField] private float shakeMagnitude = 0.12f;

    private Collider2D[] colliders;
    private SpriteRenderer[] renderers;
    private Vector3 originalPos;
    private bool isTriggered;

    private void Awake()
    {
        RefreshComponents();
    }

    public void Configure(float delay, float respawn, float shake)
    {
        collapseDelay = delay;
        respawnDelay = respawn;
        shakeMagnitude = shake;
        RefreshComponents();
    }

    private void RefreshComponents()
    {
        colliders = GetComponentsInChildren<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalPos = transform.localPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isTriggered) return;
        if (collision.collider.GetComponent<PlayerController>() == null && !collision.collider.CompareTag("Player"))
            return;

        // Trigger only when landing from above
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                StartCoroutine(CollapseRoutine());
                break;
            }
        }
    }

    private IEnumerator CollapseRoutine()
    {
        isTriggered = true;
        float elapsed = 0f;

        while (elapsed < collapseDelay)
        {
            elapsed += Time.deltaTime;
            float offsetX = Random.Range(-shakeMagnitude, shakeMagnitude);
            float offsetY = Random.Range(-shakeMagnitude * 0.5f, shakeMagnitude * 0.5f);
            transform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f);
            yield return null;
        }

        transform.localPosition = originalPos;
        SetActiveState(false);

        yield return new WaitForSeconds(respawnDelay);

        SetActiveState(true);
        isTriggered = false;
    }

    private void SetActiveState(bool state)
    {
        foreach (Collider2D col in colliders)
        {
            if (col != null) col.enabled = state;
        }

        foreach (SpriteRenderer sr in renderers)
        {
            if (sr != null) sr.enabled = state;
        }
    }
}
