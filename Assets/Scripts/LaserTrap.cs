using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserTrap : MonoBehaviour
{
    public GameObject LaserPrefab;

    private float laserMargin;
    private AgentController agent;
    private RecordedAgentController recAgent;
    private DungeonController dungeonController;
    private int lasers;
    private int step;
    private float nextStep;
    private SingularLaser[] switches;

    public void Initialize(AgentController agent, RecordedAgentController recAgent, DungeonController dungeonController, int lasers, float laserMargin, float speed)
    {
        this.agent = agent;
        this.recAgent = recAgent;
        this.dungeonController = dungeonController;

        this.laserMargin = laserMargin;
        this.lasers = lasers;
        step = 0;

        float width = laserMargin * (lasers - 1);
        float start = transform.position.x - width / 2;

        switches = new SingularLaser[lasers];
        for (int i = 0; i < lasers; i++)
        {
            GameObject laser = Instantiate(LaserPrefab, transform);
            laser.transform.position = new Vector3(start + i * laserMargin, laser.transform.position.y);
            SingularLaser singularLaser = laser.GetComponent<SingularLaser>();
            singularLaser.PosClamped = 1 - (float)i / lasers;
            singularLaser.Speed = speed;
        }

        step = -1;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == agent.MainRigidBody)
        {
            dungeonController.Hit();
        }
    }
}
