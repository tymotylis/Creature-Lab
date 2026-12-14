using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Snipemeter : MonoBehaviour
{
    public float MeterLimit = 5;
    public float MaxDepletionRate = 10;

    public Slider slider;
    public RectTransform target;

    private RectTransform spawnArea;


    public float Val { get { return val; } }

    private float val;
    private float mashes;

    void Start()
    {
        spawnArea = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        //register mashes
        float depletionRate = slider.value * MaxDepletionRate;

        mashes -= depletionRate * Time.deltaTime;

        val = mashes / MeterLimit;
        slider.value = val;
    }

    public void Hit()
    {
        mashes++;

        float xPos = LevelDataHolder.LevelData.Random((-spawnArea.rect.width + target.rect.width) / 2, (spawnArea.rect.width - target.rect.width) / 2);
        float yPos = LevelDataHolder.LevelData.Random((-spawnArea.rect.height + target.rect.height) / 2, (spawnArea.rect.height - target.rect.height) / 2);

        target.localPosition = new Vector2(xPos, yPos);
    }
}
