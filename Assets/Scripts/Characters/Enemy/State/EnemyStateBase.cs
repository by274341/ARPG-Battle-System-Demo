using System;
using UnityEditor;
using UnityEngine;

public class EnemyStateBase : IStateBase
{
    protected Enemy enemy;
    protected float stateTimer;
    protected float fixedStateTimer;
    protected HealthSystem healthSystem;
    protected EnemyData enemyData;
    protected EnemyReusableData reusableData;
    protected EnemyGroundedData groundedData;
    protected EnemyBattleData battleData;
    protected Transform targetTransform;
    protected float targetDistance;

    protected float TimeDeltaTime => enemy.TimeDeltaTime;
    protected float TimeFixedDeltaTime => enemy.TimeFixedDeltaTime;

    public AnimatorStateInfo StateInfo;

    public override void Init(IStateMachineOwner owner)
    {
        base.Init(owner);

        enemy = (Enemy)owner;
        healthSystem = enemy.GetHealthSystem();
        enemyData = enemy.GetEnemyData();
        reusableData = enemy.GetEnemyReusableData();
        groundedData = enemyData.groundedData;
        battleData = enemyData.battleData;
    }

    public override void Enter()
    {
        base.Enter();

        //HealthSystem.OnEnemyDamage += HealthSystem_OnHit;

        healthSystem.OnHit += HealthSystem_OnHit;

        stateTimer = 0f;
        fixedStateTimer = 0f;
    }

    public override void Exit()
    {
        base.Exit();

        //HealthSystem.OnEnemyDamage -= HealthSystem_OnHit;

        healthSystem.OnHit -= HealthSystem_OnHit;
    }

    public override void Update()
    {
        base.Update();

        stateTimer += Time.unscaledDeltaTime;

        targetTransform = enemy.GetFoundTarget().GetCurrentTarget();

        if (targetTransform == null)
        {
            enemy.ChangeState(EnemyStateEnum.Idle);
            return;
        }

        targetDistance = enemy.GetTargetDistance(targetTransform.position);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        fixedStateTimer += Time.fixedUnscaledDeltaTime;
    }

    protected bool IsAnimationEnd(float stopTime)
    {
        StateInfo = enemy.GetAnimator().GetCurrentAnimatorStateInfo(0);

        return StateInfo.normalizedTime >= stopTime && !enemy.GetAnimator().IsInTransition(0);
    }

    private void HealthSystem_OnHit(object sender, EventArgs empty)
    {
        enemy.ChangeState(EnemyStateEnum.Hit);
    }
}
