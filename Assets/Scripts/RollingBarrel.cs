using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollingBarrel : MonoBehaviour
{
    private float speed;
    private float size;
    private bool initialized;
    private Rigidbody2D rb2d;
    private JumpRopeController master;
    private bool triggered;
    private bool touchedGround;
    private Collider2D ground;
    private Rigidbody2D playerRB;
    private Collider2D myCollider;

    private const float MaxRotationSpeed = 360;

    void Start()
    {
        if (!initialized)
        {
            Debug.LogError("RollingBarrel not initialized!");
            Destroy(this);
        }

        rb2d = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();

        transform.localScale *= size;
    }

    void FixedUpdate()
    {
        if (touchedGround)
        {
            rb2d.velocity = new Vector2(-speed, rb2d.velocity.y);

            Quaternion targetRotation = Quaternion.Euler(0, 0, 0);
            rb2d.MoveRotation(Quaternion.RotateTowards(transform.rotation, targetRotation, MaxRotationSpeed * Time.fixedDeltaTime).eulerAngles.z);
        }
        
        if (myCollider.bounds.max.x < master.PlayerMinBounds && !triggered)
        {
            master.JumpedOver();
            triggered = true;
        }
    }

    public void Initialize(float speed, float size, JumpRopeController master, Collider2D ground, Rigidbody2D playerRB)
    {
        this.speed = speed;
        this.size = size;
        this.master = master;
        this.ground = ground;
        this.playerRB = playerRB;

        initialized = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider == ground) touchedGround = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == playerRB && !triggered)
        {
            master.DidntJumpOver();
            triggered = true;
            Destroy(gameObject);
        }
        else if (collision.name == "Decay")
        {
            Destroy(gameObject);
        }
    }
}
