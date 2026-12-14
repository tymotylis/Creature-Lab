using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThwompTrap : MonoBehaviour
{
    

    private AgentController agent;
    private RecordedAgentController recAgent;
    private Collider2D groundColl;
    private DungeonController dungeonController;
    private enum State { Waiting, Crushing, Returning }
    private State state;
    private float startHeight;
    private bool usedUp = false;
    private float triggerHorizontalDistance;
    private float crushSpeed;
    private float returnSpeed;

    public void Initialize(AgentController agent, RecordedAgentController recAgent, DungeonController dungeonController, Collider2D groundColl, float triggerHorizontalDistance, float crushSpeed, float returnSpeed)
    {
        this.agent = agent;
        this.recAgent = recAgent;
        this.dungeonController = dungeonController;
        this.groundColl = groundColl;

        this.triggerHorizontalDistance = triggerHorizontalDistance;
        this.crushSpeed = crushSpeed;
        this.returnSpeed = returnSpeed;

        startHeight = transform.position.y;
        state = State.Waiting;
    }

    void Update()
    {
        if (state == State.Waiting)
        {
            usedUp = false;

            float distance;
            Bounds playerbounds = agent.MyBounds;

            if (playerbounds.max.x < transform.position.x) distance = Mathf.Abs(transform.position.x - playerbounds.max.x);
            else if (playerbounds.min.x > transform.position.x) distance = Mathf.Abs(transform.position.x - playerbounds.min.x);
            else distance = 0;

            if (distance <= triggerHorizontalDistance) state = State.Crushing;
        }
        else if (state == State.Crushing)
        {
            transform.position -= new Vector3(0, crushSpeed * Time.deltaTime);
        }
        else //state == State.Returning
        {
            transform.position += new Vector3(0, returnSpeed * Time.deltaTime);
            if (transform.position.y >= startHeight) state = State.Waiting;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == agent.MainRigidBody && !usedUp) //hit the player
        {
            usedUp = true;
            dungeonController.Hit();
            state = State.Returning;
        }
        else if (collision == groundColl) //bounced off the ground
        {
            state = State.Returning;
        }
    }
}
