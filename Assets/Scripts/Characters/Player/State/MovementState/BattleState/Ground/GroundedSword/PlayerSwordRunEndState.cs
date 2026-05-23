using UnityEngine;

public class PlayerSwordRunEndState : PlayerSwordMoveState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = battleData.SwordRunEndSpeedModifier;

        if(player.GetPreState() == PlayerStateEnum.SwordRunStart)
        {
            player.PlayAnimation("SwordRun_End",0.8f);
        }
        else
        {
            player.PlayAnimation("SwordRun_End",0.1f);
        }


    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f))
        {
            if (CheckMove())
            {
                player.ChangeState(PlayerStateEnum.SwordRunStart);
            }
            else
            {
                player.ChangeState(PlayerStateEnum.SwordIdle);
            }
        }
    }
}
