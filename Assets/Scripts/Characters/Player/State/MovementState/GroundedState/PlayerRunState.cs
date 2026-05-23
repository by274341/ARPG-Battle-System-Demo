using UnityEngine;

public class PlayerRunState : PlayerGroundedState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = groundedData.RunSpeedModifier;
        base.Enter();

        player.PlayAnimation("Run",0.1f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(!CheckMove())
        {
            player.ChangeState(PlayerStateEnum.Idle);
        }
    }
}
