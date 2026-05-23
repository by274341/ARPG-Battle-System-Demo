using UnityEngine;

public class PlayerJumpEndState : PlayerAirborneState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = airborneData.JumpEndSpeedModifier;
        base.Enter();

        player.PlayAnimation("JumpEnd");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(IsAnimationEnd(1f) && !CheckMove())
        {
            player.ChangeState(PlayerStateEnum.Idle);
        }

        if(IsAnimationEnd(0.5f) && CheckMove())
        {
            player.ChangeState(PlayerStateEnum.Run);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

       
    }
}
