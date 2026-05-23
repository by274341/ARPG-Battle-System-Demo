using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwordAttackState : PlayerGroundedSwordState
{
    private bool canShake;
    private int currentHitIndex;
    public float currentSpeedModifier;

    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = 0f;

        player.CanNextAttack();

        AttackDirection();

        Attack();
    }

    public override void Exit()
    {
        base.Exit();

        player.ResetCurrentHitIndex();
    }

    public override void Update()
    {
        base.Update();

        if (!player.GetCanNextAttack() && IsAnimationEnd(1f))
        {
            player.ResetCurrentHitIndex();

            player.ChangeState(PlayerStateEnum.SwordIdle);
        }

        if (!player.GetCanNextAttack() && IsAnimationEnd(0.8f) && CheckMove())
        {
            player.ResetCurrentHitIndex();

            player.ChangeState(PlayerStateEnum.SwordRunStart);
        }
    }

    public override void FixedUpdate()
    {
        AttackDirection(false);

        base.FixedUpdate();

        if (canShake)
        {
            switch(currentHitIndex)
            {
                case 0:
                    if(IsAnimationEnd(0.1f))
                    {
                        CameraShakeManager.Instance.UpdateScreenShakeFromShakeData(shakeDataList[1], impulseSource);
                        canShake = false;
                    }
                    break;
                case 1:
                    if (IsAnimationEnd(0.1f))
                    {
                        CameraShakeManager.Instance.UpdateScreenShakeFromShakeData(shakeDataList[2], impulseSource);
                        canShake = false;
                    }
                    break;
                case 2:
                    if (IsAnimationEnd(0.1f))
                    {
                        CameraShakeManager.Instance.UpdateScreenShakeFromShakeData(shakeDataList[1], impulseSource);
                        canShake = false;
                    }
                    break;
                case 3:
                    if (IsAnimationEnd(0.2f))
                    {
                        CameraShakeManager.Instance.UpdateScreenShakeFromShakeData(shakeDataList[2], impulseSource);
                        canShake = false;
                    }
                    break;
            }

            
        }
    }

    protected override void AttackMove()
    {
        player.GetCharacterController().Move(attackDirection * currentSpeedModifier * TimeFixedDeltaTime);
    }

    private void Attack()
    {
        currentHitIndex = player.GetCurrentHitIndex();

        if (!player.GetCanNextAttack())
        {
            return;
        }

        canShake = true;

        if (player.GetFoundTarget().GetCurrentTarget() != null)
        {
            Vector3 targetDirection = (player.GetFoundTarget().GetCurrentTarget().position - player.transform.position).normalized;
            targetDirection.y = 0f;
            player.transform.rotation = Quaternion.LookRotation(targetDirection);
        }

        currentSpeedModifier = battleData.SwordCombo[currentHitIndex].AttackMoveDistance;

        player.PlayAnimation(battleData.SwordCombo[currentHitIndex].AttackName, 0f);
        player.ResetCanNextAttack();

        player.UpdateNextHitNext(PlayerWeaponEnum.Sword);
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
        Attack();
    }

    protected override void OnAvoidStarted(InputAction.CallbackContext context)
    {
        if(IsAnimationEnd(0.3f))
        {
            base.OnAvoidStarted(context);
        }
    }
}
