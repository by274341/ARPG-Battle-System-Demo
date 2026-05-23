using UnityEngine;

public class EnemyAttackState : EnemyStateBase
{
    protected int lightAttack;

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

        if(IsAnimationEnd(0.8f))
        {
            healthSystem.ResetIsBeHit();
        }

        if(targetDistance > battleData.NormalAttackRadius && IsAnimationEnd(0.8f))
        {
            enemy.ChangeState(EnemyStateEnum.Walk);
        }

        if(targetDistance <= battleData.NormalAttackRadius && IsAnimationEnd(0.8f))
        {
            float randomAttack = Random.Range(0, 2);
            switch(randomAttack)
            {
                case 0:
                    enemy.ChangeState(EnemyStateEnum.LightAttack);
                    break;
                case 1:
                    enemy.ChangeState(EnemyStateEnum.NormalAttack);
                    break;
            }
        }

        if(targetDistance >= battleData.OutRadius && IsAnimationEnd(0.8f))
        {
            enemy.ChangeState(EnemyStateEnum.Walk);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        Vector3 direction = (enemy.GetFoundTarget().GetCurrentTarget().position - enemy.transform.position).normalized;
        direction.y = 0f;
        Quaternion angle = Quaternion.LookRotation(direction);
        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, angle, 2f * TimeFixedDeltaTime);

        if (enemy.GetCanAnimationMove())
        {
            enemy.GetCharacterController().Move(enemy.transform.forward * reusableData.AttackAnimatorMove * TimeFixedDeltaTime);
        }
    }
}
