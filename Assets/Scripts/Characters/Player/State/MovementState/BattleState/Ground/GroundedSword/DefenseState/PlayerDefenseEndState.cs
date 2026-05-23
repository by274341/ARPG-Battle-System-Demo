using UnityEngine;

public class PlayerDefenseEndState : PlayerDefenseState
{
    public override void Enter()
    {
        base.Enter();

        player.PlayAnimation("DefenseEnd");

        //GameManager.Instance.canBeUpdateDefense = true;
    }

    public override void Exit()
    {
        base.Exit();

        player.GetHealthSystem().IsInvincible = false;
        player.GetHealthSystem().IsDefense = false;
    }

    public override void Update()
    {
        base.Update();

        if (IsAnimationEnd(0.8f))
        {
            player.ChangeState(PlayerStateEnum.SwordIdle);
            battleData.canBeUpdateDefense = true;
        }
    }
}
