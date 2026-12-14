using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClimbCameraController : MonoBehaviour
{
    public float Margin = 3;
    public float Speed;

    public ClimbController ClimbController;

    private Camera attCamera;


    void Start()
    {
        attCamera = GetComponent<Camera>();

    }

    void Update()
    {
        attCamera.orthographicSize = ClimbController.Extent / attCamera.aspect;

        float minPoint = ClimbController.WalkHeight - Margin;
        float height = Mathf.Clamp(minPoint + attCamera.orthographicSize, transform.position.y - Speed * Time.deltaTime, transform.position.y + Speed * Time.deltaTime);
        transform.position = new Vector3(0, height, -10);
    }
}
