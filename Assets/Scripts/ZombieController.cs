using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieController : MonoBehaviour
{
    public float Speed;
    public int Lives;

    public float CurX { get; set; }
    public ShooterController ShooterController { get; set; }


    private int curLives;
    private SpriteRenderer[] rends;


    private void Start()
    {
        rends = GetComponentsInChildren<SpriteRenderer>();
        curLives = Lives;

        Update();
    }

    void Update()
    {
        CurX += Speed * Time.deltaTime;
        (bool, Vector2, float) data = ShooterController.ValsAtPos(CurX);

        if (!data.Item1)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.position = data.Item2;
            transform.rotation = Quaternion.Euler(0, 0, data.Item3);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<CanonProjectileController>() != null)
        {
            Destroy(collision.gameObject);
            curLives--;

            if (curLives == 0)
            {
                ShooterController.ZombieKilled();
                Destroy(gameObject);
            }
            else foreach (var rend in rends) rend.color -= new Color(0, 0, 0, 1.0f / Lives);
        }
        else if (collision.gameObject.layer == 7)
        {
            ShooterController.GetBitten();
            Destroy(gameObject);
        }
    }
}
