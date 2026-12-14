using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterWave : MonoBehaviour
{
    public float Magnitude;
    public float DieTime;

    public Collider2D[] Hittable { get; set; }
    public Rigidbody2D Ship { get; set; }
    public float Velocity { get; set; }

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * (Velocity > 0 ? -1 : 1), transform.localScale.y, transform.localScale.z);
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(Velocity, 0);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        bool hit = false;
        foreach(Collider2D coll in Hittable)
        {
            if (collision == coll)
            {
                hit = true;
                
            }
        }

        if (hit)
        {
            Ship.AddTorque(Magnitude * (Velocity >= 0 ? -1 : 1));

            DieTime -= Time.fixedDeltaTime;
            if (DieTime <= 0) Destroy(gameObject);
        }
    }

    
}
