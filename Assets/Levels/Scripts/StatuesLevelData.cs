using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Statues Level", menuName = "Levels/Statues Level")]
public class StatuesLevelData : LevelData
{
    public float Distance = 10;
    public float Time = 60;
    public float YellowTime = 2;
    public Range GreenTimeRange = new Range(0, 7);
    public Range RedTimeRange = new Range(1, 3);

    public override int SceneNum { get { return 6; } }
}
