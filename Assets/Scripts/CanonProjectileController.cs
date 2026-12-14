using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanonProjectileController : MonoBehaviour
{
    public ShooterController ShooterController { get; set; }
    public float Drag;
    public float GravityScale;

    public Vector2 Velocity { get; set; }

    private Collider2D myCollider;
    private Rigidbody2D rb;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
    }

    void FixedUpdate()
    {
        if (ShooterController.PointBelowTerrain(new Vector2(myCollider.bounds.center.x, myCollider.bounds.min.y))) Destroy(gameObject);

        Velocity *= (1.0f - Time.fixedDeltaTime * Drag); // drag
        Velocity += Physics2D.gravity * GravityScale * Time.fixedDeltaTime; // gravity
        rb.position += Velocity * Time.fixedDeltaTime; // move point

        transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.left) * Quaternion.LookRotation(Vector3.forward, Velocity.normalized);
    }
}
