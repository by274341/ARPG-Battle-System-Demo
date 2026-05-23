using System;
using System.Collections;
using UnityEngine;

public class Enemy : TimeAffectedBehaviour, IStateMachineOwner
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform swordPrefab;

    private HealthSystem healthSystem;
    private CharacterController characterController;
    private Animator animator;

    private IStateMachine stateMachine;
    private FoundTarget foundTarget;
    private EnemyReusableData reusableData;
    private EnemyBaseData baseData;

    private AfarSwordAttack afarSwordAttack;

    private bool canBeHit = true;
    private bool canAnimationMove;
    private bool isGrounded;

    public bool canMove;

    public static bool isGravity = true;

    protected override void Awake()
    {
        base.Awake();

        healthSystem = GetComponent<HealthSystem>();
        foundTarget = GetComponent<FoundTarget>();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        stateMachine = new IStateMachine();
    }

    private void Start()
    {
        stateMachine.Init(this);
        healthSystem.OnHit += HealthSystem_OnHit;

        reusableData = new EnemyReusableData();
        baseData = enemyData.baseData;

        ChangeState(EnemyStateEnum.Idle);
    }

    private void Update()
    {
        CheckGrounded();

        foundTarget.FindNearestTarget("Player");
    }

    private void FixedUpdate()
    {
        animator.speed = TimeFixedDeltaTime / Time.fixedUnscaledDeltaTime;

        //Debug.Log(TimeFixedDeltaTime / Time.fixedUnscaledDeltaTime);
    }

    public float GetTargetDistance(Vector3 targetPosition)
    {
        return Vector3.Distance(targetPosition, transform.position);
    }

    public bool CheckGrounded()
    {
        float groundCheckOffset = 0.1f;
        float sphereRadius = characterController.radius * 0.9f;
        Vector3 spherePosition = transform.position + Vector3.up * (characterController.radius - groundCheckOffset);

        isGrounded = Physics.CheckSphere(spherePosition, sphereRadius, baseData.groundedLayerMask);

        return isGrounded;
    }

    public void ChangeState(EnemyStateEnum enemyStateEnum)
    {
        switch(enemyStateEnum)
        {
            case EnemyStateEnum.Idle:
                stateMachine.ChangeState<EnemyIdleState>();
                break;
            case EnemyStateEnum.Walk:
                stateMachine.ChangeState<EnemyWalkState>();
                break;
            case EnemyStateEnum.Pursuit:
                break;
            case EnemyStateEnum.Fall:
                stateMachine.ChangeState<EnemyFallState>();
                break;
            case EnemyStateEnum.JumpEnd:
                stateMachine.ChangeState<EnemyJumpEndState>();
                break;
            case EnemyStateEnum.Attack:
                stateMachine.ChangeState<EnemyAttackState>();
                break;
            case EnemyStateEnum.NormalAttack:
                stateMachine.ChangeState<EnemyNormalAttackState>();
                break;
            case EnemyStateEnum.LightAttack:
                stateMachine.ChangeState<EnemyLightAttack>();
                break;
            case EnemyStateEnum.MidAttackForward:
                stateMachine.ChangeState<EnemyMidAttackForwardState>();
                break;
            case EnemyStateEnum.MidAttackJumpBack:
                stateMachine.ChangeState<EnemyMidAttackJumpBackState>();
                break;
            case EnemyStateEnum.AfarAttack1:
                stateMachine.ChangeState<EnemyAfarAttack1>();
                break;
            case EnemyStateEnum.Hit:
                stateMachine.ChangeState<EnemyHitState>();
                break;
        }
    }

    public Animator GetAnimator()
    {
        return animator;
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

    public EnemyData GetEnemyData()
    {
        return enemyData;
    }

    public EnemyReusableData GetEnemyReusableData()
    {
        return reusableData;
    }

    public void SpawnSwordPrefab(int index,float radius)
    {
        Transform[] swordPrefabsTransform = new Transform[index];

        Vector3[] spawnPositions = CalculateHalfCirclePoints(index, radius);

        for(int i = 0;i < index;i ++)
        {
            swordPrefabsTransform[i] = Instantiate(swordPrefab, spawnPositions[i],Quaternion.identity);
            afarSwordAttack = swordPrefabsTransform[i].GetComponent<AfarSwordAttack>();
            afarSwordAttack.Init(foundTarget.GetCurrentTarget());

            StartCoroutine(canStartSword(afarSwordAttack));
        }
    }

   /// <summary>
   /// 计算人物上方半圆距离index个点
   /// </summary>
   /// <param name="index">生成个数</param>
   /// <param name="radius">半圆半径即距离人物的距离</param>
   /// <returns></returns>
    private Vector3[] CalculateHalfCirclePoints(int index,float radius)
    {
        Vector3[] spawnPositions = new Vector3[index];
        float angleStep = 180f / (index - 1);

        for(int i = 0;i < index;i ++)
        {
            float angle = -90f + angleStep * i;

            Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;

            spawnPositions[i] = transform.position + direction * radius;
            spawnPositions[i].y += 2.5f;
        }

        return spawnPositions;
    }

    private IEnumerator canStartSword(AfarSwordAttack afarSwordAttack)
    {
        yield return new WaitForSeconds(0.5f);
        afarSwordAttack.canStart = true;
    }

    public void PlayAnimation(string animationName, float fixedTransitionDuration = 0.25f)
    {
        animator.CrossFadeInFixedTime(animationName, fixedTransitionDuration);
    }

    public void PauseAnimation()
    {
        animator.speed = 0f;
    }

    public void ResumeAnimation()
    {
        animator.speed = 1;
    }

    private void HealthSystem_OnHit(object sender, EventArgs empty)
    {
        ChangeState(EnemyStateEnum.Hit);
    }

    public void SetCanBeHit(bool canBeHit)
    {
        this.canBeHit = canBeHit;
    }

    public CharacterController GetCharacterController()
    {
        return characterController;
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

    public void GetAnimatorVFX(int index)
    {
        VFXManager.Instance.SpawnVFX(VFXManager.Instance.GetEnemyPoolDictionary(), index, transform.position + new Vector3(0f, 1f, 0f), transform.rotation,this.transform);
    }
}
