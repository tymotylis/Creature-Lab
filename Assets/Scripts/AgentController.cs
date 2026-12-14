using UnityEngine;
using System.Collections;
using SharpNeat.Phenomes;
using System.Collections.Generic;
using System.Linq;


public class AgentController : UnitController
{
    public SpriteRenderer[] sprites;
    public BodyPart[] BodyParts;
    public Collider2D[] Colliders;
    public Transform Body;
    public Rigidbody2D MainRigidBody;
    public Bounds StartBounds;

    public AIState CurState { get; set; }
    public CameraController CameraController { get; set; }
    public RecordedMovement MyStep { get; set; }
    //public bool GoingBackwards { get; set; }
    public double[] PoseStatics { get; set; }
    public Bounds MyBounds { get { return myBounds; } }
    public TrainingType TrainingType { get; set; }
    

    /*

        private double maxJumpHeight;
        private double floorHeight;*/

    public enum AIState
    { AnimationControlled, InitialStabilization, Moving, ReturningToInitial, Finished, Failed }


    private IBlackBox box;
    private float dieTime;
    private bool caneraLog = false;
    private float movingStopTime;
    private float stabilizedFor = 0;
    private float timeInAir = 0;
    private Bounds myBounds;
    private float startTime;


    // Use this for initialization
    void Start()
    {
        //use Activate() instead
    }

    void Update()
    {
        if (CurState == AIState.Finished || CurState == AIState.Failed) return;

        RecalcBounds();
        if (caneraLog && myBounds != new Bounds()) CameraController.Log(myBounds);
    }

    void FixedUpdate()
    {
        if (CurState == AIState.Finished || CurState == AIState.Failed || CurState == AIState.AnimationControlled) return;

        RecalcBounds();
        //flew too close to the sun
        if (Body.position.y > PhysicsConfig.MaxHeight) CurState = AIState.Failed;

        //memento mori
        if (Time.time >= dieTime) CurState = AIState.Finished;

        //record some data
        if (CurState == AIState.Moving || CurState == AIState.ReturningToInitial)
        {
            MyStep.AddFrame(Body, BodyParts, myBounds);

            if (myBounds.min.y > PhysicsConfig.FloorHeight + 0.05) timeInAir += Time.deltaTime;
        }

        //collect bodypart outputs
        ISignalArray inputArr = box.InputSignalArray;
        CollectOutputs(ref inputArr, myBounds);

        //control the movement based on current state
        if (CurState == AIState.InitialStabilization)
        {
            CheckStabilization(inputArr, 0);

            if (stabilizedFor >= PhysicsConfig.StabilizationTime)
            {
                movingStopTime = Time.time + (float)(box.StaticGenes[0] * PhysicsConfig.MaxWalkTime);
                MyStep = new RecordedMovement(Body, BodyParts, PhysicsConfig.FloorHeight, PhysicsConfig.MaxHeight);

                //if (body != null) body.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
                CurState = AIState.Moving;
            }
        }
        else if (CurState == AIState.Moving)
        {
            box.Activate();
            AssignInputs(box.OutputSignalArray);

            if (Time.time >= movingStopTime)
            {
                CurState = AIState.ReturningToInitial;
                stabilizedFor = 0;
                dieTime = Mathf.Min(dieTime, Time.time + PhysicsConfig.MaxStabilizationTime);
                //body.color = new Color(1, 1, 1);
            }
        }
        else if (CurState == AIState.ReturningToInitial)
        {
            Pose(false);

            CheckStabilization(inputArr, PhysicsConfig.EndVelocityTolerance);

            if (stabilizedFor >= PhysicsConfig.StabilizationTime)
            {
                if (MyStep.BegginingAndEndMatch())
                {
                    CurState = AIState.Finished;
                }
            }
        }
    }

    private void CheckStabilization(ISignalArray inputArr, float tolerance)
    {
        //float tolerance = 0.001f;
        bool stabilized = true;

        for (int j = 2; j < 5; j++)
        {
            if (Mathf.Abs((float)inputArr[j] - 0.5f) > tolerance) stabilized = false;
        }

        if (stabilized)
        {
            stabilizedFor += Time.fixedDeltaTime;
        }
        else
        {
            stabilizedFor = 0;
        }
    }

    public int GetStaticInputCount()
    {
        int c = 0;
        foreach (var it in BodyParts)
        {
            c += it.PoseParamCount;
        }

        return c;
    }

