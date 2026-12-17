using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cần gạt gọi / điều khiển thang máy đặt ở các sảnh chờ:
/// - Nếu thang máy đang ở tầng khác -> gọi thang máy về tầng này.
/// - Nếu đang ở Tầng 1 và thang máy đang đậu ngay tại Tầng 1 -> đẩy thang máy lên Tầng 2 để mở lộ lỗ hố xuống Cống Ngầm!
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class ElevatorCallSwitch : MonoBehaviour
{
    [SerializeField] private ElevatorController elevator;
    [SerializeField] private int switchFloor = 1;

    private bool playerInRange;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
        if (elevator == null) elevator = FindAnyObjectByType<ElevatorController>();
    }

    private void Update()
    {
        if (!playerInRange || Keyboard.current == null || Time.timeScale <= 0f) return;
        if (elevator == null) elevator = FindAnyObjectByType<ElevatorController>();
        if (elevator == null) return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (switchFloor == 1 && elevator.CurrentFloor == 1 && !elevator.IsMoving)
            {
                // Đẩy cabin lên Tầng 2 để mở lộ lỗ hầm xuống Khu Cống Ngầm ngay dưới trục thang máy
                elevator.MoveToFloor(2);
            }
            else
            {
                elevator.MoveToFloor(switchFloor);
            }

            if (sr != null) sr.flipX = !sr.flipX;
        }
    }

    private void ShowPrompt()
    {
        if (GameplayHUDController.Instance == null || elevator == null) return;

        string msg;
        if (switchFloor == 1 && elevator.CurrentFloor == 1)
        {
            msg = "Đẩy thang máy lên Tầng 2 (Mở lỗ xuống Cống Ngầm)";
        }
        else if (elevator.CurrentFloor != switchFloor)
        {
            msg = $"Gọi thang máy về Tầng {switchFloor}";
        }
        else
        {
            msg = $"Thang máy đang ở Tầng {switchFloor}";
        }
        GameplayHUDController.Instance.ShowInteractPrompt("F", msg);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInRange = true;
        ShowPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;
        playerInRange = false;
        if (GameplayHUDController.Instance != null)
            GameplayHUDController.Instance.HideInteractPrompt();
    }

    public void Configure(ElevatorController controller, int floor)
    {
        elevator = controller;
        switchFloor = Mathf.Clamp(floor, 1, 3);
    }
}
