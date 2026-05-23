using UnityEngine;

public class BTIdleState : BTMovementState
{
    public override void Enter()
    {
        base.Enter();

        animator.applyRootMotion = false;
        reusableData.stateMovementSpeed = 0f;
        navMeshAgent.enabled = true;
        bullTank.PlayAnimation("Idle");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (foundTarget.GetCurrentTarget() != null)
        {
            if(targetDistance > attackData.attackRange)
            {
                bullTank.ChangeState(BTStateEnum.Run);
            }
            else if(stateTimer >= attackData.attackCooldown)
            {
                stateTimer = 0f;
                bullTank.ChangeState(BTStateEnum.NormalAttack);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
