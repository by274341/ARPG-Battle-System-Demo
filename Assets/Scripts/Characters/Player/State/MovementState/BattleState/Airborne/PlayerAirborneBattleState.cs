using Cinemachine;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirborneBattleState : PlayerAirborneState
{
    protected string WeaponName;

    protected CinemachineImpulseSource impulseSource;
    protected List<CameraShakeData> shakeDataList;
    protected int shakeDataIndex;

    protected virtual void InitName(string weaponName)
    {
        this.WeaponName = weaponName;
    }

    public override void Enter()
    {
        base.Enter();

        Player.isAttackState = true;
    }

    public override void Exit()
    {
        base.Exit();
    }
}
