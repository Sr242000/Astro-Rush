using System.Collections.Generic;
using UnityEngine;

public class MenuNavigator : MonoBehaviour
{
    [Tooltip("Every panel under the Canvas (including the main menu panel)")]
    public GameObject[] allPanels;
    public GameObject mainMenuPanel;

    private readonly Stack<GameObject> history = new Stack<GameObject>();
    private GameObject current;

    void Start()
    {
        foreach (var p in allPanels)
            if (p != null) p.SetActive(false);

        current = mainMenuPanel;
        current.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Back();
    }

    // Hook to buttons: pass the panel to open
    public void Open(GameObject panel)
    {
        if (panel == null || panel == current) return;

        history.Push(current);
        current.SetActive(false);
        current = panel;
        current.SetActive(true);
    }

    // Hook to the curved back arrow
    public void Back()
    {
        if (history.Count == 0) return; // already on main menu

        current.SetActive(false);
        current = history.Pop();
        current.SetActive(true);
    }

    public void ResetProgress()
    {
        LevelProgress.ResetProgress();
    }
}