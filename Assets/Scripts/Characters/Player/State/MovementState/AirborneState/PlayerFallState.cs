using UnityEngine;

public class PlayerFallState : PlayerAirborneState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = 0.3f;
        base.Enter();

        Player.isGravity = true;

        player.PlayAnimation("Fall");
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
            player.ChangeState(PlayerStateEnum.JumpEnd);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
