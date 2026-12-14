using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    public int PointWorth { get { return pointWorth; } }

    private bool initialized;
    private float speed;
    private int pointWorth;
    private bool direction;
    private Rigidbody2D rb2d;

    private float size;

    void Start()
    {
        if (!initialized)
        {
            Debug.LogError("Fish not initialized!");
            Destroy(this);
            return;
        }

        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //transform.position += new Vector3((direction ? 1 : -1) * speed * Time.deltaTime, 0);
        rb2d.position += new Vector2((direction ? 1 : -1) * speed * Time.deltaTime, 0);
    }

    private void FixedUpdate()
    {
       rb2d.MovePosition(rb2d.position + new Vector2((direction ? 1 : -1) * speed * Time.fixedDeltaTime, 0));
        transform.localScale = new Vector3((direction ? 1 : -1) * size, size, 1);
    }

    public void Initialize(float speed, bool direction, float size, Sprite sprite, Color color, int pointWorth)
    {
        this.size = size;

        transform.localScale = new Vector3(size, size, 1);
        GetComponent<SpriteRenderer>().color = color;
        GetComponent<SpriteRenderer>().sprite = sprite;
        this.pointWorth = pointWorth;
        this.speed = speed;
        initialized = true;

        this.direction = direction; 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Fish>() == null) direction = !direction;
    }
}
