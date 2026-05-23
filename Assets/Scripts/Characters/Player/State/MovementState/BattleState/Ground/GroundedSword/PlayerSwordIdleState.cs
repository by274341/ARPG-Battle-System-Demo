using UnityEngine;

public class PlayerSwordIdleState : PlayerSwordMoveState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = battleData.SwordIdleSpeedModifier;

        player.PlayAnimation("SwordIdle");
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
            player.ChangeState(PlayerStateEnum.SwordRunStart);
        }
    }
}
