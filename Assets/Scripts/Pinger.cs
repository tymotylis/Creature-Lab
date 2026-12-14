using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Pinger : MonoBehaviour
{
    private const float pingDuration = 2;
    private const float intensityWall = 1;

    private float intensity = 0;
    private TMP_Text myText;

    private void OnEnable()
    {
        if (myText == null) myText = GetComponentInChildren<TMP_Text>();

        GameSaveLoader.Pinger = this;
        myText.color = new Color(0, 0, 0, 0);
        intensity = 0;
    }

    private void Update()
    {
        intensity -= Time.deltaTime;

        if (intensity < intensityWall)
            myText.color = new Color(0, 0, 0, (intensity / intensityWall));
        else if (intensity > 0) myText.color = new Color(0, 0, 0, 1);
    }

    public void Ping(string messege)
    {
        myText.text = messege;
        intensity = pingDuration;
    }


}
