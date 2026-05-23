using System;
using UnityEngine;

public class BTNormalAttackState : BTMovementState
{
    private bool hasDamaged;

    public override void Enter()
    {
        base.Enter();

        reusableData.stateMovementSpeed = 0f;
        hasDamaged = true;

        bullTank.PlayAnimation("NormalAttack");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(IsAnimationEnd(0.45f) && hasDamaged)
        {
            normalAttackDamager.ActivateDamager();
            hasDamaged = false;
        }

        if(IsAnimationEnd(1f))
        {
            bullTank.ChangeState(BTStateEnum.Idle);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void HealthSystem_OnHit(object sender, EventArgs empty)
    {
        base.HealthSystem_OnHit(sender, empty);

        hasDamaged = false;
    }
}
