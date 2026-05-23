using UnityEngine;
using UnityEngine.UI;

public class QuestPanel : BasePanel
{
    private Transform UICenter;
    private Transform UIClose;

    protected override void Awake()
    {
        base.Awake();

        InitUI();
    }

    private void Start()
    {
        InitClick();
        RefreshUICenter();
    }

    public override void OpenPanel(string name)
    {
        base.OpenPanel(name);

        RefreshUICenter();
    }

    public override void ClosePanel()
    {
        base.ClosePanel();
    }

    private void InitUI()
    {
        UICenter = transform.Find("Center");
        UIClose = transform.Find("Top/Close");
    }

    private void RefreshUICenter()
    {
        if (UICenter.childCount > 0)
        {
            for (int i = 0; i < UICenter.childCount; i++)
            {
                UICenter.GetChild(i).gameObject.SetActive(false);
            }
        }

        if (QuestManager.Instance.QuestData.localQuestDataList == null)
        {
            return;
        }

        for (int i = 0; i < QuestManager.Instance.QuestData.localQuestDataList.Count; i++)
        {
            if (i < UICenter.childCount)
            {
                Transform centerChild = UICenter.GetChild(i);
                centerChild.gameObject.SetActive(true);
                QuestCell questCell = centerChild.GetComponent<QuestCell>();
                questCell.InitLocalQuest(QuestManager.Instance.QuestData.localQuestDataList[i]);
                questCell.RefreshUI();
            }
            else
            {
                GameObject questCellPrefab = Resources.Load<GameObject>("Prefab/UI/Panel/Quest/QuestCell");
                GameObject questCell = Instantiate(questCellPrefab, UICenter);
                questCell.GetComponent<QuestCell>().InitLocalQuest(QuestManager.Instance.QuestData.localQuestDataList[i]);
                questCell.GetComponent<QuestCell>().RefreshUI();
            }
        }
    }

    private void InitClick()
    {
        UIClose.GetComponent<Button>().onClick.AddListener(OnCloseClick);
    }

    private void OnCloseClick()
    {
        UIManager.Instance.OpenPanel(UIConst.MainPanel);
        ClosePanel();
    }
}
