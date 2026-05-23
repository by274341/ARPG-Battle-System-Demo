using UnityEngine;

public class EnemyNormalAttackState : EnemyAttackState
{
    public override void Enter()
    {
        base.Enter();

        EnemyAttackConfig.Instance.CurrentAttack = EnemyAttackConfig.Instance.NormalAttack;

        reusableData.AttackAnimatorMove = battleData.NormalAttack.AttackMoveDistance;

        enemy.PlayAnimation(EnemyAttackConfig.Instance.NormalAttack.AttackName);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(targetDistance > battleData.NormalAttackRadius)
        {
            enemy.ChangeState(EnemyStateEnum.Attack);
        }

        if(IsAnimationEnd(0.8f))
        {
            enemy.ChangeState(EnemyStateEnum.Attack);
        }
    }
}
