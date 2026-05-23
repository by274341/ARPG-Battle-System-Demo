using System;
using UnityEngine;

public class PlayerHitState : PlayerStateBase
{
    public override void Enter()
    {
        base.Enter();

        player.CanUseGain = false;

        if(!player.GetTargetAtForward())
        {
            player.PlayAnimation("Hit_B",0f);
        }
        else
        {
            player.PlayAnimation("Hit_F",0f);
        }

        Player.isGravity = true;
        player.GetHealthSystem().OnHit += OnHit;
    }

    public override void Exit()
    {
        base.Exit();

        player.CanUseGain = true;

        player.GetHealthSystem().OnHit -= OnHit;
    }

    public override void Update()
    {
        base.Update();

        if (!player.CheckGrounded() && IsAnimationEnd(1f))
        {
            if(!Player.isAttackState)
            {
                player.ChangeState(PlayerStateEnum.Fall);
            }
            else
            {
                player.ChangeState(PlayerStateEnum.SwordFall);
            }
        }

        if (IsAnimationEnd(1f))
        {
            if (!Player.isAttackState)
            {
                player.ChangeState(PlayerStateEnum.Idle);
            }
            else
            {
                player.ChangeState(PlayerStateEnum.SwordIdle);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (player.GetCanAnimationMove())
        {
            HitMove();
        }
    }

    private void HitMove()
    {
        player.GetCharacterController().Move(player.GetHealthSystem().GetHitDistance() * TimeFixedDeltaTime);
    }

    private void OnHit(object sender,EventArgs empty)
    {
        if(!player.GetTargetAtForward())
        {
            player.PlayAnimation("NextHit_B");
        }
        else
        {
            player.PlayAnimation("NextHit_F");
        }
    }
}
