using UnityEngine;

public class PlayerJumpState : PlayerGroundedState
{
    float jumpSpeedModifier = 0f;

    public override void Enter()
    {
        reusableData.MovementSpeedModifier *= 0.5f;
        base.Enter();

        player.PlayAnimation("Jump");

        jumpSpeedModifier = groundedData.JumpSpeedModifier;

        if (GetMovementDirection() == Vector3.zero)
        {
            movementDirection = Vector3.zero;
        }
        else
        {
            movementDirection = GetTargetRotationDirection(reusableData.CurrentTargetRotation.y);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(jumpSpeedModifier <= 0f)
        {
            player.ChangeState(PlayerStateEnum.Fall);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(jumpSpeedModifier > 0f)
        {
            jumpSpeedModifier += player.GetPlayerDate().baseData.gravity * TimeFixedDeltaTime;
        }
        else
        {
            jumpSpeedModifier = 0f;
        }

            reusableData.CurrentVerticalVelocity = jumpSpeedModifier;

        reusableData.CurrentHorizontalVelocity.x = movementDirection.x * GetMovementSpeed();
        reusableData.CurrentHorizontalVelocity.z = movementDirection.z * GetMovementSpeed();

        UpdateMovementSpeed(new Vector3(reusableData.CurrentHorizontalVelocity.x,
            reusableData.CurrentVerticalVelocity, reusableData.CurrentHorizontalVelocity.z));
    }
}