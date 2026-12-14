using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingularLaser : MonoBehaviour
{
    public float MinBounds;
    public float MaxBounds;
    [HideInInspector]
    public float PosClamped;
    public float Speed;
    public Transform Saw;
    public Rigidbody2D SawRB2D;
    public float RotateSpeed;
    public Transform bolt;

    private int direction = 1;



    private void Update()
    {
        PosClamped += direction * Speed * Time.deltaTime;

        Saw.position = new Vector3(Saw.position.x, PosClamped * (MaxBounds - MinBounds) + MinBounds);
        //SawRB2D.MovePosition(new Vector2(SawRB2D.position.x, PosClamped * (MaxBounds - MinBounds) + MinBounds));

        Saw.rotation = Quaternion.Euler(0, 0, Saw.rotation.eulerAngles.z - RotateSpeed * Time.deltaTime);
        bolt.rotation = Quaternion.identity;

        if (direction == 1 && Saw.position.y >= MaxBounds) direction = -1;
        else if (direction == -1 && Saw.position.y <= MinBounds) direction = 1;
    }
}
