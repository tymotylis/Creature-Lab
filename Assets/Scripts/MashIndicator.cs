using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MashIndicator : MonoBehaviour
{
    public float IndicationTime;
    public Color IndicationColor;

    private float lastPing;
    private TMP_Text myText;
    private Color defaultColor;

    void Start()
    {
        myText = GetComponent<TMP_Text>();
        defaultColor = myText.color;
    }

    void Update()
    {
        if (lastPing + IndicationTime >= Time.time) myText.color = IndicationColor;
        else myText.color = defaultColor;
    }

    public void Ping()
    {
        lastPing = Time.time;
    }
}
