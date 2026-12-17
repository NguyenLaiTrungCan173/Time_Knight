
using System.Collections;
using UnityEngine;

public class FoundryGateController : MonoBehaviour
{
    [SerializeField] private Animator gateAnimator;
    [SerializeField] private Collider2D gateBlocker;
    [Tooltip("Bật cho Cửa Chính Tiền Sảnh (Level101): cửa thép đóng sập phía sau khi vừa bước từ Thang Máy vào Nhà Máy.")]
    [SerializeField] private bool slamShutOnStart = false;
    [SerializeField] private float slamShutDelay = 0.45f;
    [SerializeField] private bool keepPassableWhenClosed = true;

    private bool isOpened = false;

    private void Start()
    {
        if (gateAnimator == null) gateAnimator = GetComponent<Animator>();

        if (slamShutOnStart)
        {
            if (keepPassableWhenClosed && gateBlocker != null)
            {
                gateBlocker.enabled = false;
            }
            StartCoroutine(SlamShutRoutine());
        }
    }

    private IEnumerator SlamShutRoutine()
    {
        if (gateAnimator != null && HasTrigger("Open"))
        {
            gateAnimator.SetTrigger("Open");
            isOpened = true;
        }

        yield return new WaitForSeconds(slamShutDelay);

        CloseGate();

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification(
                "NHÀ MÁY CÔNG NGHIỆP",
                "Cánh cửa thép phía sau đóng sập lại. Hãy tiến về phía trước!");
        }
    }

    public void OpenGate()
    {
        if (isOpened) return;

        isOpened = true;

        if (gateBlocker != null)
            gateBlocker.enabled = false;

        if (gateAnimator != null && HasTrigger("Open"))
        {
            gateAnimator.ResetTrigger("Close");
            gateAnimator.SetTrigger("Open");
        }
    }

    public void CloseGate()
    {
        isOpened = false;

        if (gateBlocker != null && !keepPassableWhenClosed)
            gateBlocker.enabled = true;

        if (gateAnimator != null && HasTrigger("Close"))
        {
            gateAnimator.ResetTrigger("Open");
            gateAnimator.SetTrigger("Close");
        }
    }

    private bool HasTrigger(string triggerName)
    {
        if (gateAnimator == null || gateAnimator.runtimeAnimatorController == null) return false;
        foreach (AnimatorControllerParameter p in gateAnimator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == triggerName)
                return true;
        }
        return false;
    }
}
