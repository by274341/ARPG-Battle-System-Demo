using UnityEngine;

public class BTRunState : BTMovementState
{
    public override void Enter()
    {
        base.Enter();

        reusableData.stateMovementSpeed = baseBTData.runSpeed;

        bullTank.PlayAnimation("Run");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(foundTarget.GetCurrentTarget() == null)
        {
            bullTank.ChangeState(BTStateEnum.Idle);
        }

        if(targetDistance <= attackData.attackRange)
        {
            bullTank.ChangeState(BTStateEnum.NormalAttack);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
