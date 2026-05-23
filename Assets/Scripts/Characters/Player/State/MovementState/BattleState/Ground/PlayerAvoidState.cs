using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAvoidState : PlayerEquipState
{
    private bool checkMove;
    private bool checkPerfectAvoid;

    public override void Enter()
    {
        reusableData.MovementSpeedModifier = 0f;

        base.Enter();

        player.GetPlayerDate().battleData.isAvoid = true;

        checkMove = CheckMove();

        player.GetHealthSystem().IsInvincible = true;

        if (!CheckMove())
        {
            player.PlayAnimation("Avoid_B");
        }
        else
        {
            player.PlayAnimation("Avoid_F");
        }

        player.GetPlayerInput().StartDisableActionFor(player.GetPlayerInput().playerActions.PlayerMove);
    }

    public override void Exit()
    {
        base.Exit();

        HealthSystem.perfectAvoid = false;

        player.GetHealthSystem().IsInvincible = false;

        player.GetPlayerInput().OverDisableActionFor(player.GetPlayerInput().playerActions.PlayerMove);
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f))
        {
            player.GetPlayerInput().OverDisableActionFor(player.GetPlayerInput().playerActions.PlayerMove);

            if (CheckMove())
            {
                player.ChangeState(PlayerStateEnum.SwordRunStart);
            }
            else
            {
                player.ChangeState(PlayerStateEnum.SwordIdle);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (HealthSystem.perfectAvoid)
        {
            GameTimerManager.Instance.TriggerPerfectAvoidForDuration(battleData.perfectAvoidTimeScale, battleData.perfectAvoidDuration);
            checkPerfectAvoid = true;
        }

        if (player.GetCanAnimationMove())
        {
            if (!checkMove)
            {
                player.GetCharacterController().Move(-player.transform.forward * battleData.avoidSpeedModifier * TimeFixedDeltaTime);

                return;
            }
            else
            {
                player.GetCharacterController().Move(player.transform.forward * battleData.avoidSpeedModifier * TimeFixedDeltaTime);

                return;
            }
        }
    }

    protected override void AttackMove()
    {
        if (!checkMove)
        {
            player.GetCharacterController().Move(-player.transform.forward * battleData.avoidSpeedModifier * TimeFixedDeltaTime);
        }
        else
        {
            player.GetCharacterController().Move(player.transform.forward * battleData.avoidSpeedModifier * TimeFixedDeltaTime);
        }
    }

    protected override void AddInputActionsCallbacks()
    {
        base.AddInputActionsCallbacks();

            player.GetPlayerInput().playerActions.Attack.started += OnAttack;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Attack.started -= OnAttack;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (checkPerfectAvoid)
        {
            HealthSystem.perfectAvoid = false;
            checkPerfectAvoid = false;

            player.ChangeState(PlayerStateEnum.SwordAvoidAttack);
        }

    }
}
