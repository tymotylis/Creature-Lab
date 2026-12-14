using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PointInditicator : MonoBehaviour
{
    public int Digits;
    public int ScoreToGet;
    public float FadeSpeed;
    public Color GoodColor;
    public Color BadColor;

    public int Score { get { return score; } }

    public TMP_Text Inditicator;
    public TMP_Text MyText;

    private int score;
    private int changeVal;

    private void Update()
    {
        string strScore = score.ToString().PadLeft(Digits, '0');
        MyText.text = strScore;
        if (ScoreToGet != 0) MyText.text += "/" + ScoreToGet;
    }

    public void ChangeScore(int val)
    {
        score += val;

        if (score < 0) score = 0;
        

        StartCoroutine(ScoreChangeAnimation(val));
    }

    private IEnumerator ScoreChangeAnimation(int val)
    {
        string toShow;
        Color color;
        changeVal += val;
        
        if (changeVal >= 0)
        {
            toShow = '+' + changeVal.ToString();
            color = GoodColor;
        }
        else
        {
            toShow = changeVal.ToString();
            color = BadColor;
        }

        Inditicator.text = toShow;
        Inditicator.color = color;

        //fade;
        float fade = 1;

        while(fade > 0)
        {
            if (Inditicator.color.a > fade) break;

            fade -= Time.deltaTime * FadeSpeed;
            Inditicator.color = new Color(Inditicator.color.r, Inditicator.color.g, Inditicator.color.b, fade);
            yield return new WaitForEndOfFrame();
        }

        changeVal -= val;
    }
}
