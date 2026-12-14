using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[Serializable]
public class RecordedMovement
{
    public float Duration { get; set; }
    public float AverageSpeed { get { return TotalHorizontalDistance / Duration; } }
    public float TotalHorizontalDistance { get; set; }
    public (float, float) MaxOffTheGround { get { return maxOffTheGround; } }
    public int FrameCount { get; set; }
    public RecordedStepState CurrentState { get; set; }
    public double[] LastFrame { get { return lastFrame; } }
    public double[] FirstFrame { get { return firstFrame; } }

    private List<Tuple<float, double[]>> frames;
    private Tuple<float, double[]>[] cookedFrames;
    private double[] lastFrame;
    private double[] firstFrame;
    private int numOfCookedFrames;
    private (float, float) maxOffTheGround; //when, how high

    private readonly int poseParamCount;
    private readonly (float, float) startTorsoPos;
    private readonly float startTime;
    //private readonly Transform torsoTransform;
    //private readonly BodyPart[] bodyParts;

    private Tuple<float, float> xMoveLimits = Tuple.Create(-200.0f, 1000.0f);
    private Tuple<float, float> heightLimits = Tuple.Create(-10.0f, 10.0f);

    public enum RecordedStepState
    {
        Recording,
        Recorded
    }

    public RecordedMovement(Transform torsoTransform, BodyPart[] bodyParts, float groundLevel, float maxHeight)
    {
        heightLimits = Tuple.Create(groundLevel, maxHeight);

        poseParamCount = 3;
        foreach (var part in bodyParts)
            poseParamCount += part.PoseParamCount;

        maxOffTheGround = (0, 0);
        startTorsoPos = (torsoTransform.position.x, torsoTransform.position.y);
        startTime = Time.time;
        CurrentState = RecordedStepState.Recording;
        frames = new List<Tuple<float, double[]>>();
        FrameCount = 0;
    }

    public void AddFrame(Transform torsoTransform, BodyPart[] bodyParts, Bounds bounds)
    {
        float offTheGround = bounds.min.y - heightLimits.Item1;
        if (offTheGround > maxOffTheGround.Item2)
        {
            maxOffTheGround =(Time.time - startTime, offTheGround);

        }

        if (CurrentState == RecordedStepState.Recorded)
        {
            Debug.LogError("wrongful AddFrame Call!");
            return;
        }

        double[] poseData = ReadCurrentPos(torsoTransform, bodyParts);

        frames.Add(new Tuple<float, double[]>(Time.time - startTime, poseData));
        FrameCount++;
    }

    public double[] ReadCurrentPos(Transform torsoTransform, BodyPart[] bodyParts)
    {
        double[] poseData = new double[poseParamCount];

        poseData[0] = (double)(torsoTransform.position.x - startTorsoPos.Item1 - xMoveLimits.Item1) / (double)Mathf.Abs(xMoveLimits.Item1 - xMoveLimits.Item2);
        poseData[1] = (double)(torsoTransform.position.y - heightLimits.Item1) / (double)Mathf.Abs(heightLimits.Item1 - heightLimits.Item2);
        poseData[2] = (double)(torsoTransform.rotation.eulerAngles.z / 360.0);

        int i = 3;

        foreach (var it in bodyParts)
        {
            double[] outputs = it.GetPoseOutputs(); //
            for (int j = 0; j < it.PoseParamCount; j++)
            {
                poseData[i] = outputs[j];
                i++;
            }
        }

        for (i = 0; i < poseParamCount; i++)
        {
            if (poseData[i] < 0 || poseData[i] > 1)
            {
                //Debug.Log("pose data " + i + " = " + poseData[i]);

                if (poseData[i] < 0) poseData[i] = 0;
                else poseData[i] = 1;
            }
        }

        return poseData;
    }

    public bool BegginingAndEndMatch()
    {
        return FramesMatch(0, frames.Count - 1);
    }

    public bool FramesMatch(int a, int b)
    {
        double[] aData = frames[a].Item2;
        double[] bData = frames[b].Item2;

        bool match = true;
        for (int j = 1; j < bData.Length; j++) if (Mathf.Abs((float)bData[j] - (float)aData[j]) > PhysicsConfig.EndOrientationTolerance) match = false;

        return match;
    }

