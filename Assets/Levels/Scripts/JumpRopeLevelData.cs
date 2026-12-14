using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Jump Rope Level", menuName = "Levels/Jump Rope Level")]
public class JumpRopeLevelData : LevelData
{
    public int PenguinCount = 5;
    public int Lives = 3;
    public Range PenguinSize = new Range(1, 2);

    public override int SceneNum { get { return 10; } }
    public override bool RequireJumping { get { return true; } }
    public override bool RequireWalking { get { return false; } }
}
