using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dungeon Level", menuName = "Levels/Dungeon Level")]
public class DungeonLevelData : LevelData
{
    public int Traps = 5;
    public int HP = 5;
    public int MashTrapMashes;
    public float SpikeWidth;
    public float ThwompCrashSpeed ;
    public float SawSpeed;
    public int SawCount;
    public float SpikeHangTime;
    public bool NoSpikes = false;

    public override int SceneNum { get { return 12; } }
    public override bool RequireJumping { get { return true; } }
}
