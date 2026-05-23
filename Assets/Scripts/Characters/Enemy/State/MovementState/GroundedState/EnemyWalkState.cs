using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyWalkState : EnemyGroundedState
{
    private float waitTime;
    public override void Enter()
    {
        base.Enter();

        reusableData.MovementSpeedModifier = groundedData.WalkSpeedModifier;

        enemy.PlayAnimation("Walk");

        waitTime = 0f;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (targetDistance < enemy.GetFoundTarget().GetFoundRadius() / 6f)
        {
            Vector3 targetDir = GetMoveDirection();
            targetDir = new Vector3(targetDir.x, 0f, targetDir.z * -1f);
            float movementSpeed = GetMovementSpeed();
            reusableData.CurrentHorizontalVelocity = targetDir * movementSpeed;
            UpdateMovementSpeed(reusableData.CurrentHorizontalVelocity);
            UpdateBlendTreeMove(targetDir,"DirX","DirZ");

            waitTime += Time.unscaledDeltaTime;

            float attackDesire = waitTime / (battleData.ConfrontationTimer * 2f);

            float testTime = 0f;
            if (Random.Range(0f,1f) < attackDesire && testTime + 1f < waitTime)
            {
                testTime = waitTime;
                waitTime = 0f;
                battleData.ConfrontationTimer = reusableData.ConfrontationTimer;
                enemy.ChangeState(EnemyStateEnum.LightAttack);
            }

            if (waitTime >= battleData.ConfrontationTimer)
            {
                waitTime = 0f;
                battleData.ConfrontationTimer = reusableData.ConfrontationTimer;
                enemy.ChangeState(EnemyStateEnum.Attack);
            }
        }

        if (targetDistance >= enemy.GetFoundTarget().GetFoundRadius() / 6.1f && targetDistance <= enemy.GetFoundTarget().GetFoundRadius() / 5.9f)
        {
            enemy.ChangeState(EnemyStateEnum.Idle);
        }
    }

}
