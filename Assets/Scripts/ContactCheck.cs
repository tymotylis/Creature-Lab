using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContactCheck : MonoBehaviour
{
    public bool Ladder { get; set; }
    public ClimbController ClimbController { get; set; }
    public Rigidbody2D SoughtRb { get; set; }

    private bool contacting = false;
    private Collider2D coll;

    void Start()
    {
        coll = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (contacting)
        {
            if (Ladder) ClimbController.LaddersContacting.Add(coll);
            else ClimbController.PlatformsContacting.Add(gameObject);
        }

         contacting = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        //Debug.Log(collision.attachedRigidbody.gameObject.name);
        if (collision.attachedRigidbody == SoughtRb)
        {
            contacting = true;
        }
    }
}
