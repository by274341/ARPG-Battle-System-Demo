
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : TimeAffectedBehaviour, IStateMachineOwner
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private List<GameObject> weapons;
    private PlayerReusableData reusableData;

    private CharacterController characterController;
    private PlayerInput input;
    private Animator animator;
    private Transform cameraTransform;

    private IStateMachine stateMachine;
    private PlayerBaseData baseData;
    private HealthSystem healthSystem;
    private FoundTarget foundTarget;
    private PlayerStateEnum currentState = PlayerStateEnum.Idle;
    private PlayerStateEnum preState = PlayerStateEnum.Idle;
    private int weaponsIndex = 0;
    private int currentHitIndex;
    private bool canNextAttack;
    private bool canAnimationMove;
    private bool isFalling;
    //private bool isAnimationPrefectDefense;
    [Header("交互相关")]
    private IInteractable interactable;
    private WorldUI worldUI;

    private bool isGrounded;

    public bool CanUseGain;

    public static bool isGravity = true;

    public static bool isAttackState = false;

    protected override void Awake()
    {
        base.Awake();

        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        healthSystem = GetComponent<HealthSystem>();
        foundTarget = GetComponent<FoundTarget>();
        stateMachine = new IStateMachine();
        reusableData = new PlayerReusableData();
        input = GetComponent<PlayerInput>();
        cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        stateMachine.Init(this);
        baseData = playerData.baseData;
        ChangeState(PlayerStateEnum.Idle);

        CanUseGain = true;

        MouseController.Instance.LockMouse();

        foreach (var weapon in weapons)
        {
            weapon.SetActive(false);
        }
    }

    private void OnEnable()
    {
        EventBus.Subscribe<GainEventArgs>(OnGain);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<GainEventArgs>(OnGain);
    }

    private void Update()
    {
        CheckGrounded();
        FoundTargetForAttackState();

        if(Input.GetKeyDown(KeyCode.P))
        {
            for (int i = 0; i < 10; i++)
            {
                GameManager.Instance.GetDropByType(1);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Bulider"))
        {
            isFalling = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bulider"))
        {
            isFalling = false;
        }
    }

    public bool GetIsFalling()
    {
        return isFalling;
    }

    /// <summary>
    /// 根据当前玩家是否在战斗状态来查找周围最近的指定目标
    /// </summary>
    private void FoundTargetForAttackState()
    {
        if (isAttackState)
        {
            foundTarget.FindNearestTarget("Enemy");
        }
        else
        {
            foundTarget.FindNearestTarget("NPC");

            Transform target = foundTarget.GetCurrentTarget();

            if(target != null)
            {
                worldUI = target.GetComponentInChildren<WorldUI>(true);
                
                if(worldUI != null)
                {
                    worldUI.RefreshUI(true);
                }
                else
                {
                    Debug.Log("WorldUI is null");
                }

                interactable = target.GetComponent<IInteractable>();
                if(interactable != null)
                {
                    input.playerActions.Dialog.started += OnInteractableStarted;
                }
            }
            else
            {
                if (interactable == null || worldUI == null) return;

                worldUI.RefreshUI(false);
                input.playerActions.Dialog.started -= OnInteractableStarted;
            }

            return;
        }
    }

    private void OnInteractableStarted(InputAction.CallbackContext context)
    {
        interactable.Interact();
    }

    private void FixedUpdate()
    {
        animator.speed = TimeFixedDeltaTime / Time.fixedUnscaledDeltaTime;

        //Debug.Log(TimeFixedDeltaTime / Time.fixedUnscaledDeltaTime);
    }

    private void OnGain(GainEventArgs args)
    {
        UpdateGain(args.Uid, args.Gain);
    }

    public bool CheckGrounded()
    {
        float groundCheckOffset = 0.1f;
        float sphereRadius = characterController.radius * 0.9f;
        Vector3 spherePosition = transform.position + Vector3.up * (characterController.radius - groundCheckOffset);

        isGrounded = Physics.CheckSphere(spherePosition, sphereRadius, baseData.groundedLayerMask);

        return isGrounded;
    }
    
    public void UpdateGain(string uid,float gain)
    {
        PackageLocalItem packageLocalItem = new();
        PackageTableItem packageTableItem = new();
        packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(uid);
        packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

        Debug.Log("Can gain");

        if (packageTableItem.type == GameConst.PackageTypeHPFood)
        {
            healthSystem.HealthGain(gain);
        }

        if (packageTableItem.type == GameConst.PackageTypeAtkFood)
        {
            healthSystem.AttackGain(gain);
        }

        if(packageTableItem.type == GameConst.PackageTypePrefectFood)
        {
            healthSystem.HealthGain(gain);
            healthSystem.AttackGain(gain);
        }
    }

    public bool GetIsGrounded()
    {
        return isGrounded;
    }

    public CharacterController GetCharacterController()
    {
        return characterController;
    }

    public PlayerData GetPlayerDate()
    {
        return playerData;
    }

    public PlayerReusableData GetPlayerReusableData()
    {
        return reusableData;
    }

    public PlayerInput GetPlayerInput()
    {
        return input;
    }

    public Transform GetCameraTransform()
    {
        return cameraTransform;
    }

    public Animator GetAnimator()
    {
        return animator;
    }

    public int GetCurrentWeaponIndex()
    {
        return weaponsIndex;
    }

    public bool GetTargetAtForward()
    {
        return healthSystem.GetTargetAtForward();
    }

    public HealthSystem GetHealthSystem()
    {
        return healthSystem;
    }

    public FoundTarget GetFoundTarget()
    {
        return foundTarget;
    }

    public void UpdateNextHitNext(PlayerWeaponEnum playerWeaponEnum)
    {
        switch (playerWeaponEnum)
        {
            case PlayerWeaponEnum.Sword:
                if (currentHitIndex + 1 >= 4) currentHitIndex = 0;
                else currentHitIndex++;
                break;
        }

    }

    public void PauseAnimation()
    {
        animator.speed = 0f;
    }

    public void ResumeAnimation()
    {
        animator.speed = 1;
    }

    public void ChangeState(PlayerStateEnum playerState)
    {
        if(currentState != PlayerStateEnum.Hit)
        {
            preState = currentState;
        }
        currentState = playerState;

        switch (playerState)
        {
            case PlayerStateEnum.Idle:
                stateMachine.ChangeState<PlayerIdleState>();
                break;
            case PlayerStateEnum.Run:
                stateMachine.ChangeState<PlayerRunState>();
                break;
            case PlayerStateEnum.Sprint:
                stateMachine.ChangeState<PlayerSprintState>();
                break;
            case PlayerStateEnum.SprintStop:
                stateMachine.ChangeState<PlayerSprintStopState>();
                break;
            case PlayerStateEnum.Jump:
                stateMachine.ChangeState<PlayerJumpState>();
                break;
            case PlayerStateEnum.JumpEnd:
                stateMachine.ChangeState<PlayerJumpEndState>();
                break;
            case PlayerStateEnum.Fall:
                stateMachine.ChangeState<PlayerFallState>();
                break;
            case PlayerStateEnum.Sword:
                stateMachine.ChangeState<PlayerGroundedSwordState>();
                break;
            case PlayerStateEnum.SwordIdle:
                stateMachine.ChangeState<PlayerSwordIdleState>();
                break;
            case PlayerStateEnum.SwordRunStart:
                stateMachine.ChangeState<PlayerSwordRunStartState>();
                break;
            case PlayerStateEnum.SwordRun:
                stateMachine.ChangeState<PlayerSwordRunState>();
                break;
                case PlayerStateEnum.SwordRunEnd:
                stateMachine.ChangeState<PlayerSwordRunEndState>();
                break;
            case PlayerStateEnum.SwordJump:
                stateMachine.ChangeState<PlayerSwordJumpState>();
                break;
            case PlayerStateEnum.SwordFall:
                stateMachine.ChangeState<PlayerSwordFallState>();
                break;
            case PlayerStateEnum.SwordJumpEnd:
                stateMachine.ChangeState<PlayerSwordJumpEndState>();
                break;
            case PlayerStateEnum.SwordAttack:
                stateMachine.ChangeState<PlayerSwordAttackState>();
                break;
            case PlayerStateEnum.SwordJumpAttack:
                stateMachine.ChangeState<PlayerSwordJumpAttack01State>();
                break;
            case PlayerStateEnum.SwordAvoidAttack:
                stateMachine.ChangeState<PlayerSwordAvoidAttackState>();
                break;
            case PlayerStateEnum.Equip:
                stateMachine.ChangeState<PlayerEquipState>();
                break;
            case PlayerStateEnum.UnEquip:
                stateMachine.ChangeState<PlayerUnEquipState>();
                break;
            case PlayerStateEnum.Avoid:
                stateMachine.ChangeState<PlayerAvoidState>();
                break;
            case PlayerStateEnum.Hit:
                stateMachine.ChangeState<PlayerHitState>();
                break;
            case PlayerStateEnum.Defense:
                stateMachine.ChangeState<PlayerDefenseState>();
                break;
            case PlayerStateEnum.DefenseLoop:
                stateMachine.ChangeState<PlayerDefenseLoopState>();
                break;
            case PlayerStateEnum.DefenseHit:
                stateMachine.ChangeState<PlayerDefenseHitState>();
                break;
            case PlayerStateEnum.DefenseEnd:
                stateMachine.ChangeState<PlayerDefenseEndState>();
                break;
        }
    }

    public PlayerStateEnum GetPreState()
    {
        return preState;
    }

    public PlayerStateEnum GetCurrentState()
    {
        return currentState;
    }

    public void PlayAnimation(string animationName, float fixedTransitionDuration = 0.25f)
    {
        animator.CrossFadeInFixedTime(animationName, fixedTransitionDuration);
    }

    public void EquipWeapon(int weaponsIndex)
    {
        this.weaponsIndex = weaponsIndex;

        switch (weaponsIndex)
        {
            case (int)PlayerWeaponEnum.Sword:
                ChangeState(PlayerStateEnum.SwordIdle);
                break;
        }
    }

    public int GetCurrentHitIndex()
    {
        return currentHitIndex;
    }

    public void SetCurrentHitIndex(int currentHitIndex)
    {
        this.currentHitIndex = currentHitIndex;
    }

    public void ResetCurrentHitIndex()
    {
        currentHitIndex = 0;

        CanNextAttack();
    }

    public void EquipWeaponAnimationTrigger()
    {
        weapons[weaponsIndex].SetActive(true);
    }

    public void UnEquipWeaponAnimationTrigger()
    {
        weapons[weaponsIndex].SetActive(false);
    }

    public void CanNextAttack()
    {
        canNextAttack = true;
    }

    public void ResetCanNextAttack()
    {
        canNextAttack = false;
    }

    public bool GetCanNextAttack()
    {
        return canNextAttack;
    }

    public void StartAnimationMove()
    {
        canAnimationMove = true;
    }

    public void OverAnimationMove()
    {
        canAnimationMove = false;
    }

    public bool GetCanAnimationMove()
    {
        return canAnimationMove;
    }

    /*public void StartAnimationPrefectDefense()
    {
        isAnimationPrefectDefense = true;
    }

    public bool GetIsPrefectDefense()
    {
        return isAnimationPrefectDefense;
    }

    public void OverAnimationPrefectDefense()
    {
        isAnimationPrefectDefense = false;
    }*/

    public void GetAnimatorVFX(int index)
    {
        //GameObject vfx = VFXManager.Instance.SpawnVFX(VFXManager.Instance.GetPlayerPoolDictionary(),index,
        //  transform.position + new Vector3(0f, 1f, 0f), transform.rotation,this.transform);

        ObjectMask vfxMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.VFX, index);
        GameObject vfx = ObjectPoolManager.Instance.Spawn(vfxMask, transform.position + new Vector3(0f, 1f, 0f), 
            transform.rotation, transform);
        ParticleSystem particle = vfx.GetComponentInChildren<ParticleSystem>();

        float lifeTimer = GetParticleTotalPresetLifetime(particle);
        StartCoroutine(VFXDuration(vfxMask, vfx, lifeTimer));
        

        Damager damager = vfx.GetComponent<Damager>();
        if(damager != null)
        {
            damager.StartedDamager();
            Invoke(nameof(damager.DeactivateDamager), 0.4f);
        }
    }

    /// <summary>
    /// 计算粒子系统的预设总生命周期（Duration + 最长Start Lifetime）
    /// </summary>
    private float GetParticleTotalPresetLifetime(ParticleSystem particle)
    {
        ParticleSystem.MainModule main = particle.main;
        // Duration：发射器发射粒子的持续时间（比如2秒内发射完所有粒子）
        float duration = main.duration;
        // Start Lifetime：单个粒子的存活时间（可能是范围，取最大值）
        float maxParticleLifetime = main.startLifetime.constantMax;

        // 总预设生命周期 = 发射持续时间 + 单个粒子最长存活时间（确保最后一个粒子也消失）
        return duration + maxParticleLifetime;
    }

    private IEnumerator VFXDuration(ObjectMask vfxMask, GameObject gameObject, float lifeTime)
    {
        yield return new WaitForSeconds(lifeTime);
        ObjectPoolManager.Instance.DeSpawn(vfxMask, gameObject);
    }

    public bool GetCanAnimatorMove()
    {
        return canAnimationMove;
    }

    public void StartAnimatorMove()
    {
        canAnimationMove = true;
    }

    public void OverAnimatorMove()
    {
        canAnimationMove = false;
    }

    public void PlayerSwordAttackState_OnSwordComboAttack()
    {
        SoundFXManager.Instance.PlaySoundFXClip(playerData.battleData.SwordClip, transform, 1f);
    }

    public void SwordComboAttackClip()
    {
        SoundFXManager.Instance.PlaySoundFXClip(playerData.battleData.SwordClip, transform, 1f);
    }

    public void FinishSwordAttackClip()
    {
        SoundFXManager.Instance.PlaySoundFXClip(playerData.battleData.finishSwordAttackClip, transform, 1f);
    }
}