    private bool VelocityMatches(int frameA, int frameB)
    {
        float[] aVelocities = { 0.5f, 0.5f, 0.5f };
        float[] bVelocities = { 0.5f, 0.5f, 0.5f };

        for (int i = 0; i < 2; i++)
        {
            int frame;
            if (i == 0) frame = frameA;
            else frame = frameB;

            if (frame != 0)
            {
                float timeDelta = frames[frame].Item1 - frames[frame - 1].Item1;

                float velocityX = (float)(frames[frame].Item2[0] - frames[frame - 1].Item2[0]) / timeDelta;
                if (velocityX < -PhysicsConfig.MesaurableVel) velocityX = -PhysicsConfig.MesaurableVel;
                if (velocityX > PhysicsConfig.MesaurableVel) velocityX = PhysicsConfig.MesaurableVel;
                velocityX = (velocityX + PhysicsConfig.MesaurableVel) / (2 * PhysicsConfig.MesaurableVel);

                //velocity y
                float velocityY = (float)(frames[frame].Item2[1] - frames[frame - 1].Item2[1]) / timeDelta;
                if (velocityY < -PhysicsConfig.MesaurableVel) velocityY = -PhysicsConfig.MesaurableVel;
                if (velocityY > PhysicsConfig.MesaurableVel) velocityY = PhysicsConfig.MesaurableVel;
                velocityY = (velocityY + PhysicsConfig.MesaurableVel) / (2 * PhysicsConfig.MesaurableVel);

                //angular velocity
                float angVelocity = (float)(frames[frame].Item2[2] - frames[frame - 1].Item2[2]) / timeDelta;

                if (angVelocity < -PhysicsConfig.MesaurableAngVel) angVelocity = -PhysicsConfig.MesaurableAngVel;
                if (angVelocity > PhysicsConfig.MesaurableAngVel) angVelocity = PhysicsConfig.MesaurableAngVel;
                angVelocity = (angVelocity + PhysicsConfig.MesaurableAngVel) / (2 * PhysicsConfig.MesaurableAngVel);

                if (i == 0) aVelocities = new float[]{ velocityX, velocityY, angVelocity};
                else bVelocities = new float[]{ velocityX, velocityY, angVelocity};
            }
        }

        //Debug.Log("Rec Velocity: " + bVelocities[0] + ":" + bVelocities[1] + ":" + bVelocities[2]);
        bool matches = true;
        for (int i = 0; i < 3; i++)
        {
            if (Mathf.Abs(aVelocities[i] - bVelocities[i]) > PhysicsConfig.EndVelocityTolerance) matches = false;
        }
        return matches;
    }

    public bool FinishRecording(Transform torsoTransform, bool walking)
    {
        if (CurrentState == RecordedStepState.Recorded)
        {
            Debug.LogError("wrongful FinishRecording Call!");
            return true;
        }

        

        //find the best place to cut up the animation
        int bestStartFrame = 0;
        int bestEndFrame = frames.Count - 1;
        float bestFramesVelocity = -1;

        /*if (walking)
        {
            int minFrames = 20;
            for (int start = 0; start <=0 frames.Count - minFrames; start++)
            {
                for (int end = start + minFrames; end < frames.Count; end++)
                {
                    if (FramesMatch(start, end) && VelocityMatches(start, end))
                    {
                        float velocity = (float)(frames[end].Item2[0] - frames[start].Item2[0]) / (frames[end].Item1 - frames[start].Item1);

                        if (velocity > bestFramesVelocity)
                        {
                            bestFramesVelocity = velocity;
                            bestEndFrame = end;
                            bestStartFrame = start;
                        }
                    }
                }
            }
        }*/


        //copy the frames to a cooked array
        bool failed = !FramesMatch(bestStartFrame, bestEndFrame);
        numOfCookedFrames = bestEndFrame - bestStartFrame + 1;
        cookedFrames = new Tuple<float, double[]>[numOfCookedFrames];

        float timeAtStart = (float)frames[bestStartFrame].Item1;
        float xAtStart = (float)frames[bestStartFrame].Item2[0] - ((float)(-xMoveLimits.Item1) / Mathf.Abs(xMoveLimits.Item1 - xMoveLimits.Item2));

        for (int i = 0; i < cookedFrames.Length; i++)
        {
            cookedFrames[i] = new Tuple<float, double[]>((frames[bestStartFrame + i].Item1 - timeAtStart) / PhysicsConfig.TimeScale, frames[bestStartFrame + i].Item2);
        }
        for(int i = 0; i < numOfCookedFrames; i++)
        {
            cookedFrames[i].Item2[0] -= xAtStart;
        }

        frames.Clear();
        CurrentState = RecordedStepState.Recorded;

        //assign crucial values
        lastFrame = cookedFrames[cookedFrames.Length - 1].Item2;
        firstFrame = cookedFrames[0].Item2;

        Duration = cookedFrames[cookedFrames.Length - 1].Item1 - cookedFrames[0].Item1;
        if (Duration < PhysicsConfig.minStepDuration) failed = true;

        float startX = ((float)firstFrame[0] * Mathf.Abs(xMoveLimits.Item1 - xMoveLimits.Item2)) + startTorsoPos.Item1 + xMoveLimits.Item1;
        float endX = ((float)lastFrame[0] * Mathf.Abs(xMoveLimits.Item1 - xMoveLimits.Item2)) + startTorsoPos.Item1 + xMoveLimits.Item1;
        TotalHorizontalDistance = endX - startX;


        //match the last frame with the first frame
        if (!failed)
        {
            //redistribute the work instead!!
            int redistributeFrames = Mathf.Min(50, numOfCookedFrames);

            for (int i = 1; i < cookedFrames.Last().Item2.Length; i++)
            {
                double delta = cookedFrames[0].Item2[i] - cookedFrames[numOfCookedFrames - 1].Item2[i];
                double deltaDecrement = delta / redistributeFrames;

                for (int j = numOfCookedFrames - 1; j >= numOfCookedFrames - redistributeFrames; j--)
                {
                    cookedFrames[j].Item2[i] += delta;
                    delta -= deltaDecrement;
                }
            }
        }



        return failed;
    }

