using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Catch Level", menuName = "Levels/Catch Level")]
public class CatchLevelData : LevelData
{
    public int Rounds = 3;
    public int FruitToCatch = 5;
    public int GoodItemsCount = 16;
    public int BadItemsCount = 15;
    public Range ItemFallTime = new Range(5, 20);
    public float ItemFallSpeed = 10;

    public override int SceneNum { get { return 5; } }
}
