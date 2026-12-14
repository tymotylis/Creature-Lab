using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mashmeter : MonoBehaviour
{
    public float MashTime = 5;
    public float AllowedMashesPerSecond = 10;

    public float Val { get { return val; } }

    private float val;
    private Slider slider;

    private readonly Queue<float> mashes = new Queue<float>();

    void Start()
    {
        slider = GetComponent<Slider>();   
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        //register mashes
        while (mashes.Count > 0 && mashes.Peek() < Time.realtimeSinceStartup - MashTime) mashes.Dequeue();

        int allowedMashes = (int)(MashTime * AllowedMashesPerSecond);
        if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0))
        {
            if (mashes.Count >= allowedMashes) mashes.Dequeue();
            mashes.Enqueue(Time.realtimeSinceStartup);
        }

        val = (float)mashes.Count / allowedMashes;
        slider.value = val;
    }
}
