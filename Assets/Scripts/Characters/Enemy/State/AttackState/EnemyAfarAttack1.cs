using UnityEngine;

public class EnemyAfarAttack1 : EnemyAttackState
{
    private int spawnCount = 0;

    public override void Enter()
    {
        base.Enter();

        EnemyAttackConfig.Instance.CurrentAttack = EnemyAttackConfig.Instance.MidAttackBack;

        reusableData.MovementSpeedModifier = 0f;

        enemy.PlayAnimation("AfarAttack1");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {

        //if(IsAnimationEnd(0.8f))
        //{
        //    enemy.PauseAnimation();
        //}

        if (spawnCount >= 5)
        {
            spawnCount = 0;
            enemy.ResumeAnimation();
            enemy.ChangeState(EnemyStateEnum.Idle);
        }
    }

    public override void FixedUpdate()
    {

        fixedStateTimer += Time.fixedUnscaledDeltaTime;

        if (spawnCount >= 5)
        {
            return;
        }

        if (fixedStateTimer >= 1f)
        {
            fixedStateTimer = 0f;
            enemy.SpawnSwordPrefab(battleData.swordIndex, battleData.swordSpawnRadius);
            spawnCount++;
        }
    }
}
