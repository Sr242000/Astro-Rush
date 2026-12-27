using UnityEngine;

public class PauseManager : MonoBehaviour
{
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.CurrentState == GameState.Paused)
        {
            GameManager.Instance.ResumeGame();
        }
        else if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            GameManager.Instance.PauseGame();
        }
    }

    // For UI buttons (e.g. an on-screen pause button)
    public void PauseGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PauseGame();
    }

    public void ResumeGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ResumeGame();
    }

    public void QuitGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.QuitGame();
    }
}