using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

[System.Serializable]
public class LimbParams
{
    public GameObject Root;
    public bool DieOnContact = false;
    public PhysicsMaterial2D PhysicsMaterial;
    public Vector2 RotationLimits = new Vector2() { x = -90, y = 90 };
    public float JointStrength = 100;
    public float JointSpeed = 300;
    public float mass = 1;
    public float linearDrag = 0.5f;
    public float angularDrag = 0.5f;
}


[System.Serializable]
public struct ColliderList
{
    public List<Collider2D> Colliders;
}



public class LimbController : BodyPart
{
    void Reset()
    {
        BoneChain = new List<LimbParams>(){
             new LimbParams()
         };
    }

    [Tooltip("top down (hip to foot)")]
    public List<LimbParams> BoneChain;

    public override int InputCount { get { return BoneChain.Count; } }
    public override int OutputCount { get { return BoneChain.Count + 1; } }
    public override int PoseParamCount { get { return BoneChain.Count; } }

    [SerializeField, HideInInspector]
    private GameObject[] StaticBoneChain;
    [SerializeField, HideInInspector]
    private Rigidbody2D[] rigidbodies;
    [SerializeField, HideInInspector]
    private HingeJoint2D[] joints;
    [SerializeField, HideInInspector]
    private ColliderList[] dynamicColliders;
    [SerializeField, HideInInspector]
    private ColliderList[] staticColliders;
    [SerializeField, HideInInspector]
    private AgentController agent;
    [SerializeField, HideInInspector]
    private SpriteSkin spriteSkin;
    [SerializeField, HideInInspector]
    private float[] defaultRotations;

    private bool locked = false;
    private float[] lockedAngles;
    private bool touchingGround = false;
    [SerializeField, HideInInspector]
    private bool initialized = false;

    void FixedUpdate()
    {
        if (!initialized) return;

        //assign proper sprite control
        if (Rend != null)
        {
            if (Rend.enabled)
            {
                spriteSkin.enabled = true;

                if (!locked)
                {
                    for (int i = 0; i < BoneChain.Count; i++)
                    {
                        StaticBoneChain[i].transform.rotation = joints[i].transform.rotation; //?
                    }
                }
            }
            else
            {
                spriteSkin.enabled = false;
            }
        }
        

        //check if he's touching the ground
        touchingGround = false;
        for (int j = 0; j < BoneChain.Count; j++)
        {
            if (locked)
            {
                foreach (var coll in staticColliders[j].Colliders)
                {
                    if(coll.IsTouchingLayers())
                    {
                        touchingGround = true;
                        if (BoneChain[j].DieOnContact)
                        {
                            if (agent.CurState != AgentController.AIState.AnimationControlled) agent.CurState = AgentController.AIState.Failed;
                        }
                    }
                }
            }
            else
            {
                foreach (var coll in dynamicColliders[j].Colliders)
                {
                    if (coll.IsTouchingLayers())
                    {
                        touchingGround = true;
                        if (BoneChain[j].DieOnContact)
                        {
                            if(agent.CurState != AgentController.AIState.AnimationControlled) agent.CurState = AgentController.AIState.Failed;
                        }
                    }
                }
            }
        }
    }

    public override void Populate(GameObject body, AgentController agent)
    {
        this.agent = agent;
        //transform.rotation = Quaternion.identity;

        Rend.transform.parent = body.transform;
        spriteSkin = Rend.GetComponent<SpriteSkin>();

        spriteSkin.enabled = false;

        //
        StaticBoneChain = new GameObject[BoneChain.Count];
        defaultRotations = new float[BoneChain.Count];
        for (int i = 0; i < BoneChain.Count; i++)
        {
            StaticBoneChain[i] = BoneChain[i].Root;
            BoneChain[i].Root = Instantiate(BoneChain[i].Root, BoneChain[i].Root.transform.parent);
        }

        //make a static collider version 
        Transform parent = body.transform;
        for (int i = 0; i < BoneChain.Count;i++)
        {
            StaticBoneChain[i].transform.parent = parent;
            defaultRotations[i] = StaticBoneChain[i].transform.localRotation.eulerAngles.z;
            parent = StaticBoneChain[i].transform;
        }

        //make a dynamic version
        staticColliders = new ColliderList[BoneChain.Count];
        dynamicColliders = new ColliderList[BoneChain.Count];
        joints = new HingeJoint2D[BoneChain.Count];
        rigidbodies = new Rigidbody2D[BoneChain.Count];

        Rigidbody2D connection = body.GetComponent<Rigidbody2D>();
        for (int i = 0; i < BoneChain.Count; i++)
        {
            GameObject obj = BoneChain[i].Root;

            //collect colliders
            staticColliders[i].Colliders = new List<Collider2D>();
            dynamicColliders[i].Colliders = new List<Collider2D>();

            dynamicColliders[i].Colliders.AddRange(obj.GetComponentsInChildren<Collider2D>());

            for (int j = 0; j < StaticBoneChain[i].transform.childCount; j++)
            {
                Collider2D coll = StaticBoneChain[i].transform.GetChild(j).GetComponent<Collider2D>();
                if (coll != null) staticColliders[i].Colliders.Add(coll);
            }

            //add and configure a rigidbody
            Rigidbody2D rb = rigidbodies[i] = obj.AddComponent<Rigidbody2D>();

            rb.sharedMaterial = BoneChain[i].PhysicsMaterial;
            rb.mass = BoneChain[i].mass;
            rb.drag = BoneChain[i].linearDrag;
            rb.angularDrag = BoneChain[i].angularDrag;
            rb.gravityScale = PhysicsConfig.GravityScale;

            //add and configure a hingejoint
            HingeJoint2D joint = joints[i] = obj.AddComponent<HingeJoint2D>();

            joint.connectedBody = connection;
            joint.autoConfigureConnectedAnchor = false;
            if (i == 0) joint.connectedAnchor = transform.localPosition;
            else joint.connectedAnchor = joint.GetComponent<Rigidbody2D>().position - connection.position;
            joint.autoConfigureConnectedAnchor = true;
            joint.motor = new JointMotor2D() { maxMotorTorque = BoneChain[i].JointStrength, motorSpeed = 0 };
            joint.limits = new JointAngleLimits2D() { min = BoneChain[i].RotationLimits.x, max = BoneChain[i].RotationLimits.y };

            connection = rigidbodies[i];
        }

        initialized = true;
    }

