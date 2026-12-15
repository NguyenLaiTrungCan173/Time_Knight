using UnityEngine;

public class ConveyorSlab : MonoBehaviour
{
    private float moveSpeed;
    private float targetEndX;
    private bool isInitialized = false;

    public void Init(float speed, float endX)
    {
        moveSpeed = speed;
        targetEndX = endX;
        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized) return;

        // Tấm sắt trôi ngang từ phải sang trái dọc theo mặt băng chuyền
        float step = moveSpeed * Time.deltaTime;
        float newX = Mathf.MoveTowards(transform.position.x, targetEndX, step);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // Tới mép trái băng chuyền -> tấm sắt cuộn biến mất, thả Player rơi xuống vực nếu chưa nhảy
        if (Mathf.Abs(transform.position.x - targetEndX) <= 0.02f)
        {
            DetachAndDropPlayers();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Chỉ cuốn Player theo khi Player đứng ở mặt trên của tấm sắt
        if (collision.contactCount > 0 && collision.GetContact(0).normal.y < -0.5f)
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && collision.transform.parent == transform)
        {
            collision.transform.SetParent(null);
        }
    }

    private void DetachAndDropPlayers()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Player"))
            {
                child.SetParent(null);

                // Giữ nhẹ quán tính bị cuốn sang trái để Player rớt mượt khỏi mép ray
                Rigidbody2D playerRb = child.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(-moveSpeed, playerRb.linearVelocity.y);
                }
            }
        }
    }
}