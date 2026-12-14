using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdvLegController : BodyPart
{
    public float outAngle;
    public float outExt;
    public bool outTouch;

    public Transform UpperJoint;
    public Transform LowerJoint;
    public float MaxJointSpeed = 300;
    public Collider2D[] Colliders;

    public override int InputCount { get { return inputCount; } }
    public override int OutputCount { get { return outputCount; } }

    public override int PoseParamCount => throw new System.NotImplementedException();

    private const int inputCount = 2;
    private const int outputCount = 3;

    public float extension = 0.5f;
    public float angle = 0.5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        float lowerChange = (extension - 0.5f) * 2 * Time.fixedDeltaTime * MaxJointSpeed;
        float curLower = LowerJoint.localRotation.eulerAngles.z;
        float lowerDest = curLower + lowerChange;

        if (lowerDest < 180 && lowerDest > 0)
        {
            if (Mathf.Abs(180 - curLower) < 90)
                lowerDest = 180;
            else
                lowerDest = 0 ;
        }
        lowerChange = lowerDest - curLower;

        //
        float upperChange = (-lowerChange / 2) + (angle - 0.5f) * 2 * Time.fixedDeltaTime * MaxJointSpeed;
        float curUpper = UpperJoint.localRotation.eulerAngles.z;
        float upperDest = curUpper + upperChange;

        if (upperDest < 270 && upperDest > 90)
        {
            if (Mathf.Abs(270 - curUpper) < 90)
                upperDest = 270;
            else
                upperDest = 90;
        }

        UpperJoint.localRotation = Quaternion.Euler(0, 0, upperDest);
        LowerJoint.localRotation = Quaternion.Euler(0, 0, lowerDest);

        //if (UpperJoint.localRotation.eulerAngles.z + upperChange < 270) upperChange = 270 - UpperJoint.localRotation.eulerAngles.z;
        //if (UpperJoint.localRotation.eulerAngles.z + upperChange > 90) upperChange = 90 - UpperJoint.localRotation.eulerAngles.z;

        //UpperJoint.transform.localRotation = Quaternion.Euler(0, 0, ((Angle - 0.5f) * 2 * 90) + ((1 - Extension) * 90));
        //LowerJoint.transform.localRotation = Quaternion.Euler(0, 0, -(2 * ((1 - Extension) * 90)));
    }

    public override void SetInputValues(double[] inputValues)
    {
        angle = (float)inputValues[0];
        extension = (float)inputValues[1];
        //MyJoint.useMotor = true;

        //JointMotor2D newMotor = MyJoint.motor;
        //newMotor.motorSpeed = (float)(inputValues[0] * 2 - 1) * MaxJointSpeed;

        //MyJoint.motor = newMotor;
    }

    public override double[] GetOutputValues()
    {
        double[] returns = new double[outputCount];

        //touching the ground ?
        bool touching = false;

        foreach(var col in Colliders)
        {
            if (col.IsTouchingLayers()) touching = true;
        }

        returns[0] = touching ? 1.0 : 0.0;
        outTouch = touching;
        //angle


        float extAngle = (LowerJoint.localRotation.eulerAngles.z - 180.0f) % 360.0f; //0 to 180
        if (extAngle < 0) extAngle += 360.0f;
        float fixAngle = (180.0f - extAngle) / 2.0f; //0 to 90

        float upperAngle = (UpperJoint.localRotation.eulerAngles.z - 270.0f) % 360.0f; //0 to 180
        if (upperAngle < 0) upperAngle += 360.0f;

        returns[1] = (upperAngle - fixAngle + 90.0f) / 270.0f;
        outAngle = (float)returns[1];
        //if (returns[1] < 0 || returns[1] > 1)
         //   Debug.Log("up" + returns[1] + " " + UpperJoint.localRotation.eulerAngles.z + " " + LowerJoint.localRotation.eulerAngles.z + " " + upperAngle + " " + fixAngle);

        //extension
        returns[2] = extAngle / 180.0f;
        outExt = (float)returns[2];

        //if (returns[2] < 0 || returns[2] > 1)
         //   Debug.Log("low" + returns[2] + " " + UpperJoint.localRotation.eulerAngles.z + " " + LowerJoint.localRotation.eulerAngles.z);

        return returns;
    }

    public override void SetPoseInputs(double[] inputValues)
    {
        throw new System.NotImplementedException();
    }
}
