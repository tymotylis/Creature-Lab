using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Torso", menuName = "Torso")]
[System.Serializable]
public class TorsoInstance : ScriptableObject
{
    public Sprite Sprite;
    public GameObject PrefabRig;
    public TorsoTier Tier;
    public Color DefaultColor;
}
