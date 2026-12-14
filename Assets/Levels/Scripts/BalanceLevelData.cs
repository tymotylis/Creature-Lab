using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Balance Level", menuName = "Levels/Balance Level")]
public class BalanceLevelData : LevelData
{
    public int FruitSpawns = 3;
    public int HP = 2;
    public float FruitSpawnTime = 10;
    public float WaveStrength = 30;
    public float WaveSpawnTime = 7;
    public float ItemFallSpeed = 10;

    public override int SceneNum { get { return 7; } }
}
