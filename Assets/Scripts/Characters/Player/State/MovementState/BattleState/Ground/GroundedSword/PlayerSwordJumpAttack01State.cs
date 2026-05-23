using UnityEngine;

public class PlayerSwordJumpAttack01State : PlayerAirborneSwordState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = 0f;

        Player.isGravity = false;

        AttackDirection();

        player.PlayAnimation("JumpAttack01");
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
            player.ChangeState(PlayerStateEnum.SwordFall);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void AttackMove()
    {
        direction.y = battleData.SwordJumpAttack.AttackMoveDistanceY;

        player.GetCharacterController().Move(direction * TimeFixedDeltaTime);
    }
}