    public double Lerp(double a, double b, float t)
    {
        return a + (b - a) * Mathf.Clamp01(t);
    }

    public double[] Frame(int ind)
    {
        return cookedFrames[ind].Item2;
    }

    //incline in degrees
    public bool ReinactFrame(float time, float startingX, float heightAtZero, float incline, BodyPart[] parts, Transform torso, ref int currentFrame, ref float curX, bool backwards, double[] transitionVals = null, float totalTransitionTime = 0, Quaternion? additionalTranslation = null)
    {
        Quaternion addRot;
        if (additionalTranslation == null) addRot = Quaternion.identity;
        else addRot = (Quaternion)additionalTranslation;

        if (CurrentState == RecordedStepState.Recording)
        {
            Debug.LogError("wrongful ReinactFrame Call!");
            return false;
        }

        //roll onto the correct frame
        if (time >= 0)
        {
            while (currentFrame != numOfCookedFrames - 1 && cookedFrames[currentFrame + 1].Item1 <= time)
                currentFrame++;
        }
        

        //get the set values
        double[] setFrames = new double[poseParamCount];
        if (currentFrame == numOfCookedFrames - 1) //set to the last frame
        {
            setFrames = cookedFrames[currentFrame].Item2;
        }
        else //lerp between two frames
        {
            float lerpVal;
            double[] frameA;
            double[] frameB;
            if (time >= 0)
            {
                lerpVal = (float)(time - cookedFrames[currentFrame].Item1) / (float)(cookedFrames[currentFrame + 1].Item1 - cookedFrames[currentFrame].Item1);
                frameA = cookedFrames[currentFrame].Item2;
                frameB = cookedFrames[currentFrame + 1].Item2;
            }
            else //transition from the previous animation
            {
                lerpVal = (time + totalTransitionTime) / totalTransitionTime;
                frameA = transitionVals;
                frameB = cookedFrames[0].Item2;
            }
            

            for (int i = 0; i < poseParamCount; i++)
            {
                double a = frameA[i];
                double b = frameB[i];

                if (i == 0 && time < 0) a = b;

                if (a < 0.25 && b > 0.75 && i == 2)
                {
                    b--;
                    setFrames[i] = Lerp(a, b, lerpVal);
                    if (setFrames[i] < 0) setFrames[i]++;
                }
                else if (a > 0.75 && b < 0.25 && i == 2)
                {
                    b++;
                    setFrames[i] = Lerp(a, b, lerpVal);
                    if (setFrames[i] > 1) setFrames[i]--;
                }
                else
                {
                    setFrames[i] = Lerp(a, b, lerpVal);
                }
            }
        }

        //set the pose to the torso and bodyparts
        float distanceTraveled = (float)setFrames[0] * Mathf.Abs(xMoveLimits.Item1 - xMoveLimits.Item2) + xMoveLimits.Item1;
        float heightAboveLevel = (float)setFrames[1] * Mathf.Abs(heightLimits.Item1 - heightLimits.Item2);


        Vector3 pos = torso.position;
        float xChange = (backwards ? -distanceTraveled : distanceTraveled);
        pos.x = (float)(startingX + xChange);
        pos.y = (float)(heightAtZero + (pos.x * Mathf.Tan(incline * Mathf.Deg2Rad)) + (heightAboveLevel / Mathf.Cos(incline * Mathf.Deg2Rad)));
        pos = addRot * pos;
        torso.localScale = backwards ? new Vector3(-1, 1, 1) : new Vector3(1, 1, 1);
        torso.position = pos;
        torso.rotation = addRot * Quaternion.Euler(0, 0, (float)(setFrames[2] * 360.0 + incline) * (backwards ? -1 : 1));

        curX = startingX + xChange;
        int g = 3;
        foreach (var it in parts)
        {
            double[] partIn = new double[it.PoseParamCount];
            for (int j = 0; j < it.PoseParamCount; j++)
            {
                partIn[j] = setFrames[g];
                g++;
            }

            it.SetPoseInputs(partIn);
        }

        return (currentFrame == numOfCookedFrames - 1);
    }

    public void ClearXMovement()
    {
        foreach(var frame in cookedFrames)
        {
            frame.Item2[0] = cookedFrames[0].Item2[0];
        }
    }
}
