using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canonball : MonoBehaviour
{
    public Collider2D Platform;
    public Rigidbody2D Ship;

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == Platform)
        {
            Vector2 force = new Vector2(0, -300);
            Ship.AddForceAtPosition(force, transform.position);
            Destroy(gameObject);
        }
        /*if (collision == DeathCollider)
        {
            BalanceController.FruitLost();
            Destroy(gameObject);
        }*/
    }
}
