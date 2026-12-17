using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject levelUIPanel;        // HUD (speed + progress)
    public GameObject pauseMenuPanel;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;

    void Awake()
    {
        // Per-level object: no DontDestroyOnLoad, so it always points to this scene's panels
        Instance = this;
    }

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnLevelLoaded();

        ShowHUD(GameSettings.ShowHUD);
        SetActiveSafe(pauseMenuPanel, false);
        SetActiveSafe(levelCompletePanel, false);
        SetActiveSafe(gameOverPanel, false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- Called by GameManager ----------
    public void ShowPauseMenu(bool show)
    {
        SetActiveSafe(pauseMenuPanel, show);

        if (show) AudioManager.PauseMusic();
        else AudioManager.ResumeMusic();
    }

    public void ShowGameOverScreen()
    {
        ShowHUD(false);
        SetActiveSafe(gameOverPanel, true);
        AudioManager.StopMusic();
        AudioManager.PlayGameOver();
    }

    public void ShowLevelCompleteScreen()
    {
        ShowHUD(false);
        SetActiveSafe(levelCompletePanel, true);
        AudioManager.StopMusic();
        AudioManager.PlayLevelComplete();
    }

    public void ShowHUD(bool show)
    {
        SetActiveSafe(levelUIPanel, show);
    }

    // ---------- Called by UI Buttons (OnClick) ----------
    public void ResumeGame() { GameManager.Instance.ResumeGame(); }
    public void RestartLevel() { GameManager.Instance.RestartLevel(); }
    public void NextLevel() { GameManager.Instance.LoadNextLevel(); }
    public void MainMenu() { GameManager.Instance.LoadMainMenu(); }
    public void QuitGame() { GameManager.Instance.QuitGame(); }

    void SetActiveSafe(GameObject obj, bool state)
    {
        if (obj != null) obj.SetActive(state);
    }
}