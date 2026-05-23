using UnityEngine;

public class PlayerUnEquipState : PlayerGroundedBattleState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = battleData.unEquipSpeedModifier;

        base.Enter();

        player.PlayAnimation("UnEquip");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (IsAnimationEnd(0.9f))
        {
            player.ChangeState(PlayerStateEnum.Idle);
        }
    }
}
