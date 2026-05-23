using Cinemachine;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGroundedBattleState : PlayerGroundedState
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

        shakeDataIndex = 0;
        impulseSource = player.GetComponent<CinemachineImpulseSource>();
        shakeDataList = player.GetHealthSystem().shakeDataList;
        CameraShakeManager.Instance.UpdateScreenShakeFromShakeData(shakeDataList[shakeDataIndex], impulseSource);

        AddInputActionsCallbacks();
    }

    public override void Exit()
    {
        base.Exit();

        RemoveInputActionsCallbacks();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void AddInputActionsCallbacks()
    {
        player.GetPlayerInput().playerActions.Equip.started += OnEquipStarted;
        player.GetPlayerInput().playerActions.Sprint.started += OnAvoidStarted;
        player.GetPlayerInput().playerActions.Defense.performed += OnDefensePreformed;
    }

    protected override void RemoveInputActionsCallbacks()
    {
        player.GetPlayerInput().playerActions.Equip.started -= OnEquipStarted;
        player.GetPlayerInput().playerActions.Sprint.started -= OnAvoidStarted;
        player.GetPlayerInput().playerActions.Defense.performed -= OnDefensePreformed;
    }

    protected override void OnEquipStarted(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.UnEquip);
    }

    private void OnDefensePreformed(InputAction.CallbackContext context)
    {
        player.ChangeState(PlayerStateEnum.Defense);
    }

    protected virtual void OnAvoidStarted(InputAction.CallbackContext context)
    {
        float directionAngle = Mathf.Atan2(reusableData.MovementInput.x, reusableData.MovementInput.y) * Mathf.Rad2Deg;

        Vector3 cameraForward = player.GetCameraTransform().forward;
        cameraForward.y = 0f;

        Vector3 direction = Quaternion.Euler(0f, directionAngle, 0f) * cameraForward;

        player.transform.rotation = Quaternion.LookRotation(direction);

        player.ChangeState(PlayerStateEnum.Avoid);
    }
}
