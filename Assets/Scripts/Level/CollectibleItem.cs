using UnityEngine;

/// <summary>
/// Collectible item for Key 1 (Rusted Gear), Key 2 (Brass Boiler), or Silver Cog.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CollectibleItem : MonoBehaviour
{
    public enum ItemType
    {
        Key1_RustedGear,
        Key2_BrassBoiler,
        SilverCog
    }

    [SerializeField] private ItemType itemType = ItemType.Key1_RustedGear;
    [SerializeField] private float bobAmplitude = 0.28f;
    [SerializeField] private float bobSpeed = 2.4f;

    private Vector3 startPos;
    private bool collected;

    private string GetUniqueId()
    {
        return $"{gameObject.scene.name}/{gameObject.name}";
    }

    private void Start()
    {
        startPos = transform.localPosition;
        if (SlumWorldState.IsCollected(GetUniqueId()))
        {
            collected = true;
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (collected) return;
        float offsetY = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.localPosition = startPos + new Vector3(0f, offsetY, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        SlumPlayerHelper helper = other.GetComponent<SlumPlayerHelper>();
        if (helper == null && other.GetComponent<PlayerController>() != null)
        {
            helper = other.gameObject.AddComponent<SlumPlayerHelper>();
        }

        if (helper == null) return;

        collected = true;
        helper.CollectItem(itemType, GetUniqueId());
        Debug.Log($"[Slums] Collected {itemType}!");
        gameObject.SetActive(false);
    }

    public void Configure(ItemType type)
    {
        itemType = type;
    }
}
