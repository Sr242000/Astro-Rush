using System.Collections;   // NEW: for the coroutine
using TMPro;                // NEW: for TextMeshProUGUI
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject levelUIPanel;        // HUD (speed + progress)
    public GameObject pauseMenuPanel;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;

    [Header("Effect Message")]                       // NEW
    public TextMeshProUGUI effectText;               // NEW
    public float effectMessageDuration = 1.5f;       // NEW

    private Coroutine effectRoutine;                 // NEW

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
        HideEffectMessage();                          // NEW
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
        HideEffectMessage();                          // NEW
        SetActiveSafe(gameOverPanel, true);
        AudioManager.StopMusic();
        AudioManager.PlayGameOver();
    }

    public void ShowLevelCompleteScreen()
    {
        ShowHUD(false);
        HideEffectMessage();                          // NEW
        SetActiveSafe(levelCompletePanel, true);
        AudioManager.StopMusic();
        AudioManager.PlayLevelComplete();
    }

    public void ShowHUD(bool show)
    {
        SetActiveSafe(levelUIPanel, show);
    }

    // ---------- NEW: Called by RandomEffectPlatform ----------
    public void ShowEffectMessage(string message)
    {
        if (effectText == null) return;

        // If a message is already showing, restart its timer
        if (effectRoutine != null) StopCoroutine(effectRoutine);

        effectText.text = message;
        effectText.gameObject.SetActive(true);
        effectRoutine = StartCoroutine(HideEffectAfterDelay());
    }

    IEnumerator HideEffectAfterDelay()
    {
        // Realtime, so it still hides when Time.timeScale is 0
        yield return new WaitForSecondsRealtime(effectMessageDuration);
        HideEffectMessage();
    }

    void HideEffectMessage()
    {
        if (effectRoutine != null)
        {
            StopCoroutine(effectRoutine);
            effectRoutine = null;
        }
        if (effectText != null) effectText.gameObject.SetActive(false);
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