using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraLogger : MonoBehaviour
{
    public CameraController CamController;

    public Collider2D Coll { get { return coll; } }

    private Collider2D coll;

    void Start()
    {
        coll = GetComponent<Collider2D>();
    }

    void Update()
    {
        CamController.Log(coll.bounds);
    }
}
