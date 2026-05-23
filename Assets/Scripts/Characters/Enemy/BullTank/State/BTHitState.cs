using System;
using UnityEngine;

public class BTHitState : BTStateBase
{
    public override void Enter()
    {
        base.Enter();

        bullTank.PlayAnimation("Hit");
        foundTarget.SetUseFanAngle(false);

        healthSystem.OnHit += OnHit;
    }

    public override void Exit()
    {
        base.Exit();

        healthSystem.OnHit -= OnHit;
    }

    public override void Update()
    {
        base.Update();

        if(IsAnimationEnd(1f))
        {
            bullTank.ChangeState(BTStateEnum.Idle);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(!IsAnimationEnd(0.4f))
        {
            HitMove();
        }
    }

    private void HitMove()
    {
        Vector3 rootMotionVelocity = bullTank.GetRootMotionWorld(TimeFixedDeltaTime);
        Vector3 logicVelocity = healthSystem.GetHitDistance();

        Vector3 finalVelocity = Vector3.Lerp(rootMotionVelocity, logicVelocity, baseBTData.rootMotionWeight);

        bullTank.GetCharacterController().Move(finalVelocity * TimeFixedDeltaTime);
    }

    private void OnHit(object sender, EventArgs empty)
    {
        bullTank.PlayAnimation("Hit");
    }
}
