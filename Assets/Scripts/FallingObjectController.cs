using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingObjectController : MonoBehaviour
{
    public Sprite[] GoodSprites;
    public Sprite[] BadSprites;
    public float ShakingStart;
    public float MaxShakeDistance;
    public float MaxShakeSpeed;

    public bool Falling { get; set; }

    private bool good;
    private float fallSpeed;
    private CatchController catchController;
    private Rigidbody2D rb2d;
    private CameraController cameraController;
    private Collider2D coll;
    private Rigidbody2D playerRB;
    private float fallTime;
    private bool triggered;
    private float startX;
    private int direction = 1;
    private Collider2D groundColl;
    private bool done;
    
    public void Initialize(bool good, float fallSpeed, CatchController catchController, CameraController cameraController, Rigidbody2D playerRB, Collider2D groundColl, LevelData level, float fallTime)
    {
        rb2d = GetComponent<Rigidbody2D>();
        Sprite[] pool = good ? GoodSprites : BadSprites;
        if (!good) GetComponent<SpriteRenderer>().sortingOrder++;
        GetComponent<SpriteRenderer>().sprite = pool[level.Random(0, pool.Length)];
        coll = GetComponent<Collider2D>();

        this.good = good;
        this.fallSpeed = fallSpeed;
        this.catchController = catchController;
        this.cameraController = cameraController;
        this.playerRB = playerRB;
        this.fallTime = fallTime;
        this.groundColl = groundColl;

        startX = transform.position.x;
    }

    void Update()
    {
        cameraController.Log(coll.bounds);

        if (!triggered)
        {
            float shakeIntensity = Mathf.Clamp01((ShakingStart - (fallTime - Time.time)) / ShakingStart);

            float xChange = shakeIntensity * MaxShakeSpeed * Time.deltaTime * direction;
            transform.position += new Vector3(xChange, 0);
            if ((direction == 1 && transform.position.x >= startX + shakeIntensity * MaxShakeDistance) || (direction == -1 && transform.position.x <= startX - shakeIntensity * MaxShakeDistance))
                direction *= -1;

            if (Time.time >= fallTime)
            {
                StartFalling();
                triggered = true;
            }
        }
        
    }

    private void FixedUpdate()
    {
        //if (!Falling) rb2d.velocity = Vector2.zero;
    }

    public void StartFalling()
    {
        rb2d.bodyType = RigidbodyType2D.Dynamic;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!done)
        {
            if (collision.attachedRigidbody == playerRB)
            {
                if (good) catchController.CaughtGood();
                else catchController.GotHit();

                Destroy(gameObject);
                catchController.ItemsHanging--;
                done = true;
            }
            else if (collision == groundColl)
            {
                Destroy(gameObject);
                catchController.ItemsHanging--;
                done = true;
            }
        }
    }
}
