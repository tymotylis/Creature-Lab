using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class AutoGridFitter : MonoBehaviour
{
    private RectTransform rect;
    private GridLayoutGroup gridLayout;

    private void Start()
    {
        rect = GetComponent<RectTransform>();
        gridLayout = GetComponent<GridLayoutGroup>();
    }

    void Update()
    {
        int columns = 1;
        int cellCount = transform.childCount;

        float optimalSize = float.MinValue;
        int cols = 1;
        for (int i = 0; i < cellCount; i++)
        {
            float heightConstraint = rect.rect.height / Mathf.CeilToInt((float)cellCount / columns);
            float widthConstraint = rect.rect.width / columns;

            float sizeHere = Mathf.Min(heightConstraint, widthConstraint);
            if (sizeHere > optimalSize)
            {
                optimalSize = sizeHere;
                cols = columns;
            }

            columns++;
            if (widthConstraint < heightConstraint) break;
        }

        gridLayout.cellSize = new Vector2(optimalSize, optimalSize);

        int rows = Mathf.CeilToInt((float)cellCount / cols);

        float xPad = (rect.rect.width - (cols * optimalSize)) / (cols + 1);
        float yPad = (rect.rect.height - (rows * optimalSize)) / (rows + 1);

        gridLayout.spacing = new Vector2(xPad, yPad);
        gridLayout.padding.left = gridLayout.padding.right = Mathf.FloorToInt(xPad);
        gridLayout.padding.top = gridLayout.padding.bottom = Mathf.FloorToInt(yPad);
    }
}
