using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionSelector : MonoBehaviour
{
    public TextMeshProUGUI label;   // the text between the arrows
    public Button leftButton;
    public Button rightButton;

    public event Action<int> Changed;

    private string[] options;
    private int index;
    private bool wired;

    public int Index => index;

    public void Setup(string[] newOptions, int startIndex)
    {
        options = newOptions;

        if (!wired)
        {
            leftButton.onClick.AddListener(() => Step(-1));
            rightButton.onClick.AddListener(() => Step(+1));
            wired = true;
        }

        SetIndex(startIndex, false);
    }

    public void SetIndex(int i, bool notify = true)
    {
        index = (i % options.Length + options.Length) % options.Length; // wraps around
        label.text = options[index];
        if (notify) Changed?.Invoke(index);
    }

    private void Step(int direction) => SetIndex(index + direction);
}