using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Climb Level", menuName = "Levels/Climb Level")]
public class ClimbLevelData : LevelData
{
    public int Lives;
    public float DistanceToClimb;
    public float EnemySpeed;

    public override int SceneNum { get { return 11; } }
    public override bool RequireJumping { get { return true; } }
}
