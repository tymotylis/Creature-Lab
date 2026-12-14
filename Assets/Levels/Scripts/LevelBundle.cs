using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Level Bundle", menuName = "Levels/Level Bundle", order = -1)]
public class LevelBundle : ScriptableObject
{
    public LevelData[] Levels;
    public int Reward;
    public bool NoSkipping;
}
