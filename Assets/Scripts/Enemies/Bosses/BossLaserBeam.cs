using System.Collections;
using UnityEngine;

/// <summary>
/// Tia laze vàng trong Phase 2 của Boss Đức ông quý tộc.
/// Có pha tích tụ (telegraph) rồi bắn ngang tầm nhìn về phía người chơi.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class BossLaserBeam : MonoBehaviour
{
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private int damage = 2;
    private float chargeDuration = 0.45f;
    private float activeDuration = 0.55f;
    private float beamLength = 15f;
    private Transform casterTransform;
    private bool hasDamagedPlayer = false;

    public void Initialize(Sprite laserSprite, float directionSign, int dmg = 2, float length = 15f, float chargeTime = 0.45f, float fireTime = 0.55f, Transform caster = null)
    {
        casterTransform = caster;
        damage = dmg;
        beamLength = length;
        chargeDuration = chargeTime;
        activeDuration = fireTime;

        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        if (sr != null)
        {
            if (laserSprite != null) sr.sprite = laserSprite;
            sr.sortingLayerName = "Object";
            sr.sortingOrder = 12;
        }

        // Anchor beam extending horizontally from origin in directionSign (+1 or -1)
        float dir = directionSign >= 0f ? 1f : -1f;
        transform.position += Vector3.right * (dir * beamLength * 0.5f);

        if (col != null)
        {
            col.isTrigger = true;
            col.size = new Vector2(2f, 0.75f); // scaled along X
            col.enabled = false;
        }

        StartCoroutine(BeamRoutine());
    }

    private IEnumerator BeamRoutine()
    {
        float scaleX = beamLength * 0.5f; // VFX_Laser is 64px @ 32ppu = 2 units wide
        transform.localScale = new Vector3(scaleX, 0.14f, 1f);

        // Charge telegraph
        float t = 0f;
        while (t < chargeDuration)
        {
            t += Time.deltaTime;
            float pulse = Mathf.PingPong(t * 12f, 1f);
            if (sr != null)
                sr.color = Color.Lerp(new Color(1f, 0.9f, 0.3f, 0.35f), new Color(1f, 0.6f, 0.1f, 0.85f), pulse);
            yield return null;
        }

        // Fire full beam
        transform.localScale = new Vector3(scaleX, 1.85f, 1f);
        if (sr != null) sr.color = Color.white;
        if (col != null) col.enabled = true;
        SFXManager.Play("sfx_boss_laser", 0.90f, 0.04f);

        yield return new WaitForSeconds(activeDuration);

        if (col != null) col.enabled = false;
        float fade = 0.15f;
        t = 0f;
        while (t < fade)
        {
            t += Time.deltaTime;
            if (sr != null)
                sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, t / fade));
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (hasDamagedPlayer || !other.CompareTag("Player")) return;

        var playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && playerHealth.IsInvulnerable) return;

        Vector2 sourcePos = casterTransform != null ? (Vector2)casterTransform.position : (Vector2)transform.position;
        var hp = other.GetComponent<HealthSystem>();
        if (hp != null && !hp.IsDead)
        {
            hasDamagedPlayer = true;
            if (hp.TakeDamage(damage, sourcePos))
            {
                var knock = other.GetComponent<KnockbackSystem>();
                if (knock != null)
                    knock.ApplyKnockback(sourcePos, 8f);
            }
        }
    }
}
