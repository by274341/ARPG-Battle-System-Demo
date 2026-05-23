using System;
using UnityEngine;

[Serializable]
public class PlayerGroundedData
{
    public float BaseSpeed;

    [Header("IdleData")]
    public float IdleSpeedModifier;

    [Header("RunData")]
    public float RunSpeedModifier;

    [Header("JumpData")]
    public float JumpSpeedModifier;

    [Header("SprintData")]
    public float SprintSpeedModifier;
    public float SprintStopMove;

    [Header("Check")]
    public float CheckGroundDistance;
}
