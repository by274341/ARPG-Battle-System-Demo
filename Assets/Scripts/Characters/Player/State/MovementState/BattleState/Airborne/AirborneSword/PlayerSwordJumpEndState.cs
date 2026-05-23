using UnityEngine;

public class PlayerSwordJumpEndState : PlayerAirborneSwordState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = airborneData.JumpEndSpeedModifier;
        base.Enter();

        Player.isAttackState = true;

        player.PlayAnimation("SwordJump_End");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f) && !CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SwordIdle);
        }

        if (IsAnimationEnd(0.6f) && CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SwordRunStart);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();


    }
}
