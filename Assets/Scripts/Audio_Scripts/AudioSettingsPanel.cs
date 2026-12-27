using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsPanel : MonoBehaviour
{
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    private bool wired;

    void OnEnable()
    {
        if (!wired)
        {
            masterSlider.onValueChanged.AddListener(_ => Preview());
            musicSlider.onValueChanged.AddListener(_ => Preview());
            sfxSlider.onValueChanged.AddListener(_ => Preview());
            wired = true;
        }

        // Show the saved values (without triggering a preview)
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SFXVolume);
    }

    // Leaving without pressing Save -> go back to the saved volumes
    void OnDisable()
    {
        GameSettings.ApplySavedAudio();
    }

    void Preview()
    {
        GameSettings.ApplyAudio(masterSlider.value, musicSlider.value, sfxSlider.value);
    }

    // SAVE button
    public void Save()
    {
        GameSettings.MasterVolume = masterSlider.value;
        GameSettings.MusicVolume = musicSlider.value;
        GameSettings.SFXVolume = sfxSlider.value;
        GameSettings.Save();
        Preview();
    }

    // RESET button
    public void ResetToDefault()
    {
        masterSlider.SetValueWithoutNotify(GameSettings.DefaultVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.DefaultVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.DefaultVolume);
        Save();
    }
}