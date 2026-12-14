using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationMimic : MonoBehaviour
{
    public Rigidbody2D ToMimic;

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, ToMimic.rotation);
    }
}
