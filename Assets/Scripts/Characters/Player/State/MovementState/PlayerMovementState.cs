using UnityEditor.Overlays;
using UnityEngine;

public class PlayerMovementState : PlayerStateBase
{
    protected Vector3 movementDirection;
    protected Vector3 direction;
    protected Vector3 attackDirection;

    public override void Init(IStateMachineOwner owner)
    {
        base.Init(owner);

        reusableData.TimeToReachTargetRotation.y = 0.14f;
        reusableData.DampedTargetRotationCurrentVelocity.y = player.GetPlayerDate().baseData.rotateSpeed;
    }

    public override void Enter()
    {
        base.Enter();

        Player.isAttackState = false;

        AddInputActionsCallbacks();
    }

    public override void Exit()
    {
        base.Exit();

        RemoveInputActionsCallbacks();
    }

    public override void Update()
    {
        GetMovementInput();
    }

    public override void FixedUpdate()
    {
        if (reusableData.MovementSpeedModifier == 0f && player.GetCanAnimationMove())
        {
            AttackMove();
        }
        else
        {
            if (player.CheckGrounded() || !Player.isGravity)
            {
                Move(GetMovementDirection());
            }
            else
            {
                UpdateVerticalVelocity();
            }
        }
            
    }

    protected virtual void AttackMove()
    {
        
    }

    protected void AttackDirection(bool useCamera = true)
    {
        if (player.GetFoundTarget().GetCurrentTarget() == null)
        {
            if (useCamera)
            {

                Vector3 cameraTransform = player.GetCameraTransform().position;
                cameraTransform.y = player.transform.position.y;

                direction = (player.transform.position - cameraTransform).normalized;
            }
            else
            {
                direction = player.transform.forward;
            }

        }
        else
        {
            Vector3 targetTransform = player.GetFoundTarget().GetCurrentTarget().position;
            targetTransform.y = player.transform.position.y;

            direction = (targetTransform - player.transform.position).normalized;
        }

        attackDirection = direction;

        player.transform.rotation = Quaternion.LookRotation(attackDirection);
    }

    /// <summary>
    /// 人物移动
    /// </summary>
    /// <param name="movementDirection">移动方向</param>
    protected void Move(Vector3 movementDirection)
    {
        if (!CheckMove() || reusableData.MovementSpeedModifier == 0f)
        {
            return;
        }

        float movementSpeed = GetMovementSpeed();
        float targetRotationYAngle = Rotate(movementDirection);
        Vector3 targetRotationDirection = GetTargetRotationDirection(targetRotationYAngle);
        reusableData.CurrentHorizontalVelocity = targetRotationDirection * movementSpeed;

        UpdateMovementSpeed(reusableData.CurrentHorizontalVelocity);

    }

    public void UpdateVerticalVelocity()
    {
        if (!Player.isGravity) return;

        ApplyGravity();

        float movementSpeed = GetMovementSpeed();
        float targetRotationYAngle = Rotate(GetMovementDirection());
        Vector3 targetRotationDirection = GetTargetRotationDirection(targetRotationYAngle);
        reusableData.CurrentHorizontalVelocity = targetRotationDirection * movementSpeed;
        player.GetCharacterController().Move(new Vector3(reusableData.CurrentHorizontalVelocity.x, reusableData.CurrentVerticalVelocity, reusableData.CurrentHorizontalVelocity.z) * TimeFixedDeltaTime);
    }

    private void ApplyGravity()
    {
        if (player.CheckGrounded())
        {
            reusableData.CurrentVerticalVelocity = player.GetPlayerDate().baseData.groundGravity * TimeFixedDeltaTime;
        }
        else
        {
            reusableData.CurrentVerticalVelocity += player.GetPlayerDate().baseData.gravity * TimeFixedDeltaTime;
        }
    }

    protected void UpdateMovementSpeed(Vector3 targetRotationDirection)
    {
        player.GetCharacterController().Move(targetRotationDirection * TimeFixedDeltaTime);
    }

    protected Vector3 GetTargetRotationDirection(float directionAngle)
    {
        return Quaternion.Euler(0f, directionAngle, 0f) * Vector3.forward;
    }

    protected float Rotate(Vector3 movementDirection)
    {
        float directionAngle = UpdateTargetRotation(movementDirection);

        RotateTowardTargetRotation(directionAngle);

        return directionAngle;
    }

    protected void RotateTowardTargetRotation(float directionAngle)
    {
        float currentYAngle = player.transform.rotation.eulerAngles.y;

        if (currentYAngle == directionAngle)
        {
            return;
        }

        float smoothedYAngle = Mathf.SmoothDampAngle(currentYAngle, directionAngle,
            ref reusableData.DampedTargetRotationCurrentVelocity.y,
            reusableData.TimeToReachTargetRotation.y - reusableData.DampedTargetRotationPassedTime.y);

        reusableData.DampedTargetRotationPassedTime.y += TimeFixedDeltaTime;

        player.transform.eulerAngles = new Vector3(0f, smoothedYAngle, 0f);
    }

    protected float UpdateTargetRotation(Vector3 direction)
    {
        float directionAngle = GetDirectionAngle(direction);

        directionAngle = AddCameraRotateToAngle(directionAngle);

        if (directionAngle != reusableData.CurrentTargetRotation.y)
        {
            UpdateTargetRotationData(directionAngle);
        }

        return directionAngle;
    }

    private void UpdateTargetRotationData(float directionAngle)
    {
        reusableData.CurrentTargetRotation.y = directionAngle;
        reusableData.DampedTargetRotationPassedTime.y = 0f;
    }

    private float AddCameraRotateToAngle(float directionAngle)
    {
        directionAngle += player.GetCameraTransform().eulerAngles.y;

        if (directionAngle > 360f)
        {
            directionAngle -= 360f;
        }

        return directionAngle;
    }

    protected float GetDirectionAngle(Vector3 direction)
    {
        float directionAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        if (directionAngle < 0f)
        {
            directionAngle += 360f;
        }

        return directionAngle;
    }

    protected void GetMovementInput()
    {
        reusableData.MovementInput = playerInput.playerActions.PlayerMove.ReadValue<Vector2>();
    }

    protected float GetMovementSpeed()
    {
        return groundedData.BaseSpeed * reusableData.MovementSpeedModifier;
    }

    protected Vector3 GetMovementDirection()
    {
        return new Vector3(reusableData.MovementInput.x, 0f, reusableData.MovementInput.y).normalized;
    }

    /// <summary>
    /// 更新人物八方向
    /// </summary>
    /// <param name="direction">目标方向</param>
    /// <param name="DirX">控制动画的X方向的float</param>
    /// <param name="DirZ">控制动画Z方向的float</param>
    protected void UpdateBlendTreeMove(Vector3 direction, string DirX, string DirZ)
    {
        Vector3 targetDirection = GetCardinalDirection(direction);
        Vector3 localDir = player.transform.InverseTransformDirection(targetDirection);

        Animator anim = player.GetAnimator();
        anim.SetFloat(DirX, localDir.x);
        anim.SetFloat(DirZ, localDir.z);
    }

    private Vector3 GetCardinalDirection(Vector3 direction)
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

    protected bool CheckMove()
    {
        if (reusableData.MovementInput != Vector2.zero)
        {
            return true;
        }

        return false;
    }

    protected virtual void AddInputActionsCallbacks()
    {

    }

    protected virtual void RemoveInputActionsCallbacks()
    {

    }
}
