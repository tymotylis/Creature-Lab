using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecordedAgentController : MonoBehaviour
{
    public float Incline { get; set; } = 0;
    public float GroundAtZero { get; set; } = -3.5f;
    public bool Finished { get { return finished; } }
    public float PlayerSpeed { get; set; } = 1;
    public AgentController MainController { get { return agentController; } }
    public float AnimationTime { get { return animationTime; } }
    public bool NormalizedSpeed { get; set; }
    public Quaternion? AdditionalTranslation { get; set; } = null;
    public float X { get { return curX; } set { curX = value; } }
    public float StartX { get; set; }


    private AgentController agentController;
    private float animationTime;
    private bool running = false;
    private int currentFrame;
    private RecordedMovement curStep;
    private bool finished = true;
    private bool backwards;
    private float curX;
    private bool stopOnFirstFrame;
    private double[] transitionFrame;

    private const float transitionTime = 0.1f;

    void Update()
    {
        if (running)
        {
            finished = true;
            if (NormalizedSpeed) animationTime += Time.deltaTime * PlayerSpeed / Time.timeScale;
            else animationTime += Time.deltaTime * PlayerSpeed;

            if (stopOnFirstFrame && animationTime >= 0) animationTime = 0;

            if (curStep != null) finished = curStep.ReinactFrame(animationTime, StartX, GroundAtZero, Incline, agentController.BodyParts, agentController.Body, ref currentFrame, ref curX, backwards, transitionFrame, transitionTime, additionalTranslation: AdditionalTranslation);

            if (stopOnFirstFrame && animationTime >= 0) finished = true;

        }
    }

    public void Initialize(RecordedMovement startPose, float xPos = 0, bool collidersToTriggers = true)
    {
        agentController = GetComponent<AgentController>();
        agentController.Body.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        if (collidersToTriggers)
        {
            foreach (var col in agentController.Colliders)
                col.isTrigger = true;
        }
        

        running = true;
        curStep = null;

        ResetPos(startPose, false, xPos);
    }

    public void ResetPos(RecordedMovement pose, bool backwards, float? xPos = null)
    {
        int temp = 0;

        if (xPos == null) xPos = curX;
        StartX = (float)xPos;
        //GroundAtZero = 0;
        //Incline = -10;

        curStep = null;
        pose.ReinactFrame(0, (float)xPos, GroundAtZero, Incline, agentController.BodyParts, agentController.Body, ref temp, ref curX, backwards, additionalTranslation: AdditionalTranslation);
    }

    float TotalDiff(RecordedMovement step)
    {
        float dif = 0;
        for (int i = 1; i < step.LastFrame.Length; i++)
        {
            dif += Mathf.Abs((float)step.FirstFrame[i] - (float)step.LastFrame[i]);
        }

        return dif;
    }

    public void Halt()
    {
        if (!stopOnFirstFrame)
            StartAStep(curStep, backwards, stopOnFirstFrame: true);
    }

    public void StartAStep(RecordedMovement step, bool backwards, bool animationChange = true, bool stopOnFirstFrame = false)
    {

        if (animationChange && curStep != null)
        {
            animationTime = -transitionTime;
            transitionFrame = curStep.Frame(currentFrame);
        }
        else
        {
            animationTime = 0;
        }
        currentFrame = 0;
        StartX = curX;


        curStep = step;
        this.backwards = backwards;
        this.stopOnFirstFrame = stopOnFirstFrame;
    }

}
