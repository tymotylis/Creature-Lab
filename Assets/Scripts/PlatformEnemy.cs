using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformEnemy : MonoBehaviour
{
    public enum PlatformEnemyType
    { Wandering, Flying, Dropping }

    public PlatformEnemyType Type;

    private CapsuleCollider2D coll;
    private Rigidbody2D rb2d;
    private Collider2D platformCollider;
    private float direction = 1;
    private float speed;
    private Transform platform;
    private Rigidbody2D playerRb;
    private ClimbController climbController;

    void FixedUpdate()
    {
        float y = 0;
        if (Type == PlatformEnemyType.Wandering) y = platform.position.y + transform.localScale.y * (-coll.offset.y + coll.size.y / 2);

        if (direction == 1) rb2d.MovePosition(new Vector2(rb2d.position.x + speed * Time.fixedDeltaTime, y));
        else if (direction == -1) rb2d.MovePosition(new Vector2(rb2d.position.x - speed * Time.fixedDeltaTime, y));
    }

    void Update()
    {
        if (Type == PlatformEnemyType.Wandering)
        {
            if (coll.bounds.max.x >= platformCollider.bounds.max.x && direction == 1) direction = -1;
            else if (coll.bounds.min.x <= platformCollider.bounds.min.x && direction == -1) direction = 1;
        }
        else if (Type == PlatformEnemyType.Flying)
        {
            if (coll.bounds.max.x >= climbController.Extent && direction == 1) direction = -1;
            else if (coll.bounds.min.x <= -climbController.Extent && direction == -1) direction = 1;
        }
        else //dropping
        {

        }

        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * direction * -1, transform.localScale.y, transform.localScale.z);
    }

    public void Initialize(float speed, ClimbController climbController, Rigidbody2D playerRb, Transform platform = null, Vector3? pos = null)
    {
        coll = GetComponent<CapsuleCollider2D>();
        rb2d = GetComponent<Rigidbody2D>();
        platformCollider = platform.gameObject.GetComponent<Collider2D>();

        this.speed = speed;
        this.platform = platform;
        this.climbController = climbController;
        this.playerRb = playerRb;

        if (Type == PlatformEnemyType.Wandering) transform.position = (platform.position - new Vector3(0, coll.bounds.min.y));
        else if (Type == PlatformEnemyType.Flying) transform.position = (Vector3)pos;
        //else transform.position = (platform.position - new Vector3(0, coll.bounds.min.y));
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == playerRb)
        {
            climbController.Hit();
        }
    }
}
