using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionAboveBanner : MonoBehaviour
{
    public float Margin;

    RectTransform rect;
    Canvas canvas;

    private void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        if (!GameSaveLoader.BoughtPremium)
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, (90 + Margin) / canvas.scaleFactor);
    }
}
