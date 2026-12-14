using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicTorso : BodyPart
{
    public Collider2D MyCollider;
    public Rigidbody2D MyRigidBody;

    public int MaxLimbs { get; set; }
    public float StrengthMultiplier { get; set; }

    void Start()
    {
        if (ToPaint)
        {
            SpritePainter.Paint(Rend, HeldTexture, HeldColor);
        }

        HeldColor = Rend.color;

        MyRigidBody.mass = PhysicsConfig.TorsoMass;
        MyRigidBody.drag = PhysicsConfig.TorsoDrag;
        MyRigidBody.angularDrag = PhysicsConfig.TorsoAngularDrag;
        MyRigidBody.gravityScale = PhysicsConfig.GravityScale;
    }

    public override int OutputCount { get { return 4; } }

    public override double[] GetOutputValues() 
    {
        double[] returns = new double[OutputCount];
        returns[0] = MyCollider.IsTouchingLayers() ? 1.0 : 0.0;

        //velocity x
        float velocityX = MyRigidBody.velocity.x;
        if (velocityX < -PhysicsConfig.MesaurableVel) velocityX = -PhysicsConfig.MesaurableVel;
        if (velocityX > PhysicsConfig.MesaurableVel) velocityX = PhysicsConfig.MesaurableVel;
        velocityX = (velocityX + PhysicsConfig.MesaurableVel) / (2 * PhysicsConfig.MesaurableVel);

        returns[1] = velocityX;

        //velocity y
        float velocityY = MyRigidBody.velocity.y;
        if (velocityY < -PhysicsConfig.MesaurableVel) velocityY = -PhysicsConfig.MesaurableVel;
        if (velocityY > PhysicsConfig.MesaurableVel) velocityY = PhysicsConfig.MesaurableVel;
        velocityY = (velocityY + PhysicsConfig.MesaurableVel) / (2 * PhysicsConfig.MesaurableVel);

        returns[2] = velocityY;

        //angular velocity
        float angVelocity = MyRigidBody.angularVelocity;

        if (angVelocity < -PhysicsConfig.MesaurableAngVel) angVelocity = -PhysicsConfig.MesaurableAngVel;
        if (angVelocity > PhysicsConfig.MesaurableAngVel) angVelocity = PhysicsConfig.MesaurableAngVel;
        angVelocity = (angVelocity + PhysicsConfig.MesaurableAngVel) / (2 * PhysicsConfig.MesaurableAngVel);

        returns[3] = angVelocity;

        //returns[1] = myRigidBody.velocity.x;
        //returns[2] = myRigidBody.velocity.y;
        //returns[3] = myRigidBody.angularVelocity;

        return returns;
    }
}
