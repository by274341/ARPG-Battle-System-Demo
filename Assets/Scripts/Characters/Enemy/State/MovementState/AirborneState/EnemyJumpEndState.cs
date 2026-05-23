using UnityEngine;

public class EnemyJumpEndState : EnemyAirborneState
{
    public override void Enter()
    {
        base.Enter();

        enemy.PlayAnimation("SwordJump_End");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f))
        {
            enemy.ChangeState(EnemyStateEnum.Idle);
        }
    }
}
