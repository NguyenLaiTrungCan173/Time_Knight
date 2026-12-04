using UnityEngine;

/// <summary>
/// Hệ thống Time Fragments (mảnh thời gian) – tiền tệ của game.
/// Singleton dùng DontDestroyOnLoad để persist qua scene.
/// </summary>
public class TimeFragmentSystem : MonoBehaviour
{
    public static TimeFragmentSystem Instance { get; private set; }

    [Header("Current Fragments")]
    [SerializeField] private int fragments = 0;

    public int Fragments => fragments;

    // Events
    public event System.Action<int> OnFragmentsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddFragments(int amount)
    {
        fragments += amount;
        OnFragmentsChanged?.Invoke(fragments);
    }

    public bool SpendFragments(int amount)
    {
        if (fragments < amount) return false;
        fragments -= amount;
        OnFragmentsChanged?.Invoke(fragments);
        return true;
    }

    public void ResetFragments()
    {
        fragments = 0;
        OnFragmentsChanged?.Invoke(fragments);
    }
}
