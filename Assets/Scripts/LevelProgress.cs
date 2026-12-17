using UnityEngine;

public static class LevelProgress
{
    private const string Key = "HighestUnlockedLevel";

    public static int HighestUnlocked => PlayerPrefs.GetInt(Key, 1);

    public static bool IsUnlocked(int levelId) => levelId <= HighestUnlocked;

    public static void Unlock(int levelId)
    {
        if (levelId > HighestUnlocked)
        {
            PlayerPrefs.SetInt(Key, levelId);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}