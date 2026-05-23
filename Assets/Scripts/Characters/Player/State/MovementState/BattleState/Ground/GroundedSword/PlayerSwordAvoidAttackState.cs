using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwordAvoidAttackState : PlayerGroundedSwordState
{

    public override void Enter()
    {
        base.Enter();

        player.GetHealthSystem().IsInvincible = true;
        reusableData.MovementSpeedModifier = 0f;

        AttackDirection();

        player.PlayAnimation("SwordAvoidAttack");

    }

    public override void Exit()
    {
        base.Exit();

        player.GetHealthSystem().IsInvincible = false;
        HealthSystem.perfectAvoid = false;
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f))
        {
            player.ChangeState(PlayerStateEnum.SwordIdle);
        }

        if (IsAnimationEnd(0.8f) && CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SwordRunStart);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void AttackMove()
    {
        player.GetCharacterController().Move(attackDirection * player.GetPlayerDate().battleData.avoidSpeedModifier * TimeFixedDeltaTime);
    }

    protected override void AddInputActionsCallbacks()
    {
        player.GetPlayerInput().playerActions.Attack.started += OnAttack;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        player.GetPlayerInput().playerActions.Attack.started -= OnAttack;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (IsAnimationEnd(0.8f))
        {
            player.SetCurrentHitIndex(2);
            player.ChangeState(PlayerStateEnum.SwordAttack);
        }
    }
}
