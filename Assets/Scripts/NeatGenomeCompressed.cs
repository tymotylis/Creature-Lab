using SharpNeat.Core;
using SharpNeat.Genomes.Neat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NeatGenomeCompressed
{
    public NeuronGeneList NeuronGeneList { get; set; }
    public ConnectionGeneList ConnectionGeneList { get; set; }
    public StaticGeneList StaticGeneList { get; set; }
    public EvaluationInfo EvaluationInfo { get; set; }
    public uint Id { get; set; }
    public int SpecieIdx { get; set; }
    public uint BirthGeneration { get; set; }
    public int StaticGeneCount { get; set; }
    public int InputNeuronCount { get; set; }
    public int OutputNeuronCount { get; set; }

    public NeatGenomeCompressed(NeatGenome genome)
    {
        NeuronGeneList = genome.NeuronGeneList;
        ConnectionGeneList = genome.ConnectionGeneList;
        StaticGeneList = genome.StaticGeneList;
        EvaluationInfo = genome.EvaluationInfo;
        Id = genome.Id;
        SpecieIdx = genome.SpecieIdx;
        BirthGeneration = genome.BirthGeneration;
        StaticGeneCount = genome.StaticGeneCount;
        InputNeuronCount = genome.InputNeuronCount;
        OutputNeuronCount = genome.OutputNeuronCount;
    }

    //new NeatGenome(this, id, birthGeneration, neuronGeneList, connectionGeneList, staticGeneList, inputNeuronCount, outputNeuronCount, staticGeneCount, false);
}
