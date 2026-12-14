using SharpNeat.Genomes.Neat;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CreatureSerializer;

[System.Serializable]
public class GameSave
{
    public Creature[] Creatures;
    public byte[] EncryptedShop;

    public GameSave()
    {
        Creatures = new Creature[5];

        for (int i = 0; i < 5; i++)
        {
            Creatures[i] = new Creature();
        }
    }
}

[System.Serializable]
public class Creature
{
    public CreatureData UsableCreature { get; set; }
    public CreatureData EditorCreature { get; set; }
    public RecordedMovement WalkingBest { get; set; }
    public RecordedMovement JumpingBest { get; set; }

    public Creature()
    {
        UsableCreature = null;
        EditorCreature = null;
    }
}

[System.Serializable]
public class EvolutionData
{
    public NeatGenomeFactory Factory { get; set; }
    public NeatGenomeCompressed[] PopCompressed { get; set; }
    public TrainingStats Stats { get; set; }

    public EvolutionData() { }

    public EvolutionData(NeatGenomeFactory factory, NeatGenomeCompressed[] popCompressed, TrainingStats stats)
    {
        Factory = factory;
        PopCompressed = popCompressed;
        Stats = stats;
    }
}

[System.Serializable]
public class ShopData
{
    public int Money { get; set; }
    public List<string> BoughtShit { get; set; } = new List<string>();
    public List<int> FinishedLevels { get; set; } = new List<int>();
    public int SkippedLevelCount { get; set; }
    public int CurrentBundle { get; set; }
    public DateTime PrevRandomAd { get; set; }
    public DateTime PrevMoneyInjection { get; set; }

    public ShopData()
    {
        Money = 0;
        PrevRandomAd = System.DateTime.Now;
        PrevMoneyInjection = System.DateTime.MinValue;
    }
}

//public enum DataType{ WalkingBest, WalkingFactory, WalkingPopCompressed, JumpingBest, JumpingFactory, JumpingPopCompressed, WalkingStats, JumpingStats }
