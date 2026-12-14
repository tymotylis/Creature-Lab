using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barrel : MonoBehaviour
{
    public int FruitType;

    public BalanceController BalanceController;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fruit fruit = collision.gameObject.GetComponent<Fruit>();

        if (fruit != null && fruit.FruitType == FruitType)
        {
            BalanceController.FruitCaught();
            Destroy(collision.gameObject);
        }
    }
}
