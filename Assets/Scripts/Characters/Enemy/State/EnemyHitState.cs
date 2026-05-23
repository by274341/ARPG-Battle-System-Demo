using System;
using UnityEngine;

public class EnemyHitState : EnemyStateBase
{
    private float range;

    public override void Enter()
    {
        base.Enter();

        //reusableData.MovementSpeedModifier = 0f;

        Enemy.isGravity = false;
        range = UnityEngine.Random.Range(2f, 3f);

        if(!enemy.GetTargetAtForward())
        {
            enemy.PlayAnimation("Hit_B");
        }
        else
        {
            enemy.PlayAnimation("Hit_F");
        }

        healthSystem.OnHit += OnHit;
    }

    public override void Exit()
    {
        base.Exit();

        Enemy.isGravity = true;
        healthSystem.OnHit -= OnHit;
    }

    public override void Update()
    {
        base.Update();

        if(!enemy.CheckGrounded() && IsAnimationEnd(1f))
        {
            enemy.ChangeState(EnemyStateEnum.Fall);
        }

        if(IsAnimationEnd(0.8f) && enemy.CheckGrounded())
        {
            enemy.ChangeState(EnemyStateEnum.Idle);
        }

        if(stateTimer >= range)
        {
            enemy.ChangeState(EnemyStateEnum.LightAttack);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(enemy.GetCanAnimationMove())
        {
            HitMove();
        }
    }

    private void HitMove()
    {
        enemy.GetCharacterController().Move(enemy.GetHealthSystem().GetHitDistance() * TimeFixedDeltaTime);
    }

    private void OnHit(object sender,EventArgs empty)
    {
        if(!enemy.GetTargetAtForward())
        {
            enemy.PlayAnimation("NextHit_B");
        }
        else
        {
            enemy.PlayAnimation("NextHit_F");
        }
    }
}
