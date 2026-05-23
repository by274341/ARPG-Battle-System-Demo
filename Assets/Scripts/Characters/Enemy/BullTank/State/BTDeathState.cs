using UnityEngine;

public class BTDeathState : BTStateBase
{
    public override void Enter()
    {
        base.Enter();

        bullTank.PlayAnimation("Death");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(1f) && bullTank.GetSpawnMask() != null)
        {
            animator.applyRootMotion = false;
            navMeshAgent.enabled = false;

            ObjectPoolManager.Instance.DeSpawn(bullTank.GetSpawnMask(), bullTank.gameObject);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
