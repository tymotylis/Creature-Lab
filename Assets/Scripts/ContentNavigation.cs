using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentNavigation : MonoBehaviour
{
    public GameObject[] Content;
    public Button LeftButton;
    public Button RightButton;
    public Button[] JumpButtons;
    private int ind;

    private void Start()
    {
        UpdateContent();
    }

    public void Prev()
    {
        ind--;
        if (ind < 0) ind = 0;

        UpdateContent();
    }

    public void Next()
    {
        ind++;
        if (ind >= Content.Length) ind = Content.Length - 1;

        UpdateContent();
    }

    public void GoTo(int ind)
    {
        this.ind = ind;
        this.ind = Mathf.Clamp(ind, 0, Content.Length - 1);

        UpdateContent();
    }

    private void UpdateContent()
    {
        for (int i = 0; i < Content.Length; i++)
        {
            Content[i].SetActive(i == ind);
        }

        if (JumpButtons != null)
        {
            for (int i = 0; i < JumpButtons.Length; i++)
            {
                JumpButtons[i].interactable = i != ind;
            }
        }

        if (LeftButton != null)
        {
            LeftButton.interactable = ind != 0;
            LeftButton.gameObject.SetActive(ind != 0);
        }

        if (RightButton != null)
        {
            RightButton.interactable = ind != Content.Length - 1;
            RightButton.gameObject.SetActive(ind != Content.Length - 1);
        }
    }
}