    public int GetInputCount()
    {
        int c = 0;
        foreach (var it in BodyParts)
        {
            c += it.InputCount;
        }

        return c;
    }

    public int GetOutputCount()
    {
        int c = 0;
        foreach (var it in BodyParts)
        {
            c += it.OutputCount;
        }

        return c;
    }

    public override void Stop()
    {
        CurState = AIState.Failed;
        Debug.LogError("wot m8");
    }

    public override void Activate(IBlackBox box)
    {
        this.box = box;

        dieTime = Time.time + 2 * PhysicsConfig.MaxStabilizationTime + PhysicsConfig.MaxWalkTime;
        /*if (PhysicsConfig.MaxSimulationTime != 0)
        {
            dieTime = Time.time + PhysicsConfig.MaxSimulationTime;
        }*/

        CurState = AIState.InitialStabilization;

        startTime = Time.time;
        Pose(true);
    }

    private void Pose(bool snapToPose)
    {
        //double[] poseParams = GoingBackwards ? PoseStatics : box.StaticGenes;
        //int startInd = GoingBackwards ? 3 : 1;
        double[] poseParams = box.StaticGenes;
        int startInd = 1;

        foreach (var it in BodyParts)
        {
            int c = it.PoseParamCount;
            double[] vals = new double[c];

            for (int j = 0; j < c; j++)
            {
                vals[j] = poseParams[startInd];
                startInd++;
            }

            if (snapToPose)
                it.SetPoseInputs(vals);
            else
                it.HeadTowardsPose(vals);
        }
    }

    public override float GetFitness()
    {
        if (MyStep == null || MyStep.FrameCount == 0) return 0;

        bool failed = MyStep.FinishRecording(Body, TrainingType == TrainingType.Walking);

        if (failed) CurState = AIState.Failed;
        if (MyStep.Duration <= 0) CurState = AIState.Failed;
        if (timeInAir / MyStep.Duration > PhysicsConfig.AllowedPortionInAir && TrainingType == TrainingType.Walking) CurState = AIState.Failed;

        //assign points
        float points = 0;

        if (CurState == AIState.Finished) points += 10;

        //if (GoingBackwards && MyStep.AverageSpeed < 0) points -= MyStep.AverageSpeed;
        //else if (!GoingBackwards && MyStep.AverageSpeed > 0) points += MyStep.AverageSpeed;
        if (TrainingType == TrainingType.Walking && MyStep.AverageSpeed > 0) points += MyStep.AverageSpeed;
        else if (TrainingType == TrainingType.Jumping) points += MyStep.MaxOffTheGround.Item2;

        if (CurState == AIState.Failed && points > 10) points = 10;

        //Debug.Log(points);
        return points;
    }

    public void Show(float opacity = 1, bool ghostLayer = false, bool cameraLog = true)
    {
        foreach (var sprite in sprites)
        {
            if (sprite != null)
            {
                sprite.enabled = true;
                sprite.color -= new Color(0, 0, 0, 1 - opacity);
                if (ghostLayer) sprite.sortingLayerName = "Ghost";
            }
        }
        this.caneraLog = cameraLog;
    }

    public void RecalcBounds()
    {
        myBounds = new Bounds();
        for (int i = 1; i < Colliders.Length; i++)
        {
            if (Colliders[i] != null && Colliders[i].isActiveAndEnabled)
            {
                if (myBounds == new Bounds()) myBounds = Colliders[i].bounds;
                else myBounds.Encapsulate(Colliders[i].bounds);
            }
        }
    }

    private void CollectOutputs(ref ISignalArray arr, Bounds bounds)
    {
        int i = 0;
        arr[i] = ((bounds.min.y - PhysicsConfig.FloorHeight) / (PhysicsConfig.MaxHeight - PhysicsConfig.FloorHeight));
        i++;

        foreach (var it in BodyParts)
        {
            double[] outputs = it.GetOutputValues();
            for (int j = 0; j < it.OutputCount; j++)
            {
                arr[i] = outputs[j];

                i++;
            }

            if (it is BasicTorso)
            {
                if (outputs[0] == 1.0) CurState = AIState.Failed;
            }
        }
    }

    private void AssignInputs(ISignalArray arr)
    {
        int i = 0;
        foreach (var it in BodyParts)
        {
            int c = it.InputCount;
            double[] vals = new double[c];

            for (int j = 0; j < c; j++)
            {
                vals[j] = arr[i];
                i++;
            }

            it.SetInputValues(vals);
        }
    }
}
