using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Items : MonoBehaviour
{
    [Header("1. Thiết lập Tương tác")]
    [SerializeField] private string itemID = "PentagonGear_Level104";
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject promptUI;

    [Header("2. Animation & Hiệu ứng nhấp nhô")]
    [SerializeField] private Animator anim;
    [Tooltip("Nếu bộ animation có sẵn clip khi nhặt (Trigger 'Collect'), bật ô này và gắn Event OnCollectAnimationFinished ở frame cuối")]
    [SerializeField] private bool waitForCollectAnim = false;
    [SerializeField] private bool enableFloatAnimation = true;
    [SerializeField] private float floatAmplitude = 0.08f;
    [SerializeField] private float floatFrequency = 2.5f;

    [Header("3. Phần thưởng & Sự kiện khi nhận")]
    [SerializeField] private float swordEnergyBonus = 0.10f;
    [SerializeField] private GameObject pickupVfxPrefab;
    [SerializeField] private UnityEvent onItemCollected;

    private Vector3 startPosition;
    private bool isPlayerInRange = false;
    private bool isCollected = false;
    private GameObject currentPlayer;

    private void Start()
    {
        startPosition = transform.position;
        if (anim == null) anim = GetComponent<Animator>();

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (isCollected) return;

        if (enableFloatAnimation)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }

        if (isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            CollectItem();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            currentPlayer = other.gameObject;
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            currentPlayer = null;
            if (promptUI != null) promptUI.SetActive(false);
        }
    }

    private void CollectItem()
    {
        isCollected = true;
        if (promptUI != null) promptUI.SetActive(false);

        if (currentPlayer != null)
        {
            currentPlayer.SendMessage("AddSwordEnergyMultiplier", swordEnergyBonus, SendMessageOptions.DontRequireReceiver);
            currentPlayer.SendMessage("CollectRelic", itemID, SendMessageOptions.DontRequireReceiver);
        }

        onItemCollected?.Invoke();

        if (pickupVfxPrefab != null)
        {
            Instantiate(pickupVfxPrefab, transform.position, Quaternion.identity);
        }

        if (waitForCollectAnim && anim != null)
        {
            anim.SetTrigger("Collect");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Gắn Animation Event vào frame cuối của clip Collect (nếu bật waitForCollectAnim)
    public void OnCollectAnimationFinished()
    {
        Destroy(gameObject);
    }
}