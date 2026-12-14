using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempLocker : MonoBehaviour
{
    public Transform TargetBody;
    public float RotationOffset;
    public Vector2 PositionOffset;
    public bool Locked;

    private HingeJoint2D joint;
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Locked)
        {

            rb2d.position = TargetBody.position + new Vector3(PositionOffset.x, PositionOffset.y, 0);
            rb2d.rotation = TargetBody.rotation.eulerAngles.z + RotationOffset;
            rb2d.velocity = Vector2.zero;
            rb2d.angularVelocity = 0;
        }
        else
        {

        }
    }
}
