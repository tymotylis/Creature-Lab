using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionalController : MonoBehaviour
{
    public float MinAngle;
    public float MaxAngle;
    public float Margin;

    public RectTransform handle;
    public Canvas Canvas;

    public Vector2 Direction { get; set; }

    private RectTransform rect;
    private Vector2 mouse;

    private void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0)) mouse = Input.mousePosition;

        Vector2 sizeDelta = GetComponent<RectTransform>().sizeDelta / 2;
        Vector2 canvasScale = new Vector2(Canvas.transform.localScale.x, Canvas.transform.localScale.y);
        Vector2 finalScale = new Vector2((-sizeDelta.x + rect.anchoredPosition.x) * canvasScale.x, (sizeDelta.y + rect.anchoredPosition.y) * canvasScale.y);

        // float extent = rect.sizeDelta.x;
        Vector2 corner = new Vector2(Camera.main.scaledPixelWidth, 0);

        Direction = (mouse - (corner + finalScale)).normalized;

        float angleRotation = Quaternion.LookRotation(Vector3.forward, Direction).eulerAngles.z;

        if (angleRotation > MaxAngle)
        {
            float halfway = (360 - MaxAngle) / 2 + MaxAngle;
            if (angleRotation < halfway) angleRotation = MaxAngle;
            else angleRotation = MinAngle;
        }
        else if (angleRotation < MinAngle)
        {
            angleRotation = MinAngle;
        }
        Direction = Quaternion.Euler(0, 0, angleRotation) * Vector2.up;

        handle.anchoredPosition = Direction * (rect.rect.size.x / 2 - handle.rect.size.x / 2 - Margin);


    }
}
