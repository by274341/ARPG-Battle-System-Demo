using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwordMoveState : PlayerGroundedSwordState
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

        player.GetPlayerInput().playerActions.Jump.started += OnSwordJump;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        base.RemoveInputActionsCallbacks();

        player.GetPlayerInput().playerActions.Jump.started -= OnSwordJump;
    }

    private void OnSwordJump(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.SwordJump);
    }
}
