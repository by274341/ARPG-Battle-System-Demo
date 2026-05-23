using UnityEngine;
using UnityEngine.AI;

public class BTMovementState : BTStateBase
{
    public override void Enter()
    {
        base.Enter();

        bullTank.gameObject.SetActive(true);
        animator.applyRootMotion = true;
        healthSystem.OnHit += HealthSystem_OnHit;
    }

    public override void Exit()
    {
        base.Exit();

        healthSystem.OnHit -= HealthSystem_OnHit;
    }

    public override void Update()
    {
        base.Update();

        UpdateNavMesh();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (navMeshAgent.pathStatus == NavMeshPathStatus.PathInvalid || navMeshAgent.pathStatus == NavMeshPathStatus.PathPartial)
        {
            moveDir = Vector3.zero;
            return;
        }

        if (moveDir.sqrMagnitude < 0.01f) return;

        UpdateRotation();
        if (bullTank.CheckGrounded())
        {
            OnHorizontalMove();
        }
        else
        {
            OnVerticalMove();
        }

        navMeshAgent.nextPosition = bullTank.transform.position;
    }

    protected virtual void HealthSystem_OnHit(object sender, System.EventArgs empty)
    {
        bullTank.ChangeState(BTStateEnum.Hit);
    }

    private void UpdateNavMesh()
    {
        Transform target = targetTransform;

        if (navMeshAgent.enabled == false) return;

        if(target != null)
        {
            navMeshAgent.SetDestination(target.position);
        }
        else
        {
            navMeshAgent.ResetPath();
            moveDir = Vector3.zero;

            return;
        }

        if(navMeshAgent.desiredVelocity.sqrMagnitude > 0.1f)
        {
            moveDir = navMeshAgent.desiredVelocity.normalized;
        }
        else
        {
            moveDir = Vector3.zero;
        }
    }

    /// <summary>
    /// 基于RootMotion与CharacterController的水平移动
    /// </summary>
    private void OnHorizontalMove()
    {
        if (cc == null || animator == null) return;

        float movementSpeed = GetMovementSpeed();

        Vector3 rootMotionVelocity = bullTank.GetRootMotionWorld(TimeFixedDeltaTime);
        Vector3 logicVelocity = moveDir * movementSpeed;

        Vector3 finalVelocity = Vector3.Lerp(rootMotionVelocity, logicVelocity, baseBTData.rootMotionWeight);

        Vector3 finalDelta = finalVelocity * TimeFixedDeltaTime;
        finalDelta.y = baseBTData.gravity * TimeFixedDeltaTime;

        cc.Move(finalDelta);
    }

    /// <summary>
    /// 基于RootMotion与CharacterController的垂直移动
    /// </summary>
    private void OnVerticalMove()
    {
        if (cc == null) return;

        float movementSpeed = GetMovementSpeed() * 0.5f;

        Vector3 logicDelta = moveDir * movementSpeed * TimeFixedDeltaTime;
        logicDelta.y += baseBTData.gravity * TimeFixedDeltaTime;

        cc.Move(logicDelta);
    }

    /// <summary>
    /// 更新朝向目标
    /// </summary>
    private void UpdateRotation()
    {
        if (moveDir.sqrMagnitude < 0.01f) return;

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        bullTank.transform.rotation = Quaternion.Lerp(bullTank.transform.rotation, targetRot, TimeFixedDeltaTime * baseBTData.rotateSpeed);
    }
    /// <summary>
    /// 为NavMeshAgent设置目标位置
    /// </summary>
    /// <param name="targetPos"></param>
    public void SetDestination(Vector3 targetPos)
    {
        navMeshAgent.SetDestination(targetPos); 
    }

    public float GetMovementSpeed()
    {
        movementSpeed = baseBTData.baseSpeed * reusableData.stateMovementSpeed;

        return movementSpeed;
    }
}
