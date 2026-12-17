using UnityEngine;
using UnityEngine.InputSystem;

public class BossAnimTester : MonoBehaviour
{
    private Animator anim;

    void Awake() => anim = GetComponent<Animator>();

    void Update()
    {
        if (Keyboard.current == null || anim == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            anim.SetBool("IsMoving", !anim.GetBool("IsMoving"));
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            anim.SetTrigger("Attack");
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            anim.SetTrigger("RangeAttack");
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            anim.SetTrigger("Hurt");
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            anim.SetTrigger("Die");
    }
}
