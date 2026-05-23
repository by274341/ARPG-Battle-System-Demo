using UnityEngine;

public class EnemyMidAttackJumpBackState : EnemyAttackState
{
    private Vector3 targetPosition;
    private Vector3 myPosition;

    public override void Enter()
    {
        base.Enter();

        targetPosition = enemy.GetFoundTarget().GetCurrentTarget().position;
        targetPosition.y = 0f;
        myPosition = enemy.transform.position;
        myPosition.y = 0f;

        healthSystem.IsInvincible = true;
        reusableData.AttackAnimatorMove = battleData.MidAttackJumpBack.AttackMoveDistance;
        enemy.PlayAnimation(battleData.MidAttackJumpBack.AttackName);
    }

    public override void Exit()
    {
        base.Exit();

        healthSystem.IsInvincible = false;
    }

    public override void Update()
    {
        if(IsAnimationEnd(0.8f))
        {
            enemy.ChangeState(EnemyStateEnum.AfarAttack1);
        }
    }

    public override void FixedUpdate()
    {
        if(Vector3.Distance(myPosition,targetPosition) <= battleData.AfarAttackRadius)
        {
            Vector3 moveDirection = (myPosition - targetPosition).normalized;

            enemy.GetCharacterController().Move(moveDirection * reusableData.AttackAnimatorMove * TimeFixedDeltaTime);
        }
    }
}
