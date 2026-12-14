using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpringBack : MonoBehaviour
{
    public float Scalar;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.AddTorque(Scalar * rb.rotation * -1);
    }
}
