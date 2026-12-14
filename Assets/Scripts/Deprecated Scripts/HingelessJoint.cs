using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HingelessJoint : BodyPart
{
    public Collider2D MyCollider;
    public float MesaurableAngVel = 360;

    public float MaxJointSpeed = 90;

    public override int InputCount { get { return 1; } }
    public override int OutputCount { get { return 2; } }
    public override int PoseParamCount { get { return 1; } }


    private float motorSpeed;

    private SpriteRenderer rend;
    void Start()
    {
        rend = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        float curRot = transform.localRotation.eulerAngles.z;
        if (curRot >= 270) curRot -= 360;

        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(curRot + Time.fixedDeltaTime * motorSpeed, -90, 90));
        //
    }

    public override double[] GetOutputValues()
    {
        double[] returns = new double[OutputCount];
        returns[0] = MyCollider.IsTouchingLayers() ? 1.0 : 0.0;

        //rotation
        float rot = transform.localRotation.eulerAngles.z;
        if (rot >= 270) rot -= 360;
        rot += 90;
        rot /= 180;

        if (rot < 0) rot = 0;
        if (rot > 1) rot = 1;
        returns[1] = rot;

        //if (rend != null)   
         //   rend.color = new Color((float)returns[1], (float)returns[1], (float)returns[1]);

        //angular velocity
        /*float angVelocity = MyRigidBody.angularVelocity;

        if (angVelocity < -MesaurableAngVel) angVelocity = -MesaurableAngVel;
        if (angVelocity > MesaurableAngVel) angVelocity = MesaurableAngVel;
        angVelocity = (angVelocity + MesaurableAngVel) / (2 * MesaurableAngVel);

        returns[2] = angVelocity;*/

        //returns[1] = myRigidBody.velocity.x;
        //returns[2] = myRigidBody.velocity.y;
        //returns[3] = myRigidBody.angularVelocity;

        return returns;
    }

    public override double[] GetPoseOutputs()
    {
        double[] returns = new double[PoseParamCount];

        //rotation
        float rot = transform.localRotation.eulerAngles.z;
        if (rot >= 270) rot -= 360;
        rot += 90;
        rot /= 180;

        if (rot < 0) rot = 0;
        if (rot > 1) rot = 1;
        returns[0] = rot;

        return returns;
    }

    public override void SetInputValues(double[] inputValues)
    {
        motorSpeed = (float)(inputValues[0] * 2 - 1) * MaxJointSpeed;
    }

    public override void SetPoseInputs(double[] inputValues)
    {
        double rot = inputValues[0];
        rot *= 180;
        rot -= 90;

        motorSpeed = 0;

        transform.localRotation = Quaternion.Euler(0, 0, (float)rot);
    }

    public override void HeadTowardsPose(double[] inputValues)
    {
        /*if (!locked)
            regularLimits = MyJoint.limits;
        locked = true;

        JointAngleLimits2D limit = new JointAngleLimits2D();
        limit.min = limit.max = (float)inputValues[0] * 180f - 90f;
        MyJoint.limits = limit;*/
        double current = GetPoseOutputs()[0];

        float change = (float)inputValues[0] - (float)current;

        /*if (Mathf.Abs(change) < 0.0001)
        {
            SetPoseInputs(inputValues);
        }*/
        //else
       // {
            motorSpeed = (change * 180) / Time.fixedDeltaTime;
            if (motorSpeed > MaxJointSpeed) motorSpeed = MaxJointSpeed;
            else if (motorSpeed < -MaxJointSpeed) motorSpeed = -MaxJointSpeed;
       // }
    }
}
