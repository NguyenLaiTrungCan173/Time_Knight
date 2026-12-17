using System.Collections;
using UnityEngine;

/// <summary>
/// Quái Elite: Quý tộc đồ tể (Butcher Noble Elite).
/// Máu: 700 HP | Sát thương: 2 tim | Thưởng: 120 mảnh thời gian.
/// Hành vi: Chém kiếm xuống mặt đất gây sóng xung kích tấn công người chơi.
/// Khi chết sẽ phát nổ, văng bánh răng ra các phía.
/// </summary>
public class ButcherNobleEliteAI : EnemyBase
{
    [Header("Shockwave Attack")]
    [SerializeField] private Sprite shockwaveSprite;
    [SerializeField] private float slamWindup = 0.28f;
    [SerializeField] private float shockwaveSpeed = 9f;
    [SerializeField] private float shockwaveRadius = 2.6f;

    [Header("Death Explosion & Flying Gears")]
    [SerializeField] private Sprite gearSprite;
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private int gearCount = 8;
    [SerializeField] private float gearLaunchSpeed = 9.5f;

    private Coroutine slamRoutine;

    public override void SetState(EnemyState newState)
    {
        if (newState != EnemyState.Attack && slamRoutine != null)
        {
            StopCoroutine(slamRoutine);
            slamRoutine = null;
        }
        base.SetState(newState);
    }

    protected override void ExecuteAttack()
    {
        stateTimer = slamWindup + 0.55f;
        if (slamRoutine != null) StopCoroutine(slamRoutine);
        slamRoutine = StartCoroutine(GroundSlamShockwaveRoutine());
    }

    private IEnumerator GroundSlamShockwaveRoutine()
    {
        yield return new WaitForSeconds(slamWindup);
        if (currentState != EnemyState.Attack) yield break;

        float dir = facingRight ? 1f : -1f;
        int damage = data != null ? data.attackDamage : 2;
        Vector2 origin = attackPoint != null
            ? (Vector2)attackPoint.position
            : (Vector2)transform.position + Vector2.right * (dir * 1.4f);

        // Melee slam hit
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, shockwaveRadius * 0.7f, playerLayer);
        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;
            var pHealth = hit.GetComponent<HealthSystem>();
            if (pHealth != null && !pHealth.IsDead && pHealth.TakeDamage(damage, origin))
            {
                var pKnock = hit.GetComponent<KnockbackSystem>();
                if (pKnock != null)
                    pKnock.ApplyKnockback(transform.position, 8f);
            }
            break;
        }

        // Spawn traveling ground shockwave
        SpawnShockwave(origin + Vector2.down * 0.65f, dir, damage);
    }

    private void SpawnShockwave(Vector2 spawnPos, float dir, int damage)
    {
        var go = new GameObject("Butcher_Shockwave");
        go.transform.position = spawnPos;
        var proj = go.AddComponent<EnemyProjectile>();
        proj.Initialize(
            shockwaveSprite,
            new Vector2(dir * shockwaveSpeed, 0f),
            damage,
            knockForce: 8f,
            gravityScale: 0f,
            spinDegPerSec: 0f,
            lifetime: 1.6f,
            colliderRadius: 0.65f,
            stopOnGround: false,
            tint: new Color(1f, 0.75f, 0.25f, 1f),
            scale: new Vector3(dir * 1.35f, 1.35f, 1f),
            caster: transform
        );
    }

    protected override void OnDeath()
    {
        int expDamage = data != null ? data.explosionDamage : 2;

        // 1. Death explosion AoE
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, playerLayer);
        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;
            var ph = hit.GetComponent<HealthSystem>();
            if (ph != null && !ph.IsDead && ph.TakeDamage(expDamage, transform.position))
            {
                var pk = hit.GetComponent<KnockbackSystem>();
                if (pk != null)
                    pk.ApplyKnockback(transform.position, 10f);
            }
            break;
        }

        // 2. Burst spinning gears radially in all directions
        for (int i = 0; i < gearCount; i++)
        {
            float angleDeg = Mathf.Lerp(20f, 160f, (float)i / Mathf.Max(1, gearCount - 1));
            if (i % 2 == 1) angleDeg += Random.Range(-8f, 8f);
            float rad = angleDeg * Mathf.Deg2Rad;
            Vector2 vel = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * gearLaunchSpeed;

            var gearObj = new GameObject($"ButcherGear_{i}");
            gearObj.transform.position = transform.position + Vector3.up * 0.4f;
            var gear = gearObj.AddComponent<EnemyProjectile>();
            gear.Initialize(
                gearSprite,
                vel,
                expDamage,
                knockForce: 7f,
                gravityScale: 2.2f,
                spinDegPerSec: (vel.x >= 0 ? -540f : 540f),
                lifetime: 2.2f,
                colliderRadius: 0.35f,
                stopOnGround: true,
                scale: new Vector3(0.95f, 0.95f, 1f)
            );
        }

        base.OnDeath();
    }
}
