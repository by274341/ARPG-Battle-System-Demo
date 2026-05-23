using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDefenseState : PlayerEquipState
{

    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = battleData.DefenseLoopSpeedModifier;

        player.GetHealthSystem().IsInvincible = true;
        player.GetHealthSystem().IsDefense = true;
        battleData.canBeUpdateDefense = false;

        player.PlayAnimation("DefenseStart");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(player.GetHealthSystem().GetIsBeHit())
        {
            Vector3 targetDirection = player.GetHealthSystem().GetHitDistance();
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRotation, battleData.DefenseHitRotationSpeed * TimeDeltaTime);
        }

        if (IsAnimationEnd(0.8f))
        {
            player.ChangeState(PlayerStateEnum.DefenseLoop);
            return;
        }
    }

    protected override void AddInputActionsCallbacks()
    {
        base.AddInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Defense.canceled += OnDefenseCanceled;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Defense.canceled -= OnDefenseCanceled;
    }

    private void OnDefenseCanceled(InputAction.CallbackContext context)
    {

        player.ChangeState(PlayerStateEnum.DefenseEnd);
    }
}
