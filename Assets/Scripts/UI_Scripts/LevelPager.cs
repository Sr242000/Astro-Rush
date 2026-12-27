using UnityEngine;
using UnityEngine.UI;

public class LevelPager : MonoBehaviour
{
    [Tooltip("One GameObject per page, each containing its level buttons")]
    public GameObject[] pages;
    public Button previousButton;
    public Button nextButton;

    private int index;

    void OnEnable() { ShowPage(0); }

    public void NextPage() { ShowPage(index + 1); }
    public void PreviousPage() { ShowPage(index - 1); }

    void ShowPage(int i)
    {
        index = Mathf.Clamp(i, 0, pages.Length - 1);

        for (int p = 0; p < pages.Length; p++)
            pages[p].SetActive(p == index);

        if (previousButton != null) previousButton.gameObject.SetActive(index > 0);
        if (nextButton != null) nextButton.gameObject.SetActive(index < pages.Length - 1);
    }
}