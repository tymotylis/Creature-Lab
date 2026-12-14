using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CorrectZoneLogger : MonoBehaviour
{
    public GameObject LinePrefab;
    public float DelayTime;
    public Color GhostColor;
    public Color JumpCorrectColor;
    public Color JumpWrongColor;

    private Queue<(float, GameObject)> immidiateLines = new Queue<(float, GameObject)>();
    private Queue<(float, GameObject)> delayedLines = new Queue<(float, GameObject)>();


    void Update()
    {
        while(immidiateLines.Count > 0 && immidiateLines.Peek().Item1 <= Time.time)
        {
            Destroy(immidiateLines.Dequeue().Item2);
        }

        while (delayedLines.Count > 0 && delayedLines.Peek().Item1 <= Time.time)
        {
            Destroy(delayedLines.Dequeue().Item2);
        }
    }

    public void LogLine(float x)
    {
        float extent = transform.localScale.x / 2;

        if (x >= transform.position.x - extent)
        {
            GameObject line = Instantiate(LinePrefab, new Vector3(x, transform.position.y, 0), Quaternion.identity, null);
            line.GetComponent<SpriteRenderer>().color = GhostColor;
            immidiateLines.Enqueue((Time.time, line));
        }
    }

    public bool Jumped(float x)
    {
        GameObject line = Instantiate(LinePrefab, new Vector3(x, transform.position.y, 0), Quaternion.identity, null);
        delayedLines.Enqueue((Time.time + DelayTime, line));
        float extent = transform.localScale.x / 2;

        if (x >= transform.position.x - extent && x <= transform.position.x + extent)
        {
            line.GetComponent<SpriteRenderer>().color = JumpCorrectColor;
            return true;
        }
        else
        {
            line.GetComponent<SpriteRenderer>().color = JumpWrongColor;
            return false;
        }
    }
}
