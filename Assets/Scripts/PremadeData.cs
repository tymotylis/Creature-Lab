using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Premade Data", menuName = "Premade Data")]
public class PremadeData : ScriptableObject
{
    public TextAsset Agent;
    public TextAsset WalkingBest;
    public TextAsset WalkingFactory;
    public TextAsset WalkingPopCompressed;
    public TextAsset WalkingStats;
    public TextAsset JumpingBest;
    public TextAsset JumpingFactory;
    public TextAsset JumpingPopCompressed;
    public TextAsset JumpingStats;
}