    public override double[] GetOutputValues()
    {
        double[] returns = new double[OutputCount];
        
        returns[0] = touchingGround ? 1.0 : 0.0;

        //rotation
        for (int i = 0; i < BoneChain.Count; i++)
        {
            float rotHere;

            if (locked)
            {
                rotHere = lockedAngles[i];
            }
            else
            {
                rotHere = joints[i].jointAngle;
            }

            returns[i + 1] = Angle2Clamp(rotHere, i);
        }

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
        for (int i = 0; i < BoneChain.Count; i++)
        {
            float rotHere;

            if (locked)
            {
                rotHere = lockedAngles[i];
            }
            else
            {
                rotHere = joints[i].jointAngle;
            }

            returns[i] = Angle2Clamp(rotHere, i);
        }

        return returns;
    }

    public override void SetInputValues(double[] inputValues)
    {
        if (locked)
        {
            Unlock();
        }

        for (int i = 0; i < BoneChain.Count; i++)
        {
            JointMotor2D newMotor = new JointMotor2D
            {
                motorSpeed = (float)(inputValues[i] * 2 - 1) * BoneChain[i].JointSpeed,
                maxMotorTorque = BoneChain[i].JointStrength,
            };
            joints[i].motor = newMotor; //?
        }
        
    }

    public override void SetPoseInputs(double[] inputValues)
    {
        Lock(inputValues);
    }

    public override void HeadTowardsPose(double[] inputValues)
    {
        double[] currentAngles = GetPoseOutputs();

        for (int i = 0; i < BoneChain.Count; i++)
        {
            float motorSpeed = PhysicsConfig.HeadTowardsPoseScalar * (float)(Clamp2Angle(inputValues[i], i) - Clamp2Angle(currentAngles[i], i)) / Time.fixedDeltaTime;
            if (motorSpeed < -BoneChain[i].JointSpeed) motorSpeed = -BoneChain[i].JointSpeed;
            else if (motorSpeed > BoneChain[i].JointSpeed) motorSpeed = BoneChain[i].JointSpeed;

            JointMotor2D motorek = new JointMotor2D
            {
                motorSpeed = motorSpeed,
                maxMotorTorque = BoneChain[i].JointStrength
            };
            joints[i].motor = motorek; //?
        }
    }

    private void Lock(double[] vals)
    {
        lockedAngles = new float[vals.Length];
        for (int i = 0; i < vals.Length; i++)
            lockedAngles[i] = Clamp2Angle(vals[i], i);

        if (!locked)
        {
            foreach(var colls in dynamicColliders)
                foreach(var coll in colls.Colliders)
                    coll.gameObject.SetActive(false);
            foreach (var inst in StaticBoneChain)
                inst.SetActive(true);
            foreach (var rb2d in rigidbodies)
                rb2d.mass = 0;
        }

        for (int i = 0; i < BoneChain.Count; i++)
        {
            float angle = lockedAngles[i];

            StaticBoneChain[i].transform.localRotation = Quaternion.Euler(0, 0, defaultRotations[i] - angle);

            JointAngleLimits2D newLimits = new JointAngleLimits2D();
            newLimits.min = angle;
            newLimits.max = angle;
            joints[i].limits = newLimits;

        }

        locked = true;
    }

    private void Unlock()
    {
        if (locked)
        {
            foreach (var colls in dynamicColliders)
                foreach (var coll in colls.Colliders)
                    coll.gameObject.SetActive(true);
            foreach (var inst in StaticBoneChain)
                inst.SetActive(false);

            for (int i = 0; i < BoneChain.Count; i++)
            {
                joints[i].limits = new JointAngleLimits2D() { min = BoneChain[i].RotationLimits.x, max = BoneChain[i].RotationLimits.y };
                rigidbodies[i].mass = BoneChain[i].mass;
            }
        }

        locked = false;
    }

    private float Clamp2Angle(double clamp, int ind)
    {
        Vector2 limits = BoneChain[ind].RotationLimits;

        double angle = clamp * Mathf.Abs(limits.x - limits.y);
        angle += limits.x;

        return (float)angle;
    }

    private float Angle2Clamp(float angle, int ind)
    {
        Vector2 limits = BoneChain[ind].RotationLimits;

        float clamp = angle - limits.x;
        clamp /= Mathf.Abs(limits.x - limits.y);

        return clamp;
    }
}
