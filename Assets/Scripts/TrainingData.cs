using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SharpNeat.Genomes.Neat;
using static CreatureSerializer;

public enum TrainingType
{ Walking, Jumping }

[System.Serializable]
public struct TrainingStats
{
    public float TotalTime { get; set; }
    public int Simulations { get; set; }
    public int Generation { get; set; }
}

public static class TrainingData
{
    public static bool ToSave { get; set; } = false; //should this be saved into a slot? assign true when returning to the agent menu
    public static int SaveSlot { get; set; } //slot for the result of the training session
    public static IList<NeatGenome> SavedGenome { get; set; } //population from the previous simulation - assign null if its the first session
    public static TrainingType TrainingType { get; set; } //type of the training to be done
    public static RecordedMovement BestStep { get; set; } //best step from the previous simulation - assign null if its the first session
    public static double[] EndPose { get; set; } //only for the backwards walking
    public static CreatureData CreatureData { get; set; } //agent to be used in the simulation
    public static NeatGenomeFactory GenomeFactory { get; set; }
    public static TrainingStats Stats { get; set; }
}
