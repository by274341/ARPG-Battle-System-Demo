using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = groundedData.IdleSpeedModifier;
        base.Enter();

        player.PlayAnimation("Idle1");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(CheckMove())
        {
            player.ChangeState(PlayerStateEnum.Run);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
