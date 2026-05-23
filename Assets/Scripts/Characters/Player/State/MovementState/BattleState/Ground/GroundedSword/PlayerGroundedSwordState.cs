using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGroundedSwordState : PlayerGroundedBattleState
{
    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }

    protected override void AddInputActionsCallbacks()
    {
        base.AddInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Attack.started += OnAttack;
        player.GetPlayerInput().playerActions.JumpAttackSkill.started += OnJumpAttack;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Attack.started -= OnAttack;
        player.GetPlayerInput().playerActions.JumpAttackSkill.started -= OnJumpAttack;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.SwordAttack);
    }

    private void OnJumpAttack(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.SwordJumpAttack);
    }
}
