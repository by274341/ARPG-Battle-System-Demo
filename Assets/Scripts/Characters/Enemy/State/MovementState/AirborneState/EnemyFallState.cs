using UnityEngine;

public class EnemyFallState : EnemyAirborneState
{
    public override void Enter()
    {
        base.Enter();

        enemy.PlayAnimation("SwordJump_Loop");
    }
    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (enemy.CheckGrounded() && IsAnimationEnd(0.3f))
        {
            enemy.ChangeState(EnemyStateEnum.JumpEnd);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
