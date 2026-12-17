using UnityEngine;
using UnityEngine.Audio;

public static class GameSettings
{
    // ---------------- DEFAULTS (what "Reset" returns to) ----------------
    public const float DefaultVolume = 0.8f;
    public const int DefaultResolution = 0; // 1920 x 1080
    public const int DefaultDisplayMode = 0; // Full Screen
    public const int DefaultVSync = 0; // On
    public const int DefaultSpeedUnit = 0; // KM/HR
    public const int DefaultShowHUD = 0; // On

    // ---------------- OPTION LISTS (order = arrow order) ----------------
    public static readonly Vector2Int[] Resolutions =
    {
        new Vector2Int(1920, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160),
        new Vector2Int(1280, 720),
        new Vector2Int(720, 480),
        new Vector2Int(800, 600),
    };

    public static readonly string[] ResolutionLabels =
    {
        "1920 x 1080", "2560 x 1440", "3840 x 2160",
        "1280 x 720",  "720 x 480",   "800 x 600"
    };

    public static readonly string[] DisplayModes = { "Full Screen", "Windowed", "Borderless" };
    public static readonly string[] OnOff = { "On", "Off" };
    public static readonly string[] SpeedUnits = { "KM/HR", "MPH" };

    // ---------------- SAVED VALUES (PlayerPrefs) ----------------
    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat("MasterVolume", DefaultVolume);
        set => PlayerPrefs.SetFloat("MasterVolume", value);
    }
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("MusicVolume", DefaultVolume);
        set => PlayerPrefs.SetFloat("MusicVolume", value);
    }
    public static float SFXVolume
    {
        get => PlayerPrefs.GetFloat("SFXVolume", DefaultVolume);
        set => PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public static int ResolutionIndex
    {
        get => PlayerPrefs.GetInt("ResolutionIndex", DefaultResolution);
        set => PlayerPrefs.SetInt("ResolutionIndex", value);
    }
    public static int DisplayModeIndex
    {
        get => PlayerPrefs.GetInt("DisplayModeIndex", DefaultDisplayMode);
        set => PlayerPrefs.SetInt("DisplayModeIndex", value);
    }
    public static int VSyncIndex
    {
        get => PlayerPrefs.GetInt("VSyncIndex", DefaultVSync);
        set => PlayerPrefs.SetInt("VSyncIndex", value);
    }

    public static int SpeedUnitIndex
    {
        get => PlayerPrefs.GetInt("SpeedUnitIndex", DefaultSpeedUnit);
        set => PlayerPrefs.SetInt("SpeedUnitIndex", value);
    }
    public static int ShowHUDIndex
    {
        get => PlayerPrefs.GetInt("ShowHUDIndex", DefaultShowHUD);
        set => PlayerPrefs.SetInt("ShowHUDIndex", value);
    }

    // Convenience for other scripts
    public static bool UseMph => SpeedUnitIndex == 1;
    public static bool ShowHUD => ShowHUDIndex == 0;

    public static void Save() => PlayerPrefs.Save();

    // ---------------- APPLY: AUDIO ----------------
    private static AudioMixer mixer;
    private static AudioMixer Mixer
    {
        get
        {
            if (mixer == null) mixer = Resources.Load<AudioMixer>("MainMixer");
            return mixer;
        }
    }

    // Slider (0..1) -> decibels. Mixers use dB, so a plain 0..1 value sounds wrong.
    private static float ToDb(float v) => Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f;

    public static void ApplyAudio(float master, float music, float sfx)
    {
        if (Mixer == null)
        {
            Debug.LogWarning("MainMixer not found in a Resources folder");
            return;
        }
        Mixer.SetFloat("MasterVolume", ToDb(master));
        Mixer.SetFloat("MusicVolume", ToDb(music));
        Mixer.SetFloat("SFXVolume", ToDb(sfx));
    }

    public static void ApplySavedAudio() => ApplyAudio(MasterVolume, MusicVolume, SFXVolume);

    // ---------------- APPLY: VIDEO ----------------
    public static void ApplyVideo(int resolutionIndex, int displayModeIndex, int vsyncIndex)
    {
        Vector2Int r = Resolutions[resolutionIndex];

        FullScreenMode mode;
        switch (displayModeIndex)
        {
            case 0: mode = FullScreenMode.ExclusiveFullScreen; break; // Full Screen
            case 1: mode = FullScreenMode.Windowed; break; // Windowed
            default: mode = FullScreenMode.FullScreenWindow; break; // Borderless
        }

        Screen.SetResolution(r.x, r.y, mode);
        QualitySettings.vSyncCount = (vsyncIndex == 0) ? 1 : 0; // 0 = On
    }

    public static void ApplySavedVideo() =>
        ApplyVideo(ResolutionIndex, DisplayModeIndex, VSyncIndex);

    // ---------------- APPLY EVERYTHING ON GAME START ----------------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyAllOnStartup()
    {
        ApplySavedAudio();
        ApplySavedVideo();
    }
}