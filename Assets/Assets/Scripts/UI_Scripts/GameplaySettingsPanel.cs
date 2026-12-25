using UnityEngine;

public class GameplaySettingsPanel : MonoBehaviour
{
    public OptionSelector speedUnits;
    public OptionSelector showHud;

    void OnEnable()
    {
        speedUnits.Setup(GameSettings.SpeedUnits, GameSettings.SpeedUnitIndex);
        showHud.Setup(GameSettings.OnOff, GameSettings.ShowHUDIndex);
    }

    // SAVE button
    public void Save()
    {
        GameSettings.SpeedUnitIndex = speedUnits.Index;
        GameSettings.ShowHUDIndex = showHud.Index;
        GameSettings.Save();
    }

    // RESET button
    public void ResetToDefault()
    {
        speedUnits.SetIndex(GameSettings.DefaultSpeedUnit, false);
        showHud.SetIndex(GameSettings.DefaultShowHUD, false);
        Save();
    }
}