using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RewardScaler
{
    private const float rewardMultiplier = 2;

    public static int RoundBundleReward(float reward)
    {
        reward /= 25;
        int rwrd = Mathf.RoundToInt(reward) * 25;
        if (rwrd == 0) rwrd = 10;

        return rwrd;
    }

    public static (int, int) FruitReward(int extraFruit, int extraFruitPossible, LevelBundle bundle)
    {
        return (LinearScalar(extraFruit, extraFruitPossible, bundle), LinearScalar(extraFruitPossible, extraFruitPossible, bundle));
    }

    public static (int, int) HealthReward(int health, int maxHealth, LevelBundle bundle)
    {
        return (LinearScalar(health, maxHealth, bundle), LinearScalar(maxHealth, maxHealth, bundle));
    }

    public static (int, int) TimeReward(float timeLeft, float maxTime, LevelBundle bundle)
    {
        return (LinearScalar(timeLeft, maxTime, bundle), LinearScalar(maxTime, maxTime, bundle));
    }

    public static float MarkLength(LevelBundle bundle)
    {
        float maxReward = (float)bundle.Reward / bundle.Levels.Length;

        int levelRound = maxReward > 10 ? 5 : 2;
        if (levelRound == 5 && maxReward < 15) maxReward = 15;
        if (levelRound == 2 && maxReward < 6) maxReward = 6;

        return (float)levelRound / maxReward;

    }

    public static int MarkWorth(LevelBundle bundle)
    {
        float maxReward = (float)bundle.Reward / bundle.Levels.Length;

        int levelRound = maxReward > 10 ? 5 : 2;
        if (levelRound == 5 && maxReward < 15) maxReward = 15;
        if (levelRound == 2 && maxReward < 6) maxReward = 6;

        return levelRound;
    }

    private static int LinearScalar(float value, float max, LevelBundle bundle)
    {
        float maxReward = (float)bundle.Reward / bundle.Levels.Length;

        int levelRound = maxReward > 10 ? 5 : 2;
        if (levelRound == 5 && maxReward < 15) maxReward = 15;
        if (levelRound == 2 && maxReward < 6) maxReward = 6;

        return Mathf.CeilToInt((float)value / max * maxReward / levelRound) * levelRound;
    }
}
