using UnityEngine;

public class PlayerSwordJumpState : PlayerGroundedState
{
    float jumpSpeedModifier = 0f;

    public override void Enter()
    {
        reusableData.MovementSpeedModifier *= 0.5f;
        base.Enter();

        Player.isAttackState = true;

        player.PlayAnimation("SwordJump_Start");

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

        if (jumpSpeedModifier <= 0f && IsAnimationEnd(0.3f) && player.GetIsGrounded())
        {
            player.ChangeState(PlayerStateEnum.SwordJumpEnd);
            return;
        }

        if (jumpSpeedModifier <= 0f)
        {
            player.ChangeState(PlayerStateEnum.SwordFall);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (jumpSpeedModifier > 0f)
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
