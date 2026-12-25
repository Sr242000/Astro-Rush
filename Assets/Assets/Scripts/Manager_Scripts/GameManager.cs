using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    LevelComplete
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    [Header("Crash Sequence")]
    [Tooltip("Seconds the explosion plays before the Game Over panel appears")]
    public float gameOverDelay = 1.8f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scenes
    }

    public void StartGame()
    {
        SceneManager.LoadSceneAsync(1); // You can use string names too
        CurrentState = GameState.Playing;
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        CurrentState = GameState.Paused;
        UIManager.Instance.ShowPauseMenu(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        CurrentState = GameState.Playing;
        UIManager.Instance.ShowPauseMenu(false);
    }

    public void OnLevelLoaded()
    {
        Time.timeScale = 1;
        CurrentState = GameState.Playing;
    }

    // ---------- CRASH SEQUENCE ----------
    // Called by CrashPlatform, DeadZone and SpaceshipController (high-speed impact)
    public void EndGame()
    {
        if (CurrentState != GameState.Playing) return; // prevents double triggers
        CurrentState = GameState.GameOver;

        // 1) Crash sound + explosion at the same moment (time keeps running)
        AudioManager.PlayCrash();

        SpaceshipController ship = FindFirstObjectByType<SpaceshipController>();
        if (ship != null) ship.Explode();

        // 2) Wait for the explosion, then show Game Over
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        // Realtime so the wait isn't affected by Time.timeScale
        yield return new WaitForSecondsRealtime(gameOverDelay);

        // 3) Freeze the game, show the panel (also stops music + plays game over sound)
        Time.timeScale = 0;
        if (UIManager.Instance != null)
            UIManager.Instance.ShowGameOverScreen();
    }

    public void CompleteLevel()
    {
        if (CurrentState != GameState.Playing) return;
        CurrentState = GameState.LevelComplete;
        Time.timeScale = 0;

        // Unlock the next level (scene names are "Level1", "Level2", ...)
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.StartsWith("Level") &&
            int.TryParse(sceneName.Substring(5), out int currentLevel))
        {
            LevelProgress.Unlock(currentLevel + 1);
        }

        UIManager.Instance.ShowLevelCompleteScreen();
    }

    public void RestartLevel()
    {
        StopAllCoroutines(); // safety: cancel any pending game over routine
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        CurrentState = GameState.Playing;
    }

    public void LoadNextLevel()
    {
        StopAllCoroutines();
        Time.timeScale = 1;
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(next);
            CurrentState = GameState.Playing;
        }
        else
        {
            LoadMainMenu(); // no more levels
        }
    }

    public void LoadMainMenu()
    {
        StopAllCoroutines();
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
        CurrentState = GameState.MainMenu;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadLevel(int levelId)
    {
        string sceneName = "Level" + levelId;
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning(sceneName + " doesn't exist yet");
            return;
        }
        StopAllCoroutines();
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
        CurrentState = GameState.Playing;
    }
}