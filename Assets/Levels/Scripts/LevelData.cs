using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class LevelData : ScriptableObject
{
    public int Seed = 69;

    public abstract int SceneNum { get; }
    public virtual bool RequireWalking { get { return true; } }
    public virtual bool RequireJumping { get { return false; } }

    private System.Random generator;

    public void LoadLeveL(int indInBundle, LevelBundle bundle)
    {
        LevelDataHolder.LevelData = this;
        LevelDataHolder.LevelIndInBundle = indInBundle;
        LevelDataHolder.Bundle = bundle;
        SceneManager.LoadScene(SceneNum, LoadSceneMode.Single);
    }

    public void LevelWon(int reward)
    {
        GameSaveLoader.FinishLevel(LevelDataHolder.LevelIndInBundle, LevelDataHolder.Bundle, -reward);
    }

    public float Random(Range range)
    {
        return Random(range.Min, range.Max);
    }

    public float Random(float min, float max)
    {
        return (float)((generator.NextDouble() * (max - min)) + min);
    }

    public int Random(RangeInt range)
    {
        return Random(range.MinInclusive, range.MaxExclusive);
    }

    public int Random(int minInclusive, int maxExclusive)
    {
        return generator.Next(minInclusive, maxExclusive);
    }

    public void ResetGenerator()
    {
        generator = new System.Random(Seed);
    }
}
