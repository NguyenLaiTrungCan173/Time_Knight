using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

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
        if (SlumWorldState.IsCollected(itemID))
        {
            Destroy(gameObject);
            return;
        }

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

        if (isPlayerInRange && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            CollectItem();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerController>() != null)
        {
            isPlayerInRange = true;
            currentPlayer = other.gameObject;
            if (promptUI != null) promptUI.SetActive(true);
            if (GameplayHUDController.Instance != null)
                GameplayHUDController.Instance.ShowInteractPrompt("F", "Nhặt Mảnh Bánh Răng Ngũ Giác");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerController>() != null)
        {
            isPlayerInRange = false;
            currentPlayer = null;
            if (promptUI != null) promptUI.SetActive(false);
            if (GameplayHUDController.Instance != null)
                GameplayHUDController.Instance.HideInteractPrompt();
        }
    }

    private void CollectItem()
    {
        isCollected = true;
        if (promptUI != null) promptUI.SetActive(false);
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.HideInteractPrompt();

        SlumWorldState.MarkCollected(itemID);
        SlumWorldState.AddInventoryItem(
            itemID,
            "Mảnh Bánh Răng Ngũ Giác",
            "Cổ vật ẩn trong Tháp Ống Khói Nhà Máy. Tăng vĩnh viễn +10% tốc độ tích năng lượng Đồng Hồ trên mỗi nhát chém.",
            SlumWorldState.InventoryCategory.Material,
            1,
            "silver_cog");
        SaveSystem.SaveSlot(SlumWorldState.ActiveSaveSlot);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                "MẢNH BÁNH RĂNG NGŨ GIÁC",
                "Tăng vĩnh viễn +10% tốc độ tích năng lượng kiếm!");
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