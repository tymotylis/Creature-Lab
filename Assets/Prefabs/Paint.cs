using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Paint", menuName = "Paint")]
public class Paint : ScriptableObject
{
    public Sprite Sprite;
    public Color Color;
    public float Price;
    public float Order;
}
