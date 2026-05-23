using UnityEngine;

public class PlayerSwordFallState : PlayerAirborneSwordState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = 0.3f;
        base.Enter();

        Player.isGravity = true;

        player.PlayAnimation("SwordJump_Loop");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.GetIsGrounded() && IsAnimationEnd(0.3f))
        {
            player.ChangeState(PlayerStateEnum.SwordJumpEnd);
        }
    }
}
