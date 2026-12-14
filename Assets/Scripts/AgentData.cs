using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SharpNeat.Genomes.Neat;
using System;

[Serializable]
public class AgentData
{
    public List<NeatGenome> ForwardPopulation { get; set; }
    public RecordedMovement ForwardStep { get; set; }
    public List<NeatGenome> BackwardPopulation { get; set; }
    public RecordedMovement BackwardStep { get; set; }

    public AgentData()
    {

    }

    public AgentData(List<NeatGenome> forwardPopulation, RecordedMovement forwardStep, List<NeatGenome> backwardPopulation, RecordedMovement backwardStep)
    {
        ForwardPopulation = forwardPopulation;
        ForwardStep = forwardStep;
        BackwardPopulation = backwardPopulation;
        BackwardStep = backwardStep;
    }
}
