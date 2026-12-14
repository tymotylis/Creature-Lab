using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Torso Tier", menuName = "Torso Tier")]
public class TorsoTier : ScriptableObject
{
    public int MaxLimbs = 2;
    //public float SpeedMultiplier = 1;
    public float StrengthMultiplier = 1;
    public int Price = 10;
}
