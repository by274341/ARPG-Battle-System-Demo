using System;
using UnityEngine;

public class PlayerStateBase : IStateBase
{
    protected Player player;
    protected float stateTimer;
    protected PlayerInput playerInput;
    protected PlayerGroundedData groundedData;
    protected PlayerAirborneData airborneData;
    protected PlayerBattleData battleData;
    protected PlayerReusableData reusableData;
    protected float TimeDeltaTime => player.TimeDeltaTime;
    protected float TimeFixedDeltaTime => player.TimeFixedDeltaTime;
    

    public AnimatorStateInfo StateInfo;

    public override void Init(IStateMachineOwner owner)
    {
        base.Init(owner);

        player = (Player)owner;

        this.groundedData = player.GetPlayerDate().groundedData;
        this.airborneData = player.GetPlayerDate().airborneData;
        this.battleData = player.GetPlayerDate().battleData;
        this.reusableData = player.GetPlayerReusableData();
        this.playerInput = player.GetPlayerInput();
    }

    public override void Enter()
    {
        stateTimer = 0f;

        player.GetHealthSystem().ResetIsBeHit();

        player.GetHealthSystem().OnHit += HealthSystem_OnHit;

        Debug.Log(this.GetType().Name);
    }

    public override void Exit()
    {
        player.GetHealthSystem().OnHit -= HealthSystem_OnHit;
    }

    public override void Update()
    {
        stateTimer += Time.unscaledDeltaTime;

        if(IsAnimationEnd(0.7f))
        {
            player.GetHealthSystem().ResetIsBeHit();
        }
    }

    public override void FixedUpdate()
    {

    }

    public bool IsAnimationEnd(float stopTime)
    {
        StateInfo = player.GetAnimator().GetCurrentAnimatorStateInfo(0);

        return StateInfo.normalizedTime >= stopTime && !player.GetAnimator().IsInTransition(0);
    }

    private void HealthSystem_OnHit(object sender,EventArgs empty)
    {
        if (!player.GetHealthSystem().IsDefense)
        {
            Debug.Log("HitPlayer!");
            player.ChangeState(PlayerStateEnum.Hit);
        }
        else if(player.GetCurrentState() == PlayerStateEnum.DefenseLoop)
        {
            player.ChangeState(PlayerStateEnum.DefenseHit);
        }
    }

    protected float CurrentAttackDamage()
    {
        return battleData.AttackNormalDamageModifier * reusableData.AttackDamageModifier * (1 + reusableData.AttackDamageGain);
    }
}
