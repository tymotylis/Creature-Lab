using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderJointController : BodyPart
{
    public Collider2D MyCollider;
    public HingeJoint2D MyJoint;
    public SliderJoint2D MySlider;
    //public float MesaurableAngVel = 360;

    public float MaxJointSpeed = 300;
    public float MaxSliderSpeed = 1;

    public override int InputCount { get { return 2; } }
    public override int OutputCount { get { return 3; } }
    public override int PoseParamCount { get { return 2; } }


    private JointAngleLimits2D defJointLimits;
    private JointTranslationLimits2D defSliderLimits;
    private bool locked = false;

    private bool defSet = false;

    void SetDefaults()
    {
        defJointLimits = new JointAngleLimits2D
        {
            min = MyJoint.limits.min,
            max = MyJoint.limits.max
        };

        defSliderLimits = new JointTranslationLimits2D
        {
            min = MySlider.limits.min,
            max = MySlider.limits.max
        };

        defSet = true;
    }

    public override double[] GetOutputValues()
    {
        double[] returns = new double[OutputCount];
        returns[0] = MyCollider.IsTouchingLayers() ? 1.0 : 0.0;

        //joint
        float rot = MyJoint.jointAngle + 90;
        rot /= 180f;
        if (rot < 0) rot = 0;
        if (rot > 1) rot = 1;
        returns[1] = rot;

        //slider
        float str = MySlider.jointTranslation;
        returns[2] = 1 - str;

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

    public override void SetInputValues(double[] inputValues)
    {
        if (locked) Unlock();

        //joint
        JointMotor2D jointMotor = MyJoint.motor;
        jointMotor.motorSpeed = (float)(inputValues[0] * 2 - 1) * MaxJointSpeed;

        MyJoint.motor = jointMotor;

        //slider
        JointMotor2D sliderMotor = MyJoint.motor;
        sliderMotor.motorSpeed = (float)(inputValues[1] * 2 - 1) * MaxSliderSpeed;

        MySlider.motor = sliderMotor;
    }

    public override void SetPoseInputs(double[] inputValues)
    {
        if (!locked)
        {
            if (!defSet)
                SetDefaults();

            locked = true;
        }

        //joint
        JointAngleLimits2D jointLimits = new JointAngleLimits2D();
        jointLimits.min = jointLimits.max = (float)inputValues[0] * 180f - 90f;
        MyJoint.limits = jointLimits;

        //slider
        JointTranslationLimits2D sliderLimits = new JointTranslationLimits2D();
        sliderLimits.min = sliderLimits.max = 0;// 1f - (float)inputValues[1];
        MySlider.limits = sliderLimits;

        MySlider.connectedAnchor = new Vector2(0, 1f - (float)inputValues[1]);
    }

    public override void HeadTowardsPose(double[] inputValues)
    {
        if (locked) Unlock();

        //joint
        float desiredAngle = (float)inputValues[0] * 180f - 90f;
        float currentAngle = MyJoint.jointAngle;

        JointMotor2D newJointMotor = MyJoint.motor;
        newJointMotor.motorSpeed = (desiredAngle - currentAngle) / Time.fixedDeltaTime;
        if (newJointMotor.motorSpeed > MaxJointSpeed) newJointMotor.motorSpeed = MaxJointSpeed;
        else if (newJointMotor.motorSpeed < -MaxJointSpeed) newJointMotor.motorSpeed = -MaxJointSpeed;

        MyJoint.motor = newJointMotor;

        //slider
        float desiredTrans = (float)inputValues[1];
        float currentTrans = 1 - MySlider.jointTranslation;

        JointMotor2D newSliderMotor = MySlider.motor;
        newSliderMotor.motorSpeed = (currentTrans - desiredTrans) / Time.fixedDeltaTime;

        if (newSliderMotor.motorSpeed > MaxSliderSpeed) newSliderMotor.motorSpeed = MaxSliderSpeed;
        else if (newSliderMotor.motorSpeed < -MaxSliderSpeed) newSliderMotor.motorSpeed = -MaxSliderSpeed;

        MySlider.motor = newSliderMotor;
    }

    private void Unlock()
    {
        MyJoint.limits = defJointLimits;
        MyJoint.useMotor = true;

        MySlider.limits = defSliderLimits;
        MySlider.useMotor = true;
        MySlider.connectedAnchor = new Vector2(0, 0);

        locked = false;
    }
}
