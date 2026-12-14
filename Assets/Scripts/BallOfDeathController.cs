using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallOfDeathController : MonoBehaviour
{
    public CameraController Cam;
    public float xVelocity;
    public float maxAcceleration = 1;
    public EscapeController EscapeController;
    public IngameMenu Menu;
    public float CatchUpDistance;

    private float currentXVelocity;

    public Transform Agent { get; set; }

    private Collider2D coll;
    private Rigidbody2D rb;

    void Start()
    {
        coll = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (EscapeController.DisableFrame) return;

        float agentDistnace = Mathf.Abs(transform.position.x - Agent.position.x);
        float speedMultiplier = 1;
        if (agentDistnace > CatchUpDistance)
        {
            speedMultiplier *= 1 + agentDistnace - CatchUpDistance;
        }

        float desiredXVelocity = xVelocity * speedMultiplier;
        currentXVelocity = Mathf.Clamp(desiredXVelocity, currentXVelocity - maxAcceleration * Time.deltaTime, currentXVelocity + maxAcceleration * Time.deltaTime);

        rb.velocity = new Vector2(currentXVelocity, rb.velocity.y);
        rb.gravityScale = currentXVelocity;

        Cam.Log(coll.bounds);

        if (coll.bounds.min.x >= Agent.position.x) DEAD();
    }


    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 7)
        {
            DEAD();
        }
    }

    private void DEAD()
    {
        Menu.Death();
    }
}
