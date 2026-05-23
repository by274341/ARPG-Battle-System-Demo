using Unity.Mathematics;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class EnemyMovementState : EnemyStateBase
{
    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if(enemy.CheckGrounded() || !Enemy.isGravity)
        {
            Move();
        }
        else
        {
            UpdateVerticalVelocity();
        }
    }

    private void Move()
    {
        Vector3 moveDirection = GetMoveDirection();
        float movementSpeed = GetMovementSpeed();
        Quaternion targetDirection = Rotate(moveDirection);
        if (targetDistance >= enemy.GetFoundTarget().GetFoundRadius() / 6f)
        {
            Vector3 targetVec3 = GetTargetRotationDirection(targetDirection);
            reusableData.CurrentHorizontalVelocity = targetVec3 * movementSpeed;
            UpdateMovementSpeed(reusableData.CurrentHorizontalVelocity);
            UpdateBlendTreeMove(moveDirection,"DirX","DirZ");
        }
    }

    private void UpdateVerticalVelocity()
    {
        if (!Enemy.isGravity) return;

        ApplyGravity();
        float verticalVelocity = reusableData.CurrentVerticalVelocity;
        enemy.GetCharacterController().Move(new Vector3(0f, verticalVelocity, 0f) * TimeFixedDeltaTime);
    }

    private void ApplyGravity()
    {
        if (enemy.CheckGrounded())
        {
            reusableData.CurrentVerticalVelocity = enemy.GetEnemyData().baseData.groundGravity * TimeFixedDeltaTime;
        }
        else
        {
            reusableData.CurrentVerticalVelocity += enemy.GetEnemyData().baseData.gravity * TimeFixedDeltaTime;
        }

    }


    /// <summary>
    /// 更新人物八方向
    /// </summary>
    /// <param name="direction">目标方向</param>
    /// <param name="DirX">控制动画的X方向的float</param>
    /// <param name="DirZ">控制动画Z方向的float</param>
    protected void UpdateBlendTreeMove(Vector3 direction,string DirX,string DirZ)
    {
        Vector3 targetDirection = GetCardinalDirection(direction);
        Vector3 localDir = enemy.transform.InverseTransformDirection(targetDirection);

        Animator anim = enemy.GetAnimator();
        anim.SetFloat(DirX, localDir.x);
        anim.SetFloat(DirZ, localDir.z);
    }

    Vector3 GetCardinalDirection(Vector3 direction)
    {
        // 将方向转换为8向标准化
        float angle = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
        angle = (angle + 360 + 22.5f) % 360; // 添加22.5度偏移
        int octant = (int)(angle / 45f);

        switch (octant)
        {
            case 0: return Vector3.right;      // →
            case 1: return new Vector3(1, 0, 1); // ↗
            case 2: return Vector3.forward;    // ↑ 
            case 3: return new Vector3(-1, 0, 1);// ↖
            case 4: return Vector3.left;       // ←
            case 5: return new Vector3(-1, 0, -1);// ↙
            case 6: return Vector3.back;       // ↓
            case 7: return new Vector3(1, 0, -1);// ↘
            default: return Vector3.zero;
        }
    }

    protected void UpdateMovementSpeed(Vector3 currentHorizontalVelocity)
    {
        enemy.GetCharacterController().Move(currentHorizontalVelocity * TimeFixedDeltaTime);
    }

    protected float GetMovementSpeed()
    {
        return groundedData.BaseSpeed * reusableData.MovementSpeedModifier;
    }

    protected Vector3 GetMoveDirection()
    {
        Vector3 targetPosition = enemy.GetFoundTarget().GetCurrentTarget().position;

        Vector3 moveDirection = (targetPosition - enemy.transform.position).normalized;
        moveDirection.y = 0f;

        return moveDirection;
    }

    private Quaternion Rotate(Vector3 moveDirection)
    {
        Quaternion targetDirection;

        if (reusableData.needRotate)
        {
            targetDirection = Quaternion.LookRotation(moveDirection);

            enemy.transform.rotation = Quaternion.Lerp(enemy.transform.rotation, targetDirection, enemyData.baseData.rotateTimer * TimeFixedDeltaTime);
        }
        else
        {
            targetDirection = enemy.transform.rotation;
        }

        reusableData.CurrentTargetRotation = targetDirection;
        return targetDirection;
    }

    private Vector3 GetTargetRotationDirection(Quaternion targetDirection)
    {
        return targetDirection * Vector3.forward;
    }
}
