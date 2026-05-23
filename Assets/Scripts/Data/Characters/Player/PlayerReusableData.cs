using UnityEngine;

public class PlayerReusableData
{
    public float MovementSpeedModifier = 1f;
    public float CurrentVerticalVelocity;
    public Vector3 CurrentHorizontalVelocity;
    public Vector2 MovementInput;
    public Vector3 CurrentTargetRotation;
    public Vector3 TimeToReachTargetRotation;
    public Vector3 DampedTargetRotationCurrentVelocity;
    public Vector3 DampedTargetRotationPassedTime;
    public float AttackDamageModifier = 1f;
    public float AttackDamageGain = 0f;
}
