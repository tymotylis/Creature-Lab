using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpikeTrap : MonoBehaviour
{
    public Transform TimerPivot;
    public Sprite[] SpikeFrames;
    public SpriteRenderer Graphics;
    public Transform SpikeTrans;


    private AgentController agent;
    private RecordedAgentController recAgent;
    private DungeonController dungeonController;

    private float stabLength;
    private float frameDuration;
    private float hangAroundTime;
    private float triggerX;
    private float timeToTrigger;
    private float triggerTime = -1;
    private Rigidbody2D rb;
    private Collider2D myCollider;
    private float spikeStartY;
    private bool hit;

    public void Initialize(AgentController agent, RecordedAgentController recAgent, DungeonController dungeonController, float width, float timeToTrigger, float stabLength, float frameDuration, float hangAroundTime)
    {
        this.agent = agent;
        this.recAgent = recAgent;
        this.dungeonController = dungeonController;
        this.timeToTrigger = timeToTrigger;

        this.stabLength = stabLength;
        this.frameDuration = frameDuration;
        this.hangAroundTime = hangAroundTime;

        spikeStartY = SpikeTrans.position.y;
        SpikeTrans.localScale = new Vector3(width, 1, 1);
        Graphics.size = new Vector2(Graphics.size.x * width, Graphics.size.y);

        triggerX = ((transform.position.x - width / 2) + (transform.position.x + width / 2)) / 2;

        rb = GetComponent<Rigidbody2D>();
        myCollider = SpikeTrans.GetComponent<Collider2D>();
        myCollider.enabled = false;
    }

    void Update()
    {
        if (triggerTime == -1 && recAgent.X >= triggerX)
        {
            triggerTime = Time.time + timeToTrigger;
        }

        if (triggerTime > 0)
        {
            if (triggerTime > Time.time)
            {
                TimerPivot.rotation = Quaternion.Euler(0, 0, Mathf.Clamp01((Time.time - (triggerTime - timeToTrigger)) / timeToTrigger) * -180);
            }
            else if (triggerTime != -2)
            {
                TimerPivot.rotation = Quaternion.Euler(0, 0, -180);

                StartCoroutine(TriggerSpikes());
                triggerTime = -2;
            }
        }
    }

    private IEnumerator TriggerSpikes()
    {
        int totalFrames = SpikeFrames.Length;

        myCollider.enabled = true;

        for (int i = 0; i < totalFrames; i++)
        {
            Graphics.sprite = SpikeFrames[i];

            float elevation = (i + 1) * (stabLength / totalFrames);
            SpikeTrans.position = (new Vector2(SpikeTrans.position.x, spikeStartY + elevation));

            yield return new WaitForSeconds(frameDuration);
        }

        yield return new WaitForSeconds(hangAroundTime);

        myCollider.enabled = false;

        for (int i = totalFrames - 1; i >= 0; i--)
        {
            Graphics.sprite = SpikeFrames[i];

            //float elevation = (i + 1) * (stabLength / totalFrames);
            //SpikeTrans.position = (new Vector2(SpikeTrans.position.x, spikeStartY + elevation));

            yield return new WaitForSeconds(frameDuration);
        }
        //yield return new WaitForSeconds(hangAroundTime);
        //Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == agent.MainRigidBody && !hit)
        {
            dungeonController.Hit();
            hit = true;
        }
    }
}
