using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    public float TotalLength { set { SegmentLength = value / SegmentCount; } }
    public float SegmentLength = 0.25f;
    public int SegmentCount = 35;
    public float LineWidth = 0.1f;
    public Transform ConnectA;
    public Transform ConnectB;
    public float ConnectBPosition = 1;
    public float MaxVelocity;

    private LineRenderer lineRenderer;
    private readonly List<RopeSegment> ropeSegments = new List<RopeSegment>();
    

    void Start()
    {
        this.lineRenderer = this.GetComponent<LineRenderer>();

        for (int i = 0; i < SegmentCount; i++)
        {
            this.ropeSegments.Add(new RopeSegment(Vector2.zero));
        }
    }

    void Update()
    {
       DrawRope();
    }

    private void FixedUpdate()
    {
       Simulate();
    }

    private void Simulate()
    {
        // SIMULATION
        Vector2 forceGravity = new Vector2(0f, -1f);

        for (int i = 1; i < this.SegmentCount; i++)
        {
            RopeSegment firstSegment = this.ropeSegments[i];
            Vector2 velocity = firstSegment.posNow - firstSegment.posOld;
            if (velocity.magnitude > MaxVelocity) velocity *= (MaxVelocity / velocity.magnitude);
            firstSegment.posOld = firstSegment.posNow;
            firstSegment.posNow += velocity;
            firstSegment.posNow += forceGravity * Time.fixedDeltaTime;
            this.ropeSegments[i] = firstSegment;
        }

        //CONSTRAINTS
        for (int i = 0; i < 50; i++)
        {
            this.ApplyConstraint();
        }
    }

    private void ApplyConstraint()
    {
        //Constrant to First Point
        if (ConnectA != null)
        {
            RopeSegment firstSegment = this.ropeSegments[0];
            firstSegment.posNow = this.ConnectA.position;
            this.ropeSegments[0] = firstSegment;
        }

        //Constrant to Second Point 
        if (ConnectB != null)
        {
            int ind = Mathf.RoundToInt(ConnectBPosition * (ropeSegments.Count - 1));
            RopeSegment endSegment = ropeSegments[ind];
            endSegment.posNow = ConnectB.position;
            ropeSegments[ind] = endSegment;
        }
        
        for (int i = 0; i < this.SegmentCount - 1; i++)
        {
            RopeSegment firstSeg = this.ropeSegments[i];
            RopeSegment secondSeg = this.ropeSegments[i + 1];

            float dist = (firstSeg.posNow - secondSeg.posNow).magnitude;
            float error = Mathf.Abs(dist - this.SegmentLength);
            Vector2 changeDir = Vector2.zero;

            if (dist > SegmentLength)
            {
                changeDir = (firstSeg.posNow - secondSeg.posNow).normalized;
            }
            else if (dist < SegmentLength)
            {
                changeDir = (secondSeg.posNow - firstSeg.posNow).normalized;
            }

            Vector2 changeAmount = changeDir * error;
            if (i != 0)
            {
                firstSeg.posNow -= changeAmount * 0.5f;
                this.ropeSegments[i] = firstSeg;
                secondSeg.posNow += changeAmount * 0.5f;
                this.ropeSegments[i + 1] = secondSeg;
            }
            else
            {
                secondSeg.posNow += changeAmount;
                this.ropeSegments[i + 1] = secondSeg;
            }
        }
    }

    private void DrawRope()
    {
        float lineWidth = this.LineWidth;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        Vector3[] ropePositions = new Vector3[this.SegmentCount];
        for (int i = 0; i < this.SegmentCount; i++)
        {
            ropePositions[i] = this.ropeSegments[i].posNow;
        }

        lineRenderer.positionCount = ropePositions.Length;
        lineRenderer.SetPositions(ropePositions);
    }

    public struct RopeSegment
    {
        public Vector2 posNow;
        public Vector2 posOld;

        public RopeSegment(Vector2 pos)
        {
            this.posNow = pos;
            this.posOld = pos;
        }
    }
}
