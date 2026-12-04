using System.Collections;
using UnityEngine;

/// <summary>
/// Vùng ngưng đọng thời gian và bộc phát ma thuật do Baron Von Tempo tạo ra.
/// Có telegraph cảnh báo đỏ 1 giây trước khi nổ.
/// </summary>
public class TemporalStasisZone : MonoBehaviour
{
    [SerializeField] private float warningDuration = 1.0f;
    [SerializeField] private float blastRadius = 3.5f;
    [SerializeField] private int blastDamage = 40;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(TelegraphAndExplodeRoutine());
    }

    private IEnumerator TelegraphAndExplodeRoutine()
    {
        // 1. Telegraph Warning (chớp màu vàng/đỏ)
        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.PingPong(elapsed * 6f, 1f);
            if (sr != null) sr.color = Color.Lerp(new Color(1f, 0.8f, 0.2f, 0.4f), new Color(1f, 0.2f, 0.2f, 0.8f), pulse);
            yield return null;
        }

        // 2. Detonation
        if (sr != null) sr.color = new Color(1f, 0.9f, 0.5f, 1f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                var hp = hit.GetComponent<HealthSystem>();
                if (hp != null) hp.TakeDamage(blastDamage, transform.position);

                var knock = hit.GetComponent<KnockbackSystem>();
                if (knock != null) knock.ApplyKnockback(transform.position, 8f);
            }
        }

        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, blastRadius);
    }
}
