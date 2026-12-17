using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quản lý phát Sound Effects (SFX) toàn cục cho Time Knight:
/// - Tự khởi tạo bằng RuntimeInitializeOnLoadMethod (DontDestroyOnLoad), không cần đặt tay trong từng scene.
/// - Tự nạp & cache AudioClip từ Assets/Resources/Audio/SFX/<clipName>.(wav|ogg|mp3).
/// - Tự đồng bộ âm lượng theo Settings_MasterVolume * Settings_SfxVolume.
/// </summary>
public class SFXManager : MonoBehaviour
{
    private const string MasterVolumeKey = "Settings_MasterVolume";
    private const string SfxVolumeKey = "Settings_SfxVolume";

    private static SFXManager instance;
    private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    private AudioSource[] pool;
    private int poolIndex;

    public static SFXManager Instance
    {
        get
        {
            if (instance == null) EnsureCreated();
            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureCreated()
    {
        if (instance != null) return;
        GameObject go = new GameObject("[SFXManager]");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SFXManager>();
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        pool = new AudioSource[8];
        for (int i = 0; i < pool.Length; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            pool[i] = src;
        }
    }

    public static float EffectiveSfxVolume =>
        Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f)) *
        Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 0.9f));

    public static AudioClip GetClip(string clipName)
    {
        if (string.IsNullOrEmpty(clipName)) return null;
        var mgr = Instance;
        if (mgr.cache.TryGetValue(clipName, out AudioClip cached)) return cached;
        AudioClip loaded = Resources.Load<AudioClip>("Audio/SFX/" + clipName);
        mgr.cache[clipName] = loaded;
        return loaded;
    }

    public static void Play(string clipName, float volumeScale = 1f, float pitchJitter = 0f)
    {
        AudioClip clip = GetClip(clipName);
        if (clip == null) return;
        PlayClip(clip, volumeScale, pitchJitter);
    }

    public static void PlayClip(AudioClip clip, float volumeScale = 1f, float pitchJitter = 0f)
    {
        if (clip == null) return;
        var mgr = Instance;
        if (mgr.pool == null || mgr.pool.Length == 0) return;

        AudioSource src = mgr.pool[mgr.poolIndex];
        mgr.poolIndex = (mgr.poolIndex + 1) % mgr.pool.Length;
        src.pitch = pitchJitter > 0f ? 1f + Random.Range(-pitchJitter, pitchJitter) : 1f;
        src.PlayOneShot(clip, Mathf.Clamp01(volumeScale * EffectiveSfxVolume));
    }
}
