using UnityEngine;

public class EnemyReusableData
{
    public float MovementSpeedModifier = 1f;
    public bool needRotate = true;
    public float CurrentVerticalVelocity;
    public Vector3 CurrentHorizontalVelocity;
    public Quaternion CurrentTargetRotation;
    public float AttackDamageModifier = 1f;
    public float ConfrontationTimer = Random.Range(3, 5);
    public float AttackAnimatorMove;
}
