using UnityEngine;

public class PlayerSwordRunState : PlayerSwordMoveState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = battleData.SwordRunSpeedModifier;

        player.PlayAnimation("SwordRun",0f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (!CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SwordRunEnd);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
