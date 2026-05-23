using UnityEngine;
using UnityEngine.AI;

public class BTStateBase : IStateBase
{
    [Header("组件相关")]
    protected BullTank bullTank;
    protected Animator animator;
    protected CharacterController cc;
    protected FoundTarget foundTarget;
    protected HealthSystem healthSystem;
    protected Transform targetTransform;
    protected NavMeshAgent navMeshAgent;

    [Header("状态相关")]
    protected float stateTimer;
    protected float fixedStateTimer;
    protected Vector3 moveDir;
    protected float movementSpeed;
    protected float targetDistance;

    [Header("数据相关")]
    protected BTReusableData reusableData;
    protected BullTankData BTData;
    protected BTBaseData baseBTData;
    protected BTAttackData attackData;

    [Header("攻击相关")]
    protected Damager normalAttackDamager;

    protected float TimeDeltaTime => bullTank.TimeDeltaTime;
    protected float TimeFixedDeltaTime => bullTank.TimeFixedDeltaTime;
    protected AnimatorStateInfo StateInfo;

    public override void Init(IStateMachineOwner owner)
    {
        base.Init(owner);

        bullTank = (BullTank)owner;
        foundTarget = bullTank.GetComponent<FoundTarget>();
        healthSystem = bullTank.GetComponent<HealthSystem>();
        navMeshAgent = bullTank.GetComponent<NavMeshAgent>();
        animator = bullTank.GetAnimator();
        cc = bullTank.GetCharacterController();
        BTData = bullTank.GetBullTankData();
        baseBTData = BTData.baseData;
        attackData = BTData.attackData;
        normalAttackDamager = bullTank.GetNormalAttack().GetComponent<Damager>();

        reusableData = new BTReusableData();
    }

    public override void Enter()
    {
        base.Enter();

       
        healthSystem.OnDie += HealthSystem_OnDie;
    }

    public override void Exit()
    {
        base.Exit();

        
        healthSystem.OnDie -= HealthSystem_OnDie;
    }

    public override void Update()
    {
        base.Update();

        stateTimer += Time.unscaledDeltaTime;
        targetTransform = foundTarget.GetCurrentTarget();
        if(targetTransform != null)
        {
            targetDistance = Vector3.Distance(bullTank.transform.position, targetTransform.position);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        fixedStateTimer += Time.fixedUnscaledDeltaTime;
    }

    protected bool IsAnimationEnd(float stopTime)
    {
        StateInfo = bullTank.GetAnimator().GetCurrentAnimatorStateInfo(0);

        return StateInfo.normalizedTime >= stopTime && !bullTank.GetAnimator().IsInTransition(0);
    }

    protected virtual void HealthSystem_OnDie(object sender, System.EventArgs empty)
    {
        bullTank.ChangeState(BTStateEnum.Die);
    }   
}
