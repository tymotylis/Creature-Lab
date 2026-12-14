using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Escape Level", menuName = "Levels/Escape Level")]
public class EscapeLevelData : LevelData
{
    public float PlatformCount = 5;
    public float BallSpeed = 5;
    public Range SegmentLengthRange = new Range(15, 30);
    public Range DropRange = new Range(5, 5);

    public override int SceneNum { get { return 4; } }
}
