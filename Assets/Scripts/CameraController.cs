using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public enum Allign { Min, Center, Max, DontFollow };

    public float maxResizeSpeed = 30;
    public float maxResizeSpeedDist = 5; //dist at which resize speed is max
    public float maxMoveSpeed = 60;
    public float maxMoveSpeedDist = 30; //dist at which move speed is max
    public Allign HorizontalAllign = Allign.Center;
    public Allign VerticalAllign = Allign.Center;
    public float MinWidth = 8, MinHeight = 8;
    public Vector2 Margin = new Vector2(3, 3);
    public float BottomOfTheMap;
    public float DeadPixelCount;
    public bool SpecialPenguinCamera = false;
    public bool SpecialTrainingCamera = false;

    public float DesiredSize { get; set; }
    public Vector2 DesiredPos { get; set; }


    private Camera attCamera;
    private Bounds setBounds;

    private Bounds _setBounds;
    private int cameraLogFrame = -1;

    private Bounds reset = new Bounds(Vector3.zero, new Vector3(float.MaxValue, float.MaxValue));

    void Start()
    {
        attCamera = GetComponent<Camera>();
    }

    void Update()
    {
        if (cameraLogFrame != -1 && setBounds != reset)
        {
            DesiredSize = Mathf.Max(MinHeight, MinWidth / attCamera.aspect, ((setBounds.size.x) / attCamera.aspect) / 2, setBounds.size.y / 2);

            float xSize = DesiredSize * attCamera.aspect;
            float posX;
            if (HorizontalAllign == Allign.Min) posX = setBounds.min.x + xSize;
            else if (HorizontalAllign == Allign.Center) posX = setBounds.center.x;
            else if (HorizontalAllign == Allign.DontFollow) posX = transform.position.x;
            else posX = setBounds.max.x - xSize;

            float posY;
            if (VerticalAllign == Allign.Min) posY = setBounds.min.y + DesiredSize;
            else if (VerticalAllign == Allign.Center) posY = setBounds.center.y;
            else if (VerticalAllign == Allign.DontFollow) posY = transform.position.y;
            else posY = setBounds.max.y - DesiredSize;

            DesiredPos = new Vector2(posX, posY);
            if (SpecialPenguinCamera) DesiredPos += new Vector2(Margin.x / 2, 0);

        }
        else
        {
            DesiredSize = 7f;
            DesiredPos = Vector2.zero;
        }

        if (SpecialTrainingCamera)
        {
            float cameraHeight = attCamera.orthographicSize * 2;

            float totalPixels = attCamera.pixelHeight;

            float deadHeight = (DeadPixelCount / totalPixels) * cameraHeight;

            if (GameSaveLoader.BoughtPremium) deadHeight = 0;

            DesiredPos = new Vector2(DesiredPos.x, BottomOfTheMap - deadHeight);
        }

        //position
        Vector2 currentPos = new Vector2(transform.position.x, transform.position.y);

        float totalMoveDist = Vector2.Distance(currentPos, DesiredPos);

        if (totalMoveDist != 0)
        {
            float moveDist = maxMoveSpeed * (totalMoveDist >= maxMoveSpeedDist ? 1f : totalMoveDist / maxMoveSpeedDist) * Time.deltaTime;

            if (moveDist > totalMoveDist) moveDist = totalMoveDist;

            currentPos = Vector2.Lerp(currentPos, DesiredPos, moveDist / totalMoveDist);

            transform.position = new Vector3(currentPos.x, currentPos.y, -10);
        }
        

        //size
        float totalSizeDist = Mathf.Abs(attCamera.orthographicSize - DesiredSize);

        if (totalSizeDist != 0)
        {
            float sizeDist = maxResizeSpeed * (totalSizeDist >= maxResizeSpeedDist ? 1f : totalSizeDist / maxResizeSpeedDist) * Time.deltaTime;
            if (sizeDist > totalSizeDist) sizeDist = totalSizeDist;

            attCamera.orthographicSize = Mathf.Lerp(attCamera.orthographicSize, DesiredSize, sizeDist / totalSizeDist);
        }
    }

    public void Log(Bounds bounds) //
    {
        if (Time.frameCount != cameraLogFrame)
        {
            setBounds = _setBounds;
            if (setBounds != reset)
            {
                setBounds.size += (Vector3)Margin;
            }

            _setBounds = reset;
            cameraLogFrame = Time.frameCount;
        }

        if (_setBounds == reset)
            _setBounds = bounds;
        else
            _setBounds.Encapsulate(bounds);
    }
}
