using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerEquipState : PlayerMovementState
{
    public override void Enter()
    {
        reusableData.MovementSpeedModifier = battleData.equipSpeedModifier;

        base.Enter();

        player.PlayAnimation("Equip");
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
            player.EquipWeapon(player.GetCurrentWeaponIndex());
        }
    }

    protected override void AddInputActionsCallbacks()
    {
        base.AddInputActionsCallbacks();

    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();
    }
}
