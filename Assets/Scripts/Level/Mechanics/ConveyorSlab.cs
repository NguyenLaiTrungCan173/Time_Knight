using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ConveyorSlab : MonoBehaviour
{
    private float moveSpeed;
    private float targetEndX;
    private bool isInitialized = false;

    private Rigidbody2D rb;
    private PlayerController carryingPlayer;
    private float currentVelocityX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        // Bắt buộc đặt về layer Ground để PlayerController.CheckGround() nhận diện là mặt đất hợp lệ
        int groundLayer = LayerMask.NameToLayer("Ground ");
        if (groundLayer < 0) groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer >= 0 && gameObject.layer != groundLayer)
        {
            gameObject.layer = groundLayer;
        }
    }

    public void Init(float speed, float endX)
    {
        moveSpeed = Mathf.Abs(speed);
        targetEndX = endX;
        isInitialized = true;
    }

    private void FixedUpdate()
    {
        if (!isInitialized) return;

        float currentX = rb != null ? rb.position.x : transform.position.x;
        float currentY = rb != null ? rb.position.y : transform.position.y;
        float step = moveSpeed * Time.fixedDeltaTime;
        float newX = Mathf.MoveTowards(currentX, targetEndX, step);
        currentVelocityX = (newX - currentX) / Mathf.Max(0.0001f, Time.fixedDeltaTime);

        if (rb != null)
        {
            rb.MovePosition(new Vector2(newX, currentY));
        }
        else
        {
            transform.position = new Vector3(newX, currentY, transform.position.z);
        }

        if (carryingPlayer != null)
        {
            carryingPlayer.SetConveyorVelocity(this, currentVelocityX);
        }

        // Tới mép băng chuyền -> nhả Player mượt mà rồi hủy tấm sắt
        if (Mathf.Abs(newX - targetEndX) <= 0.02f)
        {
            ReleasePlayer(keepMomentum: true);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryAttachPlayer(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryAttachPlayer(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!IsPlayer(collision.collider, out PlayerController pc)) return;
        if (carryingPlayer == pc)
        {
            ReleasePlayer(keepMomentum: false);
        }
    }

    private void OnDisable()
    {
        ReleasePlayer(keepMomentum: false);
    }

    private void OnDestroy()
    {
        ReleasePlayer(keepMomentum: false);
    }

    private void TryAttachPlayer(Collision2D collision)
    {
        if (!IsPlayer(collision.collider, out PlayerController pc)) return;

        bool standingOnTop = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            // Normal hướng từ Player vào mặt trên tấm sắt (y < -0.5)
            if (collision.GetContact(i).normal.y < -0.5f)
            {
                standingOnTop = true;
                break;
            }
        }

        if (standingOnTop)
        {
            carryingPlayer = pc;
            carryingPlayer.SetConveyorVelocity(this, currentVelocityX);
        }
        else if (carryingPlayer == pc)
        {
            ReleasePlayer(keepMomentum: false);
        }
    }

    private void ReleasePlayer(bool keepMomentum)
    {
        if (carryingPlayer == null) return;

        PlayerController pc = carryingPlayer;
        carryingPlayer = null;
        pc.ClearConveyorVelocity(this);

        if (keepMomentum && pc.TryGetComponent<Rigidbody2D>(out var playerRb))
        {
            playerRb.linearVelocity = new Vector2(currentVelocityX, playerRb.linearVelocity.y);
        }
    }

    private static bool IsPlayer(Collider2D col, out PlayerController pc)
    {
        pc = col.GetComponent<PlayerController>() ?? col.GetComponentInParent<PlayerController>();
        return pc != null || col.CompareTag("Player");
    }
}