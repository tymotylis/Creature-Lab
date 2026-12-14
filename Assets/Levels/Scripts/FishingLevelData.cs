using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fishing Level", menuName = "Levels/Fishing Level")]
public class FishingLevelData : LevelData
{
    public int ScoreToGet = 10;
    public float TimeLimit = 60;
    public float FishSpeedMultiplier = 1;
    public int CommonFishCount = 7;
    public int RareFishCount = 3;
    public int LegendaryFishCount = 1;

    public override int SceneNum { get { return 9; } }
}
