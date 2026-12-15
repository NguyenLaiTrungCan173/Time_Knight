using UnityEngine;

public class BossAnimTester : MonoBehaviour
{
    private Animator anim;

    void Awake() => anim = GetComponent<Animator>();

    void Update()
    {
        // Phím 1: Bật/tắt trạng thái di chuyển (Move <-> Idle)
        if (Input.GetKeyDown(KeyCode.Alpha1))
            anim.SetBool("IsMoving", !anim.GetBool("IsMoving"));

        // Phím 2: Đánh cận chiến (Melee Attack)
        if (Input.GetKeyDown(KeyCode.Alpha2))
            anim.SetTrigger("Attack");

        // Phím 3: Phun khí đen tầm xa (Range Attack)
        if (Input.GetKeyDown(KeyCode.Alpha3))
            anim.SetTrigger("RangeAttack");

        // Phím 4: Trúng chiêu (Hurt)
        if (Input.GetKeyDown(KeyCode.Alpha4))
            anim.SetTrigger("Hurt");

        // Phím 5: Chết (Die)
        if (Input.GetKeyDown(KeyCode.Alpha5))
            anim.SetTrigger("Die");
    }
}
