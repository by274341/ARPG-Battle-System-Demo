
using UnityEngine;

public class EnemyIdleState : EnemyStateBase
{

    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = 0f;

        enemy.PlayAnimation("SwordIdle");
    }

    public override void Exit()
    {
        base.Exit();

    }

    public override void Update()
    {
        base.Update();

        if(targetTransform == null)
        {
            return;
        }

        if (targetDistance >= enemy.GetFoundTarget().GetFoundRadius() / 7f && targetDistance <= enemy.GetFoundTarget().GetFoundRadius() / 5f)
        {

            int range = Random.Range(0, 5);
            switch (range)
            {
                case 0:
                        enemy.ChangeState(EnemyStateEnum.MidAttackJumpBack);
                    break;
                default:
                        enemy.ChangeState(EnemyStateEnum.MidAttackForward);
                    break;
            }

            return;
        }

        if (targetDistance <= enemy.GetFoundTarget().GetFoundRadius())
        {
            enemy.ChangeState(EnemyStateEnum.Walk);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
