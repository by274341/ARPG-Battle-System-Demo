using UnityEngine;

public class PlayerSprintStopState : PlayerGroundedState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = 0f;
        base.Enter();

        player.PlayAnimation("SprintStop", 0.1f);

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        player.GetCharacterController().Move(player.transform.forward * groundedData.SprintStopMove * 0.1f);

        if(!CheckMove() && IsAnimationEnd(0.5f))
        {
            player.ChangeState(PlayerStateEnum.Idle);
        }

        if(CheckMove() && IsAnimationEnd(0.5f))
        {
            player.ChangeState(PlayerStateEnum.Run);
        }
    }
}
