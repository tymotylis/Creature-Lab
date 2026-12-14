using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoubleMoneySwitch : MonoBehaviour
{
    public Image buttonImage;
    public TMP_Text buttonText;

    void Start()
    {
        if (!PlayerPrefs.HasKey("PreferDoubleMoney"))
        {
            PlayerPrefs.SetInt("PreferDoubleMoney", 1);
        }

        UpdateGraphics();
    }

    public void Switch()
    {
        if (PlayerPrefs.GetInt("PreferDoubleMoney") == 1)
        {
            PlayerPrefs.SetInt("PreferDoubleMoney", 0);
        }
        else
        {
            PlayerPrefs.SetInt("PreferDoubleMoney", 1);
        }

        UpdateGraphics();
    }

    private void UpdateGraphics()
    {
        if (PlayerPrefs.GetInt("PreferDoubleMoney") == 1)
        {
            buttonImage.color = new Color(26.0f/255, 178.0f/255, 11.0f/255);
            buttonText.text = "On";
        }
        else
        {
            buttonImage.color = new Color(192.0f/255, 15.0f/255, 14.0f/255);
            buttonText.text = "Off";
        }
    }
}
