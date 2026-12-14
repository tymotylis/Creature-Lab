using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JointController : BodyPart
{
    public GameObject StaticPrefab;
    public GameObject StaticInstance;

    public override int InputCount { get { return 1; } }
    public override int OutputCount { get { return 2; } }
    public override int PoseParamCount { get { return 1; } }

    private HingeJoint2D joint;
    private Collider2D coll;
    private SpriteRenderer sprite;
    private Rigidbody2D rb2d;
    private JointAngleLimits2D regularLimits;
    private bool locked = false;
    private float lockedAngle;
    private bool initialized = false;

    private const float maxJointSpeed = 300;

    private SpriteRenderer rend;
    void Init()
    {
        rend = transform.GetChild(0).GetComponent<SpriteRenderer>();
        coll = transform.GetChild(0).GetComponent<Collider2D>();
        sprite = transform.GetChild(0).GetComponent<SpriteRenderer>();
        joint = GetComponent<HingeJoint2D>();
        rb2d = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!initialized) Init();
    }

    public override void Populate(GameObject body, AgentController agent)
    {
        StaticInstance = Instantiate(StaticPrefab, body.transform);
        StaticInstance.transform.localPosition = transform.localPosition;
    }

    public override double[] GetOutputValues()
    {
        if (!initialized) Init();

        double[] returns = new double[OutputCount];
        returns[0] = coll.IsTouchingLayers() ? 1.0 : 0.0;

        //rotation
        returns[1] = (CurRotation() + 90) / 180;
        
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
        if (!initialized) Init();

        double[] returns = new double[PoseParamCount];

        //rotation
        returns[0] = (CurRotation() + 90) / 180;

        return returns;
    }

    public override void SetInputValues(double[] inputValues)
    {
        if (!initialized) Init();

        if (locked)
        {
            Unlock();
        }

        joint.useMotor = true;
        JointMotor2D newMotor = joint.motor;
        newMotor.motorSpeed = (float)(inputValues[0] * 2 - 1) * maxJointSpeed;

        joint.motor = newMotor;
    }

    public override void SetPoseInputs(double[] inputValues)
    {
        if (!initialized) Init();

        Lock((float)inputValues[0] * 180f - 90f);
    }

    public override void HeadTowardsPose(double[] inputValues)
    {
        if (!initialized) Init();

        /*if (!locked)
            regularLimits = MyJoint.limits;
        locked = true;

        JointAngleLimits2D limit = new JointAngleLimits2D();
        limit.min = limit.max = (float)inputValues[0] * 180f - 90f;
        MyJoint.limits = limit;*/
        float currentAngle = CurRotation();
        float desiredAngle = (float)inputValues[0] * 180f - 90f;


        if (Mathf.Abs((float)currentAngle - (float)desiredAngle) < 0.05)
        {
            Lock(desiredAngle);
        }
        else
        {
            JointMotor2D newMotor = joint.motor;
            newMotor.motorSpeed = (desiredAngle - currentAngle) / Time.fixedDeltaTime;
            if (newMotor.motorSpeed > maxJointSpeed) newMotor.motorSpeed = maxJointSpeed;
            else if (newMotor.motorSpeed < -maxJointSpeed) newMotor.motorSpeed = -maxJointSpeed;
            joint.motor = newMotor;
        }
    }

    

    private void Lock(float angle)
    {
        if (!locked)
        {
            //DynamicJoint.SetActive(false);
            coll.enabled = false;
            //sprite.enabled = false;
            StaticInstance.SetActive(true);
            //rb2d.mass = 0;

            if (locked)
            {
                JointMotor2D newMotor = joint.motor;
                newMotor.motorSpeed = 0;
                joint.motor = newMotor;
            }
        }

        StaticInstance.transform.localRotation = Quaternion.Euler(0, 0, -angle);

        JointAngleLimits2D newLimits = new JointAngleLimits2D();
        newLimits.min = angle;
        newLimits.max = angle;
        joint.limits = newLimits;

        lockedAngle = angle;
        locked = true;
    }

    private void Unlock()
    {
        if (locked)
        {
            //DynamicJoint.SetActive(true);
            coll.enabled = true;
            //sprite.enabled = true;
            StaticInstance.SetActive(false);
            rb2d.mass = 1;

            JointAngleLimits2D newLimits = new JointAngleLimits2D();
            newLimits.min = -90;
            newLimits.max = 90;
            joint.limits = newLimits;
        }

        locked = false;
    }

    private float CurRotation()
    {
        if (locked)
        {
            return lockedAngle;
        }
        else
        {
            float rot = joint.jointAngle;
            return rot;
        }
    }
}
