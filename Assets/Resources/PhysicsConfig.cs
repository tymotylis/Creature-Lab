using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PhysicsConfig
{
    public const float EndVelocityTolerance = 0.25f; //0.25f
    public const float StabilizationTime = 0.1f;
    public static float MaxWalkTime = 1;
    public const float MaxHeight = 50;
    public const float FloorHeight = -3.5f;
    public static float MaxStabilizationTime = 5;
    public const float AllowedPortionInAir = 1f; //0.1f
    public const float EndOrientationTolerance = 0.05f;//0.05f;
    public const float MesaurableVel = 10;
    public const float MesaurableAngVel = 360;
    public const float minStepDuration = 0.25f;
    public const float GlobalStrengthMultiplier = 1.0f;

    public const float FPSFloor = 20;
    public const float FPSCeil = 25;

    public const float TorsoMass = 1;
    public const float TorsoDrag = 0.5f;
    public const float TorsoAngularDrag = 0.5f;


    public const float GravityScale = 1;
    public const float TimeScale = 2f;
    public const float HeadTowardsPoseScalar = 0.05f;

    public static float SigmaMultiplier = 1; //strength of the mutations
    public static float MutationQuantityMultiplier = 1; //the number of mutations (range is 1-3 mutations)
    public static float MutationProportionMultiplier = 1; //the number of mutations (start is 2%)
}
