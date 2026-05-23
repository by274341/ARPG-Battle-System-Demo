using UnityEngine;

public class EnemyLightAttack : EnemyAttackState
{
    public override void Enter()
    {
        base.Enter();

        EnemyAttackConfig.Instance.CurrentAttack = EnemyAttackConfig.Instance.LightAttack;

        reusableData.AttackAnimatorMove = battleData.LightAttack.AttackMoveDistance;

        healthSystem.IsInvincible = true;
        enemy.PlayAnimation(battleData.LightAttack.AttackName);

        lightAttack++;
    }

    public override void Exit()
    {
        base.Exit();

        healthSystem.IsInvincible = false;
    }

    public override void Update()
    {
        base.Update();

        if(IsAnimationEnd(0.8f))
        {
            if(lightAttack >= 2)
            {
                enemy.ChangeState(EnemyStateEnum.NormalAttack);
            }

            enemy.ChangeState(EnemyStateEnum.Attack);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
