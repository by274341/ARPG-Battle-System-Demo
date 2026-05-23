using UnityEngine;
using UnityEngine.UI;

public class QuestCell : MonoBehaviour
{
    private Transform UIQuestName;
    private Transform UIQuestTarget;
    private Transform UIRemuneration;
    private Transform UIStartBtn;
    private Transform UIEndBtn;
    private Transform UICompleteBtn;

    public LocalQuestData currentQuestData { get; private set; }

    private void Awake()
    {
        InitUI();
    }

    private void Start()
    {
        RefreshUI();
    }

    private void InitUI()
    {
        InitUIName();
        InitClick();
    }

    private void InitUIName()
    {
        UIQuestName = transform.Find("Left/CellName/CellText");
        UIQuestTarget = transform.Find("Left/CellTarget/TargetText");
        UIRemuneration = transform.Find("Left/Remuneration");
        UIStartBtn = transform.Find("Right/StartBtn");
        UIEndBtn = transform.Find("Right/EndBtn");
        UICompleteBtn = transform.Find("Right/CompleteBtn");

        UIEndBtn.gameObject.SetActive(false);
        UICompleteBtn.gameObject.SetActive(false);
    }

    private void InitClick()
    {
        UIStartBtn.GetComponent<Button>().onClick.AddListener(OnStart);
        UIEndBtn.GetComponent<Button>().onClick.AddListener(OnEnd);
    }

    public void InitLocalQuest(LocalQuestData _currentQuestData)
    {
        currentQuestData = new();
        currentQuestData = _currentQuestData;
    }    

    public void RefreshUI()
    {
        UIQuestName.GetComponent<Text>().text = currentQuestData.questData.questName;
        UIQuestTarget.GetComponent<Text>().text = QuestManager.Instance.RefreshQuestTarget(currentQuestData);
        RefreshRemunerations();

        UIStartBtn.gameObject.SetActive(!currentQuestData.onQuest && !currentQuestData.questCompleted);
        UIEndBtn.gameObject.SetActive(currentQuestData.onQuest);
        UIEndBtn.GetComponent<Button>().interactable = currentQuestData.questCompleted;
        UICompleteBtn.gameObject.SetActive(!currentQuestData.onQuest && currentQuestData.questCompleted);
        UICompleteBtn.GetComponent<Button>().interactable = false;
    }

    private void RefreshRemunerations()
    {
        for(int i = 0; i < UIRemuneration.childCount; i ++)
        {
            RemunerationCell cell = UIRemuneration.GetChild(i).GetComponent<RemunerationCell>();
            if(cell != null)
            {
                cell.RefreshUI(currentQuestData.questData);
            }
        }
    }

    private void OnStart()
    {
        Debug.Log("<<<<<<<<<< 出发按钮被点击");

        QuestManager.Instance.StartCurrentQuest(this);
        UIStartBtn.gameObject.SetActive(false);
        UIEndBtn.gameObject.SetActive(true);
        RefreshUI();
    }

    private void OnEnd()
    {
        Debug.Log("<<<<<<<<<< 结束按钮被点击");

        QuestManager.Instance.GetRemuneration(currentQuestData);
        RefreshUI();
    }
}
