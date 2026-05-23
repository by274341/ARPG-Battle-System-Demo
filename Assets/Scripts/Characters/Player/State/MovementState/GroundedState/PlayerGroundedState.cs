using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGroundedState : PlayerMovementState
{
    public override void Enter()
    {
        base.Enter();

        Player.isGravity = true;
        reusableData.CurrentHorizontalVelocity = groundedData.BaseSpeed * reusableData.MovementSpeedModifier * reusableData.MovementInput;
        reusableData.CurrentVerticalVelocity = player.GetPlayerDate().baseData.groundGravity;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(!player.GetIsGrounded() && player.GetCurrentState() != PlayerStateEnum.Jump && IsAnimationEnd(0.3f) && player.GetIsFalling())
        {
            if(Player.isAttackState)
            {
                player.ChangeState(PlayerStateEnum.SwordFall);
            }
            else
            {
                player.ChangeState(PlayerStateEnum.Fall);
            }
                
        }
    }

    protected override void AddInputActionsCallbacks()
    {
        base.AddInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Sprint.started += OnSprintStarted;
        player.GetPlayerInput().playerActions.Jump.started += OnJumpStarted;
        player.GetPlayerInput().playerActions.Equip.started += OnEquipStarted;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Sprint.started -= OnSprintStarted;
        player.GetPlayerInput().playerActions.Jump.started -= OnJumpStarted;
        player.GetPlayerInput().playerActions.Equip.started -= OnEquipStarted;
    }

    protected virtual void  OnSprintStarted(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.Sprint);
    }

    protected virtual void OnJumpStarted(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.Jump);
    }

    protected virtual void OnEquipStarted(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.Equip);
    }
}
