using UnityEngine;

/// <summary>Giữ lại để tương thích ngược nếu scene cũ còn tham chiếu; thang máy hiện kích hoạt ngay không cần cầu dao.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public class ElevatorPowerSwitch : MonoBehaviour
{
    private void Start()
    {
        SlumWorldState.SetElevatorPowerRestored(true);
    }
}
