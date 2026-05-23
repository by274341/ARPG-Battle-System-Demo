using UnityEngine;

public class EnemyGroundedState : EnemyMovementState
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

        if(!enemy.CheckGrounded())
        {
            enemy.ChangeState(EnemyStateEnum.Fall);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
