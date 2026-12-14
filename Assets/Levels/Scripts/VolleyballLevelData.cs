using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Volleyball Level", menuName = "Levels/Volleyball Level")]
public class VolleyballLevelData : LevelData
{
    public int BallsToBounce = 3;
    public int Lives = 3;
    public float ArenaSize = 16;
    public float BallVelocity = 15;

    public override int SceneNum { get { return 13; } }
}
