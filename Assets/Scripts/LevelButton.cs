using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    [Tooltip("1 for Level1, 2 for Level2, ... (use 11-20 on page 2)")]
    public int levelId = 1;

    [Tooltip("Optional. If empty, a child named 'LockIcon' is found automatically")]
    public GameObject lockIcon;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();

        // Auto-find a child object named "LockIcon" if nothing was assigned
        if (lockIcon == null)
        {
            Transform t = transform.Find("LockIcon");
            if (t != null) lockIcon = t.gameObject;
        }

        button.onClick.AddListener(() => GameManager.Instance.LoadLevel(levelId));
    }

    // Runs every time the panel/page is shown, so it's always up to date
    void OnEnable()
    {
        bool unlocked = LevelProgress.IsUnlocked(levelId);
        bool sceneExists = Application.CanStreamedLevelBeLoaded("Level" + levelId);
        bool playable = unlocked && sceneExists;

        button.interactable = playable;

        if (lockIcon != null)
            lockIcon.SetActive(!playable);
        else if (levelId > 1)
            Debug.LogWarning($"Level button {levelId}: no child named 'LockIcon' found and none assigned", this);
    }
}