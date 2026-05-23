using UnityEngine;

public class PlayerSprintState : PlayerGroundedState
{
    private Vector2 currentMovementInput;

    public override void Enter()
    {
        reusableData.MovementSpeedModifier = groundedData.SprintSpeedModifier;
        base.Enter();

        player.PlayAnimation("Sprint", 0.1f);

        currentMovementInput = reusableData.MovementInput;

        Rotate(currentMovementInput);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(!CheckMove())
        {
            player.ChangeState(PlayerStateEnum.SprintStop);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
