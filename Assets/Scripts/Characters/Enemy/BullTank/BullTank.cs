using UnityEngine;
using UnityEngine.AI;

public class BullTank : TimeAffectedBehaviour, IStateMachineOwner, ISpawn
{
    [SerializeField] private BullTankData baseData;
    [SerializeField] private Transform normalAttack;

    private IStateMachine stateMachine;
    private FoundTarget foundTarget;
    private HealthSystem healthSystem;
    private Animator animator;
    private CharacterController cc;
    private NavMeshAgent navMeshAgent;
    private ObjectMask spawnMask;

    private bool isenable = false;

    public void Spawn()
    {
        
    }

    public void SpawnTransform(Transform spawnTransform)
    {
        transform.position = spawnTransform.position;
        Debug.Log("transform");
    }

    public bool IsBoss()
    {
        return false;
    }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new IStateMachine();
        foundTarget = GetComponent<FoundTarget>();
        healthSystem = GetComponent<HealthSystem>();
        animator = GetComponent<Animator>();
        cc = GetComponent<CharacterController>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        spawnMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.Enemy, 0);
    }

    private void Start()
    {
        stateMachine.Init(this);
        healthSystem.Health = healthSystem.MaxHealth;
        //animator.applyRootMotion = true;
        navMeshAgent.updatePosition = false;
        navMeshAgent.updateRotation = false;
        navMeshAgent.enabled = false;
        foundTarget.SetUseFanAngle(true);

        healthSystem.OnDie += HealthSystem_OnDie;
        ChangeState(BTStateEnum.Idle);

        isenable = true;
    }

    private void OnEnable()
    {
        if (!isenable) return;

        stateMachine.Init(this);
        healthSystem.Health = healthSystem.MaxHealth;
        foundTarget.SetUseFanAngle(true);
        navMeshAgent.updatePosition = false;
        navMeshAgent.updateRotation = false;
        navMeshAgent.enabled = false;
        healthSystem.OnDie += HealthSystem_OnDie;
        ChangeState(BTStateEnum.Idle);
    }

    private void OnDisable()
    {
        healthSystem.OnDie -= HealthSystem_OnDie;
    }

    private void Update()
    {
        foundTarget.FindNearestTarget("Player");

        if(foundTarget.GetCurrentTarget() != null && foundTarget.useFanAngle)
        {
            foundTarget.SetUseFanAngle(false);
        }
    }

    public Vector3 GetRootMotionWorld(float deltaTime)
    {
        return transform.TransformVector(animator.deltaPosition) / deltaTime;
    }

    public void ChangeState(BTStateEnum BTStateEnum)
    {
        switch(BTStateEnum)
        {
            case BTStateEnum.Idle:
                stateMachine.ChangeState<BTIdleState>();
                break;
            case BTStateEnum.Run:
                stateMachine.ChangeState<BTRunState>();
                break;
            case BTStateEnum.NormalAttack:
                stateMachine.ChangeState<BTNormalAttackState>();
                break;
            case BTStateEnum.Hit:
                stateMachine.ChangeState<BTHitState>();
                break;
            case BTStateEnum.Die:
                stateMachine.ChangeState<BTDeathState>();
                break;
        }
    }

    public void PlayAnimation(string animationName, float fixedTransitionDuration = 0.25f)
    {
        animator.CrossFadeInFixedTime(animationName, fixedTransitionDuration);
    }

    public bool CheckGrounded()
    {
        return cc.isGrounded;
    }

    public CharacterController GetCharacterController()
    {
        return cc;
    }

    public Animator GetAnimator()
    {
        return animator;
    }

    public HealthSystem GetHealthSystem()
    {
        return healthSystem;
    }

    public BullTankData GetBullTankData()
    {
        return baseData;
    }

    public Transform GetNormalAttack()
    {
        return normalAttack;
    }

    public ObjectMask GetSpawnMask()
    {
        return spawnMask;
    }

    private void SpawnDrop()
    {
        PackageLocalItem localItem = GameManager.Instance.GetDropByType(2);
        PackageTableItem tableItem = GameManager.Instance.GetPackageTableItemById(localItem.id);
        if (tableItem.spawnMask.spawnObj == null) return;

        ObjectPoolManager.Instance.Spawn(tableItem.spawnMask, transform.position, transform.rotation, null);
    }

    private void HealthSystem_OnDie(object sender, System.EventArgs empty)
    {
        QuestManager.Instance.localQuestData.TestAction?.Invoke(spawnMask.index);

        Invoke("SpawnDrop", 0.5f);
    }
}
