using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shooter Level", menuName = "Levels/Shooter Level")]
public class ShooterLevelData : LevelData
{
    public float TimeToSurvive = 30;
    public int Lives = 5;
    public float WalkerSpeed;
    public Range WalkerSpawnTime = new Range(10, 15);
    public float BirdSpeed;
    public Range BirdSpawnTime = new Range(10, 15);

    public override int SceneNum { get { return 8; } }

}
