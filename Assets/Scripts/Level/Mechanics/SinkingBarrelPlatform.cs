using System.Collections;
using UnityEngine;

/// <summary>Thùng phuy nổi trên hồ axit Cống Ngầm: lún dần sau 1.5s khi đứng lên, tự hồi lại sau 3s.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public class SinkingBarrelPlatform : MonoBehaviour
{
    [SerializeField] private float sinkDelay = 1.5f;
    [SerializeField] private float sinkDepth = 2.6f;
    [SerializeField] private float respawnDelay = 3.0f;

    private Vector3 startPos;
    private bool isSinking;
    private Collider2D col;
    private SpriteRenderer sr;

    private void Awake()
    {
        startPos = transform.position;
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isSinking) return;
        if (collision.collider.CompareTag("Player") || collision.collider.GetComponent<PlayerController>() != null)
        {
            StartCoroutine(SinkRoutine());
        }
    }

    private IEnumerator SinkRoutine()
    {
        isSinking = true;
        float t = 0f;
        while (t < sinkDelay)
        {
            t += Time.deltaTime;
            float shake = Mathf.Sin(t * 28f) * 0.06f;
            transform.position = startPos + new Vector3(shake, -Mathf.Lerp(0f, sinkDepth * 0.35f, t / sinkDelay), 0f);
            yield return null;
        }

        if (col != null) col.enabled = false;
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 0.25f);
        transform.position = startPos + Vector3.down * sinkDepth;

        yield return new WaitForSeconds(respawnDelay);

        transform.position = startPos;
        if (col != null) col.enabled = true;
        if (sr != null) sr.color = Color.white;
        isSinking = false;
    }
}
