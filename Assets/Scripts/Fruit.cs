using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public Sprite[] ItemSprites;
    public int FruitType { get { return fruitType; } }

    private int fruitType;
    private BalanceController balanceController;
    private Collider2D deathCollider;
    private float fallSpeed;
    private bool collided = false;
    private Rigidbody2D rb2D;
    private Collider2D coll;

    public void Initialize(BalanceController balanceController, Collider2D deathCollider, int type, float fallSpeed)
    {
        SpriteRenderer rend = GetComponent<SpriteRenderer>();
        rb2D = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        rb2D.bodyType = RigidbodyType2D.Kinematic;
        coll.isTrigger = true;
        fruitType = type;

        rend.sprite = ItemSprites[fruitType];
        this.balanceController = balanceController;
        this.deathCollider = deathCollider;
        this.fallSpeed = fallSpeed;
    }

    private void FixedUpdate()
    {
        if (!collided)
        {
            rb2D.MovePosition(rb2D.position - new Vector2(0, Time.fixedDeltaTime * fallSpeed));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Platform")
        {
            collided = true;
            coll.isTrigger = false;
            rb2D.bodyType = RigidbodyType2D.Dynamic;
        }

        if (collision == deathCollider)
        {
            balanceController.FruitLost();
            Destroy(gameObject);
        }
    }
}
