using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LevelGenerator
{

    public static LevelBundle GenerateBundle(int ind, List<(int, LevelData)> DateList, float difficulty)
    {
        if (DateList.Count != 10)
        {
            Debug.LogError("Bad Datelist");
            return null;
        }

        const float rewardScalar = 500;

        LevelBundle bundle = new LevelBundle();
        System.Random random = new System.Random(ind);

        bundle.Reward = RewardScaler.RoundBundleReward(difficulty * rewardScalar);

        const int oldestCount = 3;
        const int newestCount = 2;
        LevelData[] levels = bundle.Levels = new LevelData[oldestCount + newestCount];

        int i = 0;

        //draft for the oldest then for the newest
        for (int draft = 0; draft < 2; draft++)
        {
            int limit = draft == 0 ? oldestCount : oldestCount + newestCount;
            while (i < limit)
            {
                int soughtAge = draft == 0 ? int.MaxValue : int.MinValue;
                List<LevelData> draftPool = new List<LevelData>();

                foreach (var datum in DateList)
                {
                    if ((draft == 0 && datum.Item1 < soughtAge) || (draft == 1 && datum.Item1 > soughtAge))
                    {
                        draftPool.Clear();
                        soughtAge = datum.Item1;
                        draftPool.Add(datum.Item2);
                    }
                    else if (datum.Item1 == soughtAge)
                    {
                        draftPool.Add(datum.Item2);
                    }
                }

                while (i < limit && draftPool.Count > 0)
                {
                    LevelData drafted = draftPool[random.Next(0, draftPool.Count)];
                    draftPool.Remove(drafted);
                    DateList.Remove((soughtAge, drafted));
                    levels[i] = drafted;
                    i++;
                }
            }
        }

        for (int k = 0; k < levels.Length; k++)
        {
            levels[k] = GenerateLevel(levels[k], difficulty, ind);
            DateList.Add((ind, levels[k]));
        }

        return bundle;
    }

    public static LevelData GenerateLevel(LevelData level, float difficulty, int seed)
    {
        if (level is BalanceLevelData) return GenerateLevel((BalanceLevelData)level, difficulty, seed);
        if (level is CatchLevelData) return GenerateLevel((CatchLevelData)level, difficulty, seed);
        if (level is ClimbLevelData) return GenerateLevel((ClimbLevelData)level, difficulty, seed);
        if (level is DungeonLevelData) return GenerateLevel((DungeonLevelData)level, difficulty, seed);
        if (level is EscapeLevelData) return GenerateLevel((EscapeLevelData)level, difficulty, seed);
        if (level is FishingLevelData) return GenerateLevel((FishingLevelData)level, difficulty, seed);
        if (level is JumpRopeLevelData) return GenerateLevel((JumpRopeLevelData)level, difficulty, seed);
        if (level is ShooterLevelData) return GenerateLevel((ShooterLevelData)level, difficulty, seed);
        if (level is StatuesLevelData) return GenerateLevel((StatuesLevelData)level, difficulty, seed);
        if (level is VolleyballLevelData) return GenerateLevel((VolleyballLevelData)level, difficulty, seed);

        return null;
    }

    //difficulty should roughly corelate to the player's creature's speed, 0. means total beginner; 1 means hellishly hard
    public static LevelData GenerateLevel(BalanceLevelData level, float difficulty, int seed)
    {
        //const float healthScalar = 1;
        float spawnTime = DifficultyLerp(10, 3, difficulty);
        float fallSpeed = DifficultyLerp(3, 20, difficulty);

        System.Random random = new System.Random(seed);
        level = new BalanceLevelData();
        level.Seed = seed;

        level.FruitSpawnTime = spawnTime;
        level.FruitSpawns = Mathf.CeilToInt(60.0f / level.FruitSpawnTime);//
        level.HP = 5;// Mathf.CeilToInt(level.FruitSpawns * healthScalar * (1 - difficulty));
        level.WaveStrength = 75;
        level.WaveSpawnTime = 7;
        level.ItemFallSpeed = fallSpeed;

        return level;
    }

    public static LevelData GenerateLevel(CatchLevelData level, float difficulty, int seed)
    {
        //peep fruitToCatch

        System.Random random = new System.Random(seed);
        level = new CatchLevelData();
        level.Seed = seed;

        level.Rounds = 1;
        level.GoodItemsCount = random.Next(10, 30);
        level.BadItemsCount = random.Next(5, 10);
        level.ItemFallTime = new Range(5, 60);
        level.ItemFallSpeed = 10;

        //
        int fruitToCatch = Mathf.RoundToInt(DifficultyLerp(5, 0.8f * level.GoodItemsCount, difficulty));
        fruitToCatch = Mathf.Clamp(fruitToCatch, 1, level.GoodItemsCount);
        //

        level.FruitToCatch = fruitToCatch;

        return level;
    }

    public static LevelData GenerateLevel(ClimbLevelData level, float difficulty, int seed)
    {
        float distanceToCLimb = DifficultyLerp(15, 200, difficulty);
        float enemySpeed = DifficultyLerp(1.25f, 17.5f, difficulty);

        System.Random random = new System.Random(seed);
        level = new ClimbLevelData();
        level.Seed = seed;

        level.Lives = 5;
        level.DistanceToClimb = distanceToCLimb;
        level.EnemySpeed = enemySpeed;

        return level;
    }

    public static LevelData GenerateLevel(DungeonLevelData level, float difficulty, int seed)
    {
        int trapCount = Mathf.CeilToInt(DifficultyLerp(2.5f, 20, difficulty));
        float thwompSpeed = DifficultyLerp(3.5f, 15, difficulty);
        float sawSpeed = DifficultyLerp(0.1f, 1, difficulty);
        float spikeStayTime = DifficultyLerp(0.1f, 1.5f, difficulty);

        System.Random random = new System.Random(seed);
        level = new DungeonLevelData();
        level.Seed = seed;

        level.HP = 5;
        level.Traps = trapCount;
        level.MashTrapMashes = 16;
        level.SpikeWidth = 20;
        level.ThwompCrashSpeed = thwompSpeed;
        level.SawSpeed = sawSpeed;
        level.SawCount = 5;
        level.SpikeHangTime = spikeStayTime;

        return level;
    }

    public static LevelData GenerateLevel(EscapeLevelData level, float difficulty, int seed)
    {
        int platformCount = Mathf.CeilToInt(DifficultyLerp(5, 70, difficulty));
        float ballSpeed = DifficultyLerp(1.5f, 20, difficulty);

        System.Random random = new System.Random(seed);
        level = new EscapeLevelData();
        level.Seed = seed;

        level.PlatformCount = platformCount;
        level.BallSpeed = ballSpeed;
        float minLength = random.Next(5, 35);
        level.SegmentLengthRange = new Range(minLength, minLength + 15);
        float minHeight = random.Next(2, 5);
        level.DropRange = new Range(minHeight, minHeight + 3);

        return level;
    }

    public static LevelData GenerateLevel(FishingLevelData level, float difficulty, int seed)
    {
        //peep scoreToGet

        System.Random random = new System.Random(seed);
        level = new FishingLevelData();
        level.Seed = seed;

        level.TimeLimit = 120;
        level.FishSpeedMultiplier = 1;
        level.CommonFishCount = random.Next(8, 13);
        level.RareFishCount = random.Next(4, 8);
        level.LegendaryFishCount = random.Next(2, 4);
        int maxPossibleScore = level.CommonFishCount + level.RareFishCount * 3 + level.LegendaryFishCount * 7; //1, 3, 7

        //
        int scoreToGet = Mathf.RoundToInt(DifficultyLerp(5, maxPossibleScore, difficulty));
        scoreToGet = Mathf.Clamp(scoreToGet, 1, maxPossibleScore);
        //

        level.ScoreToGet = scoreToGet;

        return level;
    }

    public static LevelData GenerateLevel(JumpRopeLevelData level, float difficulty, int seed)
    {
        float penguinSize = DifficultyLerp(0.35f, 5, difficulty);

        System.Random random = new System.Random(seed);
        level = new JumpRopeLevelData();
        level.Seed = seed;

        level.PenguinCount = 15;
        level.Lives = 5;
        level.PenguinSize = new Range(penguinSize, penguinSize);

        return level;
    }

    public static LevelData GenerateLevel(ShooterLevelData level, float difficulty, int seed)
    {
        float walkerSpeed = DifficultyLerp(13.5f, 35, difficulty);
        float birdSpeed = DifficultyLerp(20, 53, difficulty);

        System.Random random = new System.Random(seed);
        level = new ShooterLevelData();
        level.Seed = seed;

        level.TimeToSurvive = 90;
        level.Lives = 5;
        level.WalkerSpeed = walkerSpeed;
        level.WalkerSpawnTime = new Range(5, 10);
        level.BirdSpeed = birdSpeed;
        level.BirdSpawnTime = new Range(10, 15);

        return level;
    }

    public static LevelData GenerateLevel(StatuesLevelData level, float difficulty, int seed)
    {
        float distance = DifficultyLerp(22.5f, 250, difficulty);
        float yellowTime = DifficultyLerp(2f, 0.25f, difficulty);

        System.Random random = new System.Random(seed);
        level = new StatuesLevelData();
        level.Seed = seed;

        level.Distance = distance;
        level.Time = 120;
        level.YellowTime = yellowTime;
        level.GreenTimeRange = new Range(0, 7);
        level.RedTimeRange = new Range(1, 3);

        return level;
    }

    public static LevelData GenerateLevel(VolleyballLevelData level, float difficulty, int seed)
    {
        float arenaSize = DifficultyLerp(16, 125, difficulty);

        System.Random random = new System.Random(seed);
        level = new VolleyballLevelData();
        level.Seed = seed;

        level.BallsToBounce = 5;
        level.Lives = 5;
        level.ArenaSize = arenaSize;
        level.BallVelocity = Mathf.Sqrt(level.ArenaSize * Physics.gravity.magnitude);

        return level;
    }

    private static float DifficultyLerp(float min, float max, float val)
    {
        val = Mathf.Clamp(val, 0.05f, 0.7f);
        val -= 0.05f;
        val /= 0.65f;

        return Mathf.Lerp(min, max, val);
    }
}
