using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public bool followHorizontal = true;
    public bool followVertical = true;

    public Transform Target;
    public float UnitHorizontal = 5;
    public float UnitVertical = 5;


    void Update()
    {
        if (Target != null)
        {
            float x = transform.position.x;
            float y = transform.position.y;

            if (followHorizontal) x = UnitHorizontal == 0 ? Target.position.x : Mathf.RoundToInt(Target.position.x / UnitHorizontal) * UnitHorizontal;
            if (followVertical) y = UnitVertical == 0 ? Target.position.y : Mathf.RoundToInt(Target.position.y / UnitVertical) * UnitVertical;
            transform.position = new Vector3(x, y);
        }
    }
}
