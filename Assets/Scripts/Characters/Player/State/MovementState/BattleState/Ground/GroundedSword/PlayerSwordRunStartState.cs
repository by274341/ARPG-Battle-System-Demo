using UnityEngine;

public class PlayerSwordRunStartState : PlayerSwordMoveState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = battleData.SwordRunSpeedModifier;

        player.PlayAnimation("SwordRun_Start");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(CheckMove() && IsAnimationEnd(1f))
        {
            player.ChangeState(PlayerStateEnum.SwordRun);
        }

        if(!CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SwordRunEnd);
        }
    }
}
