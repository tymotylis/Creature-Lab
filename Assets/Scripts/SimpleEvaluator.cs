using UnityEngine;
using System.Collections;
using SharpNeat.Core;
using SharpNeat.Phenomes;
using System.Collections.Generic;

public class SimpleEvaluator : IPhenomeEvaluator<IBlackBox> {

    ulong _evalCount;
    ulong _evalRunning;
    bool _stopConditionSatisfied;
    Optimizer optimizer;
    FitnessInfo fitness;
    private int currentQueueNum;
    private int highestQueuedNum;

    Dictionary<IBlackBox, FitnessInfo> dict = new Dictionary<IBlackBox, FitnessInfo>();

    public ulong EvaluationsRunning
    {
        get { return _evalRunning; }
    }

    public ulong EvaluationCount
    {
        get { return _evalCount; }
    }

    public bool StopConditionSatisfied
    {
        get { return _stopConditionSatisfied; }
    }

    public SimpleEvaluator(Optimizer se)
    {
        this.optimizer = se;
    }

    public IEnumerator Evaluate(IBlackBox box, int queueNum, int specieID = -1, float complexity = -1)
    {
        if (optimizer != null)
        {
            optimizer.QueueEmpty = false;
            highestQueuedNum = Mathf.Max(queueNum, highestQueuedNum);

            _evalRunning++;

            //wait till it's a free frame and the framerate's good enough
            while (currentQueueNum < queueNum || 1.0f / (Time.deltaTime) < PhysicsConfig.FPSFloor)
            {
                yield return new WaitForEndOfFrame();
            }

            if (queueNum == highestQueuedNum) optimizer.QueueEmpty = true;

            yield return new WaitForEndOfFrame();
            currentQueueNum++;

            AgentController control = optimizer.Evaluate(box);


            yield return new WaitUntil(() => control.CurState == AgentController.AIState.Finished || control.CurState == AgentController.AIState.Failed);

            optimizer.StopEvaluation(box);
            float fit = optimizer.GetFitness(box, specieID, complexity);
           
            FitnessInfo fitness = new FitnessInfo(fit, fit);
            dict.Add(box, fitness);
            _evalRunning--;
        }
    }

    public void Reset()
    {
        this.fitness = FitnessInfo.Zero;
        dict = new Dictionary<IBlackBox, FitnessInfo>();
    }

    public FitnessInfo GetLastFitness()
    {
        
        return this.fitness;
    }


    public FitnessInfo GetLastFitness(IBlackBox phenome)
    {
        if (dict.ContainsKey(phenome))
        {
            FitnessInfo fit = dict[phenome];
            dict.Remove(phenome);
           
            return fit;
        }
        
        return FitnessInfo.Zero;
    }
}
