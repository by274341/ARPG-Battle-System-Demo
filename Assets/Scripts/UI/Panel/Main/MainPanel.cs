using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainPanel : BasePanel
{
    private static MainPanel instance;

    private bool inputActionsBound = false;

    private Player player;
    private Transform target;

    public static MainPanel Instance
    {
        get
        {
            return instance;
        }
    }

    private Transform UIPackage;
    private Transform UIQuest;
    private Transform UIDialog;
    private Transform UIBoss;
    private Transform UIPlayer;
    private Transform UITools;
    private Transform UIQuestPanel;
    [SerializeField]private Transform UICompleteQuestText;
    private Transform UIRemuneration;
    private Transform UIRemunerationIcon;


    public List<string> equipChooseUid;
    private HealthSystem healthSystem;
    private Animator UIQuestAnim;

    protected override void Awake()
    {
        base.Awake();

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            if (this != instance)
            {
                Destroy(gameObject);
            }
        }

        isStopTime = false;

        

        InitUI();
        healthSystem = GameManager.Instance.player.GetComponent<HealthSystem>();
    }

    public override void OpenPanel(string name)
    {
        base.OpenPanel(name);

        RefreshToolPanel();
        GameManager.Instance.GetItemEvent += OnRemuneration;
        QuestManager.Instance.QuestEventForComplete += OnQuestComplete;
        MouseController.Instance.LockMouse();
        GameManager.Instance.AddLockMouse();
        Time.timeScale = 1f;
    }

    public override void ClosePanel()
    {
        base.ClosePanel();

        GameManager.Instance.GetItemEvent -= OnRemuneration;
        QuestManager.Instance.QuestEventForComplete -= OnQuestComplete;
        MouseController.Instance.UnLockMouse();
        Time.timeScale = 0f;
    }

    private void Start()
    {
        RefreshToolPanel();

        AddInputActionsCallbacks();

        UIPlayer.GetComponent<PlayerPanel>().RefreshUI(this, healthSystem);
        healthSystem.OnHit += HealthSystem_OnHit;
        

        GameManager.Instance.currentPanelType = PanelType.gamePanel;

        MouseController.Instance.LockMouse();
    }

    private void Update()
    {
        if(player != null && Player.isAttackState)
        {
            target = player.GetFoundTarget().GetCurrentTarget();
            if(target != null)
            {
                ISpawn enemy = target.GetComponent<ISpawn>();
                if (enemy != null && enemy.IsBoss())
                {
                    UIBoss.gameObject.SetActive(true);
                    UIBoss.GetComponent<BossPanel>().RefreshUI(target);
                }
                else
                {
                    UIBoss.gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnDestroy()
    {
        RemoveInputActionCallbacks();

        if (player != null && healthSystem != null)
        {
            healthSystem.OnHit -= HealthSystem_OnHit;
        }

        GameManager.Instance.GetItemEvent -= OnRemuneration;
        QuestManager.Instance.QuestEventForComplete -= OnQuestComplete;
    }

    private void InitUI()
    {
        UIBoss = transform.Find("Top/BossPanel");
        UIPlayer = transform.Find("Bottom/PlayerPanel");
        UIPackage = transform.Find("Bottom/RightBottom/PackageBtn");
        UIQuest = transform.Find("Bottom/RightBottom/QuestBtn");
        UITools = transform.Find("Bottom/MainTools");
        UIQuestPanel = transform.Find("Top/QuestPanel");
        UICompleteQuestText = transform.Find("Top/QuestPanel/CompleteQuestText");
        UIRemuneration = transform.Find("Top/QuestPanel/Remuneration");
        UIRemunerationIcon = transform.Find("Top/QuestPanel/Remuneration/RemunerationIcon");

        UICompleteQuestText.gameObject.SetActive(false);
        UIRemuneration.gameObject.SetActive(false);

        UIQuestAnim = UIQuestPanel.GetComponent<Animator>();
        UIPackage.GetComponent<Button>().onClick.AddListener(OnPackageBtn);
        UIQuest.GetComponent<Button>().onClick.AddListener(OnQuestBtn);
        UIPlayer.GetComponent<PlayerPanel>().InitUI();
    }

    public void RefreshToolPanel()
    {
        List<Transform> toolCellList = UITools.GetComponent<MainToolPanel>().toolList;

        equipChooseUid = GameManager.Instance.equipChooseUid;

        for (int i = 0; i < toolCellList.Count; i ++)
        {
            MainToolCell mainToolCell = toolCellList[i].GetComponent<MainToolCell>();

            if(i < equipChooseUid.Count)
            {
                mainToolCell.Refresh(this, equipChooseUid[i]);
            }
            else
            {
                mainToolCell.StartRefresh();
            }

        }
    }

    private void UpdateToolPanel(int index)
    {
        if (equipChooseUid == null) return;

        if (equipChooseUid[index] == null) return;

        PackageLocalItem packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(equipChooseUid[index]);
        PackageTableItem packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

        packageLocalItem.num--;

        EventBus.Publish(new GainEventArgs
        {
            Uid = equipChooseUid[index],
            Gain = packageTableItem.gain,
        });
        UIPlayer.GetComponent<PlayerPanel>().OnUpdateSlider();

        RefreshToolPanel();

        PackageLocalData.Instance.SavePackage();
    }

    private void OnPackageBtn()
    {
        print(">>>>>>> 背包按钮被点击了");

        ClosePanel();
        UIManager.Instance.OpenPanel(UIConst.PackagePanel);
    }

    private void OnQuestBtn()
    {
        print(">>>>>>> 任务按钮被点击了");

        ClosePanel();
        UIManager.Instance.OpenPanel(UIConst.QuestPanel);
    }

    protected override void AddInputActionsCallbacks()
    {
        player = GameManager.Instance.player;
        if (player == null) return;

        var input = player.GetPlayerInput();
        if (input == null) return;

        if (!inputActionsBound)
        {
            //input.playerActions.Package.started += OnPackageStarted;
            input.playerActions.Tool1.started += (context) => OnToolStarted(0);
            input.playerActions.Tool2.started += (context) => OnToolStarted(1);
            input.playerActions.Tool3.started += (context) => OnToolStarted(2);
            inputActionsBound = true;
        }
    }

    protected override void RemoveInputActionCallbacks()
    {
        if (player == null) return;

        var input = player.GetPlayerInput();
        if (input == null) return;

        if (inputActionsBound)
        {
            input.playerActions.Package.started -= OnPackageStarted;
            //input.playerActions.Tool1.started -= OnTool1Started;
            inputActionsBound = false;
        }
    }

    private void OnPackageStarted(InputAction.CallbackContext context)
    {
        UIManager.Instance.OpenPanel(UIConst.PackagePanel);
        ClosePanel();
    }

    private void OnTool1Started(InputAction.CallbackContext context)
    {
        if(GameManager.Instance.player.CanUseGain)
        {
            UpdateToolPanel(0);
        }
    }

    private void OnToolStarted(int index)
    {
        if (GameManager.Instance.player.CanUseGain)
        {
            UpdateToolPanel(index);
        }
    }

    private void OnQuestComplete(LocalQuestData localQuestData)
    {
        UICompleteQuestText.gameObject.SetActive(true);
        UIQuestAnim.SetTrigger("Complete");
        Invoke("CloseComplete", 1.5f);
        Debug.Log("OnQuestComplete");
    }

    private void OnRemuneration(int index)
    {
        UIRemuneration.gameObject.SetActive(true);
        PackageTableItem tableItem = GameManager.Instance.GetPackageTableItemById(index);
        Texture2D t = (Texture2D)Resources.Load(tableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIRemunerationIcon.GetComponent<Image>().sprite = temp;

        UIQuestAnim.SetTrigger("Remuneration");
        Invoke("CloseRemuneration", 1.5f);

        Debug.Log("OnRemuneration");
    }

    private void CloseRemuneration()
    {
        UIRemuneration.gameObject.SetActive(false);
    }

    private void CloseComplete()
    {
        UICompleteQuestText.gameObject.SetActive(false);
    }

    private void HealthSystem_OnHit(object sender, System.EventArgs empty)
    {
        if (healthSystem == null) return;

        UIPlayer.GetComponent<PlayerPanel>().RefreshUI(this,healthSystem);
    }
}
