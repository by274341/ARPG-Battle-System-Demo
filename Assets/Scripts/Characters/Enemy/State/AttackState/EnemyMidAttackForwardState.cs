using UnityEngine;

public class EnemyMidAttackForwardState : EnemyAttackState
{
    public override void Enter()
    {
        base.Enter();

        EnemyAttackConfig.Instance.CurrentAttack = EnemyAttackConfig.Instance.MidAttackForward;

        //reusableData.AttackAnimatorMove = EnemyAttackConfig.Instance.MidAttackForward.AttackDirection.z;
        //reusableData.AttackDamageModifier = EnemyAttackConfig.Instance.MidAttackForward.AttackDamageMultiple;

        enemy.PlayAnimation(EnemyAttackConfig.Instance.MidAttackForward.AttackName);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(0.8f))
        {
            int range = Random.Range(0, 2);
            switch(range)
            {
                case 0:
                    enemy.ChangeState(EnemyStateEnum.Walk);
                    break;
                case 1:
                    enemy.ChangeState(EnemyStateEnum.Attack);
                    break;
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
