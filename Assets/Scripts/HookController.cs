using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HookController : MonoBehaviour
{
    public float HookSpeed;
    public Vector2 FishPosOffset;

    public Transform TransHook;
    public FishingController FishingController;
    public Rope MyRope;

    private enum State { Waiting, GoDown, GoUp }
    private State state = State.Waiting;
    private Fish caughtFish;


    void Start()
    {
        
    }

    void Update()
    {
        if ((Input.GetKey("space") || FishingController.FishingControl) && state == State.Waiting) Hook();

        if (state == State.GoDown)
        {
            TransHook.position -= new Vector3(0, Time.deltaTime * HookSpeed);
        }
        else if (state == State.GoUp)
        {
            TransHook.position += new Vector3(0, Time.deltaTime * HookSpeed);
            if (TransHook.position.y > transform.position.y)
            {
                TransHook.position = transform.position;

                if (caughtFish != null)
                {
                    Destroy(caughtFish.gameObject);
                    FishingController.CaughtFish(caughtFish);
                }
                else
                {
                    FishingController.CameEmptyHanded();
                }

                state = State.Waiting;
            }
        }

        if (caughtFish != null)
        {
            caughtFish.transform.position = TransHook.position + (Vector3)FishPosOffset;
        }

        MyRope.TotalLength = Mathf.Clamp(Vector2.Distance(transform.position, TransHook.position) - 10, 0, float.MaxValue);
    }

    public void Hook()
    {
        state = State.GoDown;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (state == State.GoDown) state = State.GoUp;

        Fish fish = collision.GetComponent<Fish>();

        if (fish != null && (caughtFish == null || caughtFish.PointWorth > fish.PointWorth))
        {
            /*if (caughtFish != null)
            {
                Destroy(caughtFish.gameObject);
                newFish++;
            }*/
            caughtFish = fish;
        }
    }
}
