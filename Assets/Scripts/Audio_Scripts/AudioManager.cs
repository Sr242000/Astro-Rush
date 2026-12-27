using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;     // output: Music mixer group
    public AudioSource sfxSource;       // one-shots, output: SFX mixer group
    public AudioSource engineSource;    // looping engine, output: SFX mixer group
    public AudioSource slipperySource;  // looping slide sound, output: SFX mixer group

    [Header("Music")]
    public AudioClip backgroundMusic;

    [Header("SFX Clips")]
    public AudioClip gameOver;
    public AudioClip levelComplete;
    public AudioClip jump;
    public AudioClip doubleJump;
    public AudioClip engine;
    public AudioClip land;
    public AudioClip speedBoost;
    public AudioClip slippery;
    public AudioClip slowDown;
    public AudioClip crash;

    [Header("Engine Tuning")]
    public float engineMaxVolume = 0.8f;
    public float engineMinPitch = 0.8f;
    public float engineMaxPitch = 1.6f;
    public float engineSmoothing = 6f;

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Start()
    {
        GameSettings.ApplySavedAudio();   // load Master/Music/SFX from the saved settings

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }

        if (engineSource != null && engine != null)
        {
            engineSource.clip = engine;
            engineSource.loop = true;
            engineSource.volume = 0f;
            engineSource.Play();
        }

        if (slipperySource != null)
        {
            slipperySource.playOnAwake = false;
            slipperySource.loop = true;
            slipperySource.Stop();
        }
    }

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    // ---------- Static helpers (safe to call even if no AudioManager exists) ----------
    public static void PlayGameOver() { if (Instance) Instance.Play(Instance.gameOver); }
    public static void PlayLevelComplete() { if (Instance) Instance.Play(Instance.levelComplete); }
    public static void PlayJump() { if (Instance) Instance.Play(Instance.jump); }
    public static void PlayDoubleJump() { if (Instance) Instance.Play(Instance.doubleJump); }
    public static void PlayLand() { if (Instance) Instance.Play(Instance.land); }
    public static void PlaySpeedBoost() { if (Instance) Instance.Play(Instance.speedBoost); }
    public static void PlaySlowDown() { if (Instance) Instance.Play(Instance.slowDown); }
    public static void PlayCrash() { if (Instance) Instance.Play(Instance.crash); }

    // ---------- Slippery platform (looping while in contact) ----------
    public static void StartSlippery()
    {
        if (Instance == null || Instance.slipperySource == null || Instance.slippery == null) return;

        var s = Instance.slipperySource;
        if (s.isPlaying) return;          // already sliding, don't restart

        s.clip = Instance.slippery;
        s.loop = true;
        s.Play();
    }

    public static void StopSlippery()
    {
        if (Instance == null || Instance.slipperySource == null) return;
        Instance.slipperySource.Stop();
    }

    // ---------- Music control ----------
    public static void StopMusic() { if (Instance && Instance.musicSource) Instance.musicSource.Stop(); }

    public static void PauseMusic()
    {
        if (Instance && Instance.musicSource) Instance.musicSource.Pause();
        if (Instance && Instance.slipperySource) Instance.slipperySource.Pause();
    }

    public static void ResumeMusic()
    {
        if (Instance && Instance.musicSource) Instance.musicSource.UnPause();
        if (Instance && Instance.slipperySource) Instance.slipperySource.UnPause();
    }

    // intensity: 0 = silent, 1 = full speed
    public static void SetEngine(float intensity)
    {
        if (Instance == null || Instance.engineSource == null) return;
        Instance.UpdateEngine(intensity);
    }

    void UpdateEngine(float intensity)
    {
        // Fade the engine out when paused / game over / level complete
        if (Time.timeScale == 0f) intensity = 0f;
        intensity = Mathf.Clamp01(intensity);

        float t = engineSmoothing * Time.unscaledDeltaTime;
        engineSource.volume = Mathf.Lerp(engineSource.volume, intensity * engineMaxVolume, t);
        engineSource.pitch = Mathf.Lerp(engineSource.pitch, Mathf.Lerp(engineMinPitch, engineMaxPitch, intensity), t);
    }
}