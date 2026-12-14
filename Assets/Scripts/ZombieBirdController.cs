using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieBirdController : MonoBehaviour
{
    public float Speed;
    public int Lives;
    public Range HeightRange;
    public float HeightChangeSpeed;
    public float LandingDistance;

    public float CurX { get; set; }
    public ShooterController ShooterController { get; set; }
    public Transform PlayerTransform { get; set; }

    private int curLives;
    private SpriteRenderer[] rends;
    private float curHeight;
    private int heightChangeDir;


    private void Start()
    {
        rends = GetComponentsInChildren<SpriteRenderer>();
        curLives = Lives;

        curHeight = HeightRange.Max;
        heightChangeDir = -1;

        Update();
    }

    void Update()
    {
        CurX += Speed * Time.deltaTime;

        if (Mathf.Abs(CurX - PlayerTransform.position.x) <= LandingDistance)
        {
            if (CurX > PlayerTransform.position.x) CurX = PlayerTransform.position.x;

            if (PlayerTransform.position.y >= transform.position.y) curHeight += Time.deltaTime * HeightChangeSpeed;
            else curHeight -= Time.deltaTime * HeightChangeSpeed;
        }
        else
        {

            curHeight += heightChangeDir * Time.deltaTime * HeightChangeSpeed;
            if (curHeight > HeightRange.Max)
            {
                curHeight = HeightRange.Max;
                heightChangeDir = -1;
            }
            else if (curHeight < HeightRange.Min)
            {
                curHeight = HeightRange.Min;
                heightChangeDir = 1;
            }
        }
        

        (bool, Vector2, float) data = ShooterController.ValsAtPos(CurX);

        if (!data.Item1)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.position = data.Item2 + new Vector2(0, curHeight);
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
