using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDefenseLoopState : PlayerDefenseState
{
    public override void Enter()
    {
        base.Enter();

        player.PlayAnimation("DefenseLoop");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
