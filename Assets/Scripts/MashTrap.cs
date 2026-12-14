using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MashTrap : MonoBehaviour
{

    private AgentController agent;
    private RecordedAgentController recAgent;
    private MashIndicator mashIndicator;
    private DungeonController dungeonController;

    private int mashesNeeded;
    private bool triggered;
    private int mashDir = -2;
    private float _input;

    public void Initialize(AgentController agent, RecordedAgentController recAgent, DungeonController dungeonController, MashIndicator mashIndicator, int mashesNeeded)
    {
        this.mashesNeeded = mashesNeeded;
        this.agent = agent;
        this.recAgent = recAgent;
        this.mashIndicator = mashIndicator;
        this.dungeonController = dungeonController;
    }

    void Update()
    {
        float input = dungeonController.GetInput();
        if (input == _input) input = 0;
        _input = dungeonController.GetInput();

        if (triggered)
        {
            recAgent.Halt();
            mashIndicator.gameObject.SetActive(true);

            if (mashDir == -2 && input != 0) mashDir = (int)input;

            if (input == mashDir)
            {
                mashDir *= -1;
                mashesNeeded--;
                mashIndicator.Ping();

                if (mashesNeeded == 0)
                {
                    mashIndicator.gameObject.SetActive(false);
                    Destroy(gameObject);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == agent.MainRigidBody)
        {
            triggered = true;
        }
    }
}
