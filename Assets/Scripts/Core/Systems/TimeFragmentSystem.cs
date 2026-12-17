using UnityEngine;

/// <summary>
/// Cầu nối TimeFragmentSystem (nhánh D1Da) đồng bộ trực tiếp vào SlumWorldState.TimeShards.
/// </summary>
public class TimeFragmentSystem : MonoBehaviour
{
    public static TimeFragmentSystem Instance { get; private set; }

    public int Fragments => SlumWorldState.TimeShards;
    public event System.Action<int> OnFragmentsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddFragments(int amount)
    {
        if (amount <= 0) return;
        SlumWorldState.AddTimeShards(amount);
        OnFragmentsChanged?.Invoke(SlumWorldState.TimeShards);
    }

    public bool SpendFragments(int amount)
    {
        if (!SlumWorldState.TrySpendTimeShards(amount)) return false;
        OnFragmentsChanged?.Invoke(SlumWorldState.TimeShards);
        return true;
    }

    public void ResetFragments()
    {
        OnFragmentsChanged?.Invoke(SlumWorldState.TimeShards);
    }
}
