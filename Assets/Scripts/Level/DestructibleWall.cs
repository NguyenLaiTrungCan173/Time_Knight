using System.Collections;
using UnityEngine;

/// <summary>
/// Destructible barrier/wall (supports optional one-way Metroidvania shortcuts).
/// Can be broken by attacking from the allowed side (J / Left Click).
/// Persists broken state in SlumWorldState across transitions.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DestructibleWall : MonoBehaviour
{
    public enum BreakableSide
    {
        Any,
        LeftOnly,
        RightOnly
    }

    [Header("Durability & Direction")]
    [SerializeField] private int hitPoints = 3;
    [SerializeField] private BreakableSide breakableFrom = BreakableSide.Any;

    [Header("Visual Feedback")]
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.78f, 0.42f, 1f);
    [SerializeField] private Color blockedFlashColor = new Color(0.55f, 0.68f, 0.85f, 1f);
    [SerializeField] private bool spawnDebrisOnBreak = true;

    [Header("Optional HUD Notification on Break")]
    [SerializeField] private string brokenToastTitle = "";
    [SerializeField] private string brokenToastBody = "";

    private SpriteRenderer[] renderers;
    private Color[] baseColors;
    private Collider2D wallCollider;
    private Vector3 restLocalPos;
    private Coroutine activeShakeCoroutine;
    private int currentHp;
    private bool isBroken;

    public bool IsBroken => isBroken;
    public int CurrentHp => currentHp;
    public BreakableSide AllowedSide => breakableFrom;

    private void Awake()
    {
        currentHp = hitPoints;
        restLocalPos = transform.localPosition;
        wallCollider = GetComponent<Collider2D>();
        CacheRenderers();

        if (SlumWorldState.IsWallBroken(GetUniqueId()))
        {
            isBroken = true;
            if (wallCollider != null) wallCollider.enabled = false;
            gameObject.SetActive(false);
        }
    }

    private void CacheRenderers()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i] != null ? renderers[i].color : Color.white;
        }
    }

    private string GetUniqueId()
    {
        return $"{gameObject.scene.name}/{gameObject.name}";
    }

    public bool CanBeDamagedFrom(Vector2 attackerPosition)
    {
        if (breakableFrom == BreakableSide.Any) return true;

        float centerX = wallCollider != null ? wallCollider.bounds.center.x : transform.position.x;
        if (breakableFrom == BreakableSide.RightOnly)
        {
            return attackerPosition.x > centerX;
        }
        if (breakableFrom == BreakableSide.LeftOnly)
        {
            return attackerPosition.x < centerX;
        }
        return true;
    }

    public void TakeHit(int damage = 1)
    {
        if (isBroken) return;
        if (breakableFrom != BreakableSide.Any)
        {
            // Require explicit attacker position for directional walls
            TriggerFeedback(blockedFlashColor, 0.04f, 0f);
            return;
        }
        ApplyDamage(damage, 1f);
    }

    public bool TakeHit(int damage, Vector2 attackerPosition)
    {
        if (isBroken) return false;

        float centerX = wallCollider != null ? wallCollider.bounds.center.x : transform.position.x;
        float pushDir = attackerPosition.x <= centerX ? 1f : -1f;

        if (!CanBeDamagedFrom(attackerPosition))
        {
            TriggerFeedback(blockedFlashColor, 0.05f, pushDir);
            return false;
        }

        ApplyDamage(damage, pushDir);
        return true;
    }

    private void ApplyDamage(int damage, float pushDir)
    {
        currentHp -= Mathf.Max(1, damage);
        if (currentHp <= 0)
        {
            BreakWall(pushDir);
        }
        else
        {
            TriggerFeedback(hitFlashColor, 0.16f, pushDir);
        }
    }

    private void TriggerFeedback(Color flashColor, float shakeAmount, float pushDir)
    {
        if (!gameObject.activeInHierarchy) return;
        if (activeShakeCoroutine != null)
        {
            StopCoroutine(activeShakeCoroutine);
            RestoreVisuals();
        }
        activeShakeCoroutine = StartCoroutine(FlashRoutine(flashColor, shakeAmount, pushDir));
    }

    private IEnumerator FlashRoutine(Color flashColor, float shakeAmount, float pushDir)
    {
        if (renderers == null || renderers.Length == 0) CacheRenderers();

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].color = flashColor;
            }
        }

        float dir = Mathf.Approximately(pushDir, 0f) ? 1f : Mathf.Sign(pushDir);
        transform.localPosition = restLocalPos + new Vector3(dir * shakeAmount, 0f, 0f);
        yield return new WaitForSeconds(0.06f);
        transform.localPosition = restLocalPos - new Vector3(dir * shakeAmount * 0.45f, 0f, 0f);
        yield return new WaitForSeconds(0.05f);

        RestoreVisuals();
        activeShakeCoroutine = null;
    }

    private void RestoreVisuals()
    {
        transform.localPosition = restLocalPos;
        if (renderers == null || baseColors == null) return;

        // Slightly darken intact wall as it takes damage to show wear
        float hpRatio = hitPoints > 0 ? Mathf.Clamp01((float)currentHp / hitPoints) : 1f;
        float wearMul = Mathf.Lerp(0.72f, 1f, hpRatio);

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && i < baseColors.Length)
            {
                Color c = baseColors[i];
                renderers[i].color = new Color(c.r * wearMul, c.g * wearMul, c.b * wearMul, c.a);
            }
        }
    }

    private void BreakWall(float pushDir)
    {
        isBroken = true;
        SFXManager.Play("sfx_wall_break", 0.90f, 0.05f);
        SlumWorldState.MarkWallBroken(GetUniqueId());

        if (spawnDebrisOnBreak)
        {
            SpawnBreakDebris(pushDir);
        }

        if (!string.IsNullOrEmpty(brokenToastTitle) && GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(brokenToastTitle, brokenToastBody);
        }

        if (wallCollider != null) wallCollider.enabled = false;
        gameObject.SetActive(false);
    }

    private void SpawnBreakDebris(float pushDir)
    {
        if (renderers == null || renderers.Length == 0) return;

        Sprite sampleSprite = null;
        string sortLayer = "Object";
        int sortOrder = 5;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].sprite != null)
            {
                sampleSprite = renderers[i].sprite;
                sortLayer = renderers[i].sortingLayerName;
                sortOrder = renderers[i].sortingOrder + 1;
                break;
            }
        }
        if (sampleSprite == null) return;

        Bounds b = wallCollider != null ? wallCollider.bounds : new Bounds(transform.position, new Vector3(2f, 6f, 0f));
        float dir = Mathf.Approximately(pushDir, 0f) ? -1f : Mathf.Sign(pushDir);

        for (int i = 0; i < 8; i++)
        {
            GameObject chunk = new GameObject("WallDebris");
            chunk.transform.position = new Vector3(
                Random.Range(b.min.x, b.max.x),
                Random.Range(b.min.y + 0.5f, b.max.y - 0.5f),
                0f);
            float scale = Random.Range(0.28f, 0.52f);
            chunk.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = chunk.AddComponent<SpriteRenderer>();
            sr.sprite = sampleSprite;
            sr.sortingLayerName = sortLayer;
            sr.sortingOrder = sortOrder;
            sr.color = new Color(0.85f, 0.72f, 0.58f, 0.95f);

            Rigidbody2D rb = chunk.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3.2f;
            rb.linearVelocity = new Vector2(
                dir * Random.Range(5f, 11f) + Random.Range(-1.5f, 1.5f),
                Random.Range(3f, 9f));
            rb.angularVelocity = Random.Range(-360f, 360f);

            Destroy(chunk, 0.9f);
        }
    }

    public void Configure(int hp, BreakableSide side = BreakableSide.Any, string toastTitle = "", string toastBody = "")
    {
        hitPoints = Mathf.Max(1, hp);
        currentHp = hitPoints;
        breakableFrom = side;
        brokenToastTitle = toastTitle;
        brokenToastBody = toastBody;
    }
}
