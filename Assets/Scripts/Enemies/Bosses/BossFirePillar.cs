using System.Collections;
using UnityEngine;

/// <summary>
/// Cột lửa dựng lên từ mặt đất trong Phase 2 của Boss Đức ông quý tộc.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class BossFirePillar : MonoBehaviour
{
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private int damage = 2;
    private float warningDuration = 0.5f;
    private float activeDuration = 0.65f;
    private bool hasDamagedPlayer = false;

    public void Initialize(Sprite pillarSprite, int dmg = 2, float warnTime = 0.5f, float activeTime = 0.65f)
    {
        damage = dmg;
        warningDuration = warnTime;
        activeDuration = activeTime;

        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        if (sr != null)
        {
            if (pillarSprite != null) sr.sprite = pillarSprite;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 11;
        }

        if (col != null)
        {
            col.isTrigger = true;
            col.size = new Vector2(1.45f, 5.2f);
            col.offset = new Vector2(0f, 2.6f);
            col.enabled = false;
        }

        StartCoroutine(PillarRoutine());
    }

    private IEnumerator PillarRoutine()
    {
        // Telegraph warning on ground
        transform.localScale = new Vector3(1.1f, 0.12f, 1f);
        float t = 0f;
        while (t < warningDuration)
        {
            t += Time.deltaTime;
            float pulse = Mathf.PingPong(t * 10f, 1f);
            if (sr != null)
                sr.color = Color.Lerp(new Color(1f, 0.5f, 0.1f, 0.45f), new Color(1f, 0.25f, 0.1f, 0.9f), pulse);
            yield return null;
        }

        // Erupt upward
        if (sr != null) sr.color = Color.white;
        if (col != null) col.enabled = true;

        float riseTime = 0.12f;
        t = 0f;
        while (t < riseTime)
        {
            t += Time.deltaTime;
            float s = Mathf.Lerp(0.15f, 1.85f, t / riseTime);
            transform.localScale = new Vector3(1.55f, s, 1f);
            yield return null;
        }
        transform.localScale = new Vector3(1.55f, 1.85f, 1f);

        yield return new WaitForSeconds(activeDuration);

        if (col != null) col.enabled = false;
        float fadeTime = 0.18f;
        t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            if (sr != null)
                sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, t / fadeTime));
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (hasDamagedPlayer || !other.CompareTag("Player")) return;

        var playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && playerHealth.IsInvulnerable) return;

        var hp = other.GetComponent<HealthSystem>();
        if (hp != null && !hp.IsDead)
        {
            hasDamagedPlayer = true;
            if (hp.TakeDamage(damage, transform.position))
            {
                var knock = other.GetComponent<KnockbackSystem>();
                if (knock != null)
                    knock.ApplyKnockback(transform.position, 7.5f);
            }
        }
    }
}
