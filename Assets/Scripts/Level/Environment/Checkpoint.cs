using UnityEngine;

/// <summary>
/// Checkpoint kích hoạt khi Player đi qua.
/// Khi chết, Player có thể hồi sinh tại Checkpoint gần nhất.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    public static Checkpoint ActiveCheckpoint { get; private set; }

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer lampLight;
    [SerializeField] private Color activeColor = new Color(1f, 0.9f, 0.4f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    private bool isActivated = false;

    private void Start()
    {
        if (lampLight != null) lampLight.color = inactiveColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }

    public void ActivateCheckpoint()
    {
        if (ActiveCheckpoint != null && ActiveCheckpoint != this)
        {
            ActiveCheckpoint.Deactivate();
        }

        isActivated = true;
        ActiveCheckpoint = this;

        if (lampLight != null) lampLight.color = activeColor;
        Debug.Log($"Checkpoint '{gameObject.name}' Activated at position {transform.position}");
    }

    public void Deactivate()
    {
        isActivated = false;
        if (lampLight != null) lampLight.color = inactiveColor;
    }

    public Vector3 SpawnPosition => transform.position + Vector3.up * 0.5f;
}
