using System;
using UnityEngine;

public class PlayerDefenseHitState : PlayerDefenseState
{
    private float randomRange;

    public override void Enter()
    {
        base.Enter();

        PlayRandomHitAnimation();

        player.GetHealthSystem().OnHit += HealthSystem_OnHit;
    }

    public override void Exit()
    {
        base.Exit();

        player.GetHealthSystem().ResetIsBeHit();

        player.GetHealthSystem().OnHit -= HealthSystem_OnHit;
    }

    public override void Update()
    {
        base.Update();

    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(player.GetCanAnimationMove())
        {
            player.GetCharacterController().Move
                (-player.GetHealthSystem().GetHitDistance().normalized * battleData.DefenseHitSpeedMidifier * TimeFixedDeltaTime);
        }
    }

    private void HealthSystem_OnHit(object sender, EventArgs empty)
    {
        if (player.GetHealthSystem().IsDefense)
        {
            PlayRandomHitAnimation();
            player.GetHealthSystem().UpdateDefenseAfterDamage();
        }
    }

    private void PlayRandomHitAnimation()
    {
        randomRange = UnityEngine.Random.Range(0f, 1f);

        player.GetAnimator().SetFloat("RandomRange", randomRange);

        player.PlayAnimation("DefenseHit");
    }
}
