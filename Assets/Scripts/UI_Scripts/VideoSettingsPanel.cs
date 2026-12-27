using UnityEngine;

public class VideoSettingsPanel : MonoBehaviour
{
    public OptionSelector resolution;
    public OptionSelector displayMode;
    public OptionSelector vsync;

    // Every time the panel opens, show the SAVED values (this also discards unsaved changes)
    void OnEnable()
    {
        resolution.Setup(GameSettings.ResolutionLabels, GameSettings.ResolutionIndex);
        displayMode.Setup(GameSettings.DisplayModes, GameSettings.DisplayModeIndex);
        vsync.Setup(GameSettings.OnOff, GameSettings.VSyncIndex);
    }

    // SAVE button
    public void Save()
    {
        GameSettings.ResolutionIndex = resolution.Index;
        GameSettings.DisplayModeIndex = displayMode.Index;
        GameSettings.VSyncIndex = vsync.Index;
        GameSettings.Save();

        GameSettings.ApplySavedVideo();
    }

    // RESET button
    public void ResetToDefault()
    {
        resolution.SetIndex(GameSettings.DefaultResolution, false);
        displayMode.SetIndex(GameSettings.DefaultDisplayMode, false);
        vsync.SetIndex(GameSettings.DefaultVSync, false);
        Save();
    }
}