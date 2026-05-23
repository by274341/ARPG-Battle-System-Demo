using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : SinglemonoBase<QuestManager>
{
    [SerializeField]private QuestDataSO questDataSO;
    private QuestData questData;
    private QuestType currentTarget;
    private Dictionary<QuestDetails.EnemyGroup, int> targetCount = new Dictionary<QuestDetails.EnemyGroup, int>();
    public LocalQuestData localQuestData; //{ get; private set; }
    public event Action<LocalQuestData> QuestEventForComplete;
    public event Action<QuestCell> QuestExterminateEvent;
    public QuestData QuestData => questData;
    protected override void Awake()
    {
        base.Awake();

        InitQuestData();
    }

    private void Start()
    {
        AddEvent();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            int index = UnityEngine.Random.Range(1, 3);
            localQuestData.TestAction?.Invoke(index);
        }
    }

    /// <summary>
    /// 添加对应ID的任务到当前任务列表
    /// </summary>
    /// <param name="ID"></param>
    public void AddQuestByID(int ID)
    {
        CopyQuestDataToCurrentQuest(questDataSO, questData, ID);
        DataManager.SaveData<QuestData>(questData, "QuestData");
    }

    public string RefreshQuestTarget(LocalQuestData localQuest)
    {
        if (localQuest.questTarget != null)
        {
            localQuest.questTarget = null;
        }

        currentTarget = localQuest.questData.questType;
        switch (currentTarget)
        {
            case QuestType.exterminate:
                foreach (var enemyGroup in localQuest.questData.enemyGroupList)
                {
                    localQuest.questTarget += $"任务目标：击杀{enemyGroup.enemyName}{enemyGroup.enemyCount + 1}只。\n";
                }
                break;
            case QuestType.collect:
                foreach (var collectGroup in localQuest.questData.collectGroupList)
                {
                    localQuest.questTarget += $"任务目标：收集{collectGroup.collectName}{collectGroup.collectCount}个。\n";
                }
                break;
            case QuestType.survival:
                localQuest.questTarget = $"任务目标：存活时间：{localQuest.questData.survivalTime}。";
                break;
            case QuestType.Default:
                localQuest.questTarget = null;
                break;
        }

        return localQuest.questTarget;
    }

    /// <summary>
    /// 根据ID获取当前任务列表中的任务
    /// </summary>
    /// <param name="_ID"></param>
    /// <returns></returns>
    public LocalQuestData GetQuestByID(int _ID)
    {
        LocalQuestData localQuest = questData.localQuestDataList?.Find(currentQuestDataList => currentQuestDataList.questData.questID == _ID);
        if (localQuest == null)
        {
            Debug.LogWarning("当前任务列表中未找到该任务");

            return null;
        }
        else
        {
            Debug.Log($"<<<<<<<<<< 任务ID：{localQuest.questData.questID}，任务名称：{localQuest.questData.questName}。");

            return localQuest;
        }
    }

    /// <summary>
    /// 从任务数据中复制对应ID的任务数据到当前任务列表
    /// </summary>
    /// <param name="source"></param>
    /// <param name="destination"></param>
    /// <param name="ID"></param>
    private void CopyQuestDataToCurrentQuest(QuestDataSO source, QuestData destination, int ID)
    {
        QuestDetails questDetailToCopy = source.QuestDetailsList.Find(quest => quest.questID == ID);

        if (questDetailToCopy != null)
        {
            LocalQuestData newLocalQuestData = new();

            if (destination.localQuestDataList == null)
            {
                destination.localQuestDataList = new();
            }
            else
            {
                
                foreach (var item in destination.localQuestDataList)
                {
                    if (item.questData == questDetailToCopy)
                    {
                        newLocalQuestData = item;
                    }
                }
            }

            if (newLocalQuestData.questData == null)
            {
                newLocalQuestData = new LocalQuestData()
                {
                    questData = questDetailToCopy,
                    questTarget = null,
                    isClear = false,

                    missID = false,

                    onQuest = false,

                    questCompleted = false,
                };

                destination.localQuestDataList.Add(newLocalQuestData);
                DataManager.SaveData<QuestData>(destination, "QuestData");
            }
            else
            {
                Debug.LogWarning("当前任务列表已包含该任务");
            }
        }
        else
        {
            Debug.LogWarning("未找到对应的ID");
        }
    }

    #region 废弃方法（复制任务数据到当前数据）
    /*private void CopyQuestDataToCurrentQuest(QuestDataSO source, CurrentQuestDataSO destination, int ID)
    {
        isClear = false;
        missID = false;

        if(destination.enemyGroupList != null)
        {
            destination.enemyGroupList.Clear();
        }
        if(destination.collectGroupList != null)
        {
            destination.collectGroupList.Clear();
        }

        QuestDetails questDetailToCopy = source.QuestDetailsList.Find(quest => quest.questID == ID);
        if(questDetailToCopy != null)
        {
            destination.questID = questDetailToCopy.questID;
            destination.questName = questDetailToCopy.questName;
            destination.questType = questDetailToCopy.questType;
            destination.questDescription = questDetailToCopy.questDescription;

            destination.survivalTime = questDetailToCopy.survivalTime;

            destination.remuneration = questDetailToCopy.remuneration;
            //destination.onQuest = questDetailToCopy.onQuest;
            //destination.questCompleted = questDetailToCopy.questCompleted;
            destination.isMandatoryQuest = questDetailToCopy.isMandatoryQuest;

            foreach(QuestDetails.EnemyGroup sourceEnemyGroup in questDetailToCopy.enemyGroupList)
            {
                CurrentQuestDataSO.EnemyGroup destinationEnemyGroup = new CurrentQuestDataSO.EnemyGroup
                {
                    enemyID = sourceEnemyGroup.enemyID,
                    enemyName = sourceEnemyGroup.enemyName,
                    enemyCount = sourceEnemyGroup.enemyCount,
                    enemyPrefab = sourceEnemyGroup.enemyPrefab,
                };

                destination.enemyGroupList.Add(destinationEnemyGroup);
            }

            foreach(QuestDetails.CollectGroup sourceCollectGroup in questDetailToCopy.collectGroupList)
            {
                CurrentQuestDataSO.CollectGroup destinationCollectGroup = new CurrentQuestDataSO.CollectGroup
                {
                    collectID = sourceCollectGroup.collectID,
                    collectName = sourceCollectGroup.collectName,
                    collectCount = sourceCollectGroup.collectCount,

                };

                destination.collectGroupList.Add(destinationCollectGroup);
            }
        }
        else
        {
            missID = true;
            Debug.LogWarning("未找到对应的ID");
        }
    }*/
    #endregion

    private void InitQuestData()
    {
        questDataSO = Resources.Load<QuestDataSO>("Data/QuestData/QuestData_SO");
        if(questDataSO == null)
        {
            Debug.LogError("questListData资源加载失败");

            return;
        }

        if (questData == null)
        {
            questData = new();
        }

        QuestData loadedData = DataManager.LoadData<QuestData>("QuestData");
        if(loadedData.localQuestDataList != null)
        {
            questData = loadedData;
        }
        else
        {
            questData = new();
            questData.localQuestDataList = new();
        }
    }

    public void ClearCurrentQuest(LocalQuestData localQuest)
    {
        if (localQuest.questData.isMandatoryQuest)
        {
            return;
        }
        Debug.Log($"<<<<<<<<<< 已放弃当前任务。");
        localQuest.isClear = true;
        ResetQuestData(localQuest);
    }

    /// <summary>
    /// 清空列表内容
    /// </summary>
    private void ResetQuestData(LocalQuestData localQuest)
    {
        if (!questData.localQuestDataList.Contains(localQuest))
        {
            Debug.LogWarning("当前任务列表不包含该任务");
            return;
        }

        questData.localQuestDataList.Remove(localQuest);
        DataManager.SaveData<QuestData>(questData, "QuestData");
    }

    private void AddEvent()
    {
        DialogManager.Instance.currentDialogEvent += AddQuestFromDialog;
    }

    private void RemoveEvent()
    {
        DialogManager.Instance.currentDialogEvent -= AddQuestFromDialog;
    }

    private void AddQuestFromDialog(LocalDialogData currentDialog)
    {
        LocalQuestData localQuest = GetQuestByID(currentDialog.dialogDataInfo.startQuestID);

        if(localQuest != null)
        {
            Debug.Log("该任务已存在");
            return;
        }
        else
        {
            Debug.Log(currentDialog.dialogDataInfo.startQuestID);
            AddQuestByID(currentDialog.dialogDataInfo.startQuestID);
        }
    }

    /// <summary>
    /// 开始当前任务
    /// </summary>
    /// <param name="cell"></param>
    public void StartCurrentQuest(QuestCell cell)
    {
        cell.currentQuestData.onQuest = true;

        localQuestData = cell.currentQuestData;

        QuestDetails questDetails = cell.currentQuestData.questData;

        switch (questDetails.questType)
        {
            case QuestType.exterminate:
                foreach (var enemyGroup in questDetails.enemyGroupList)
                {
                    Debug.Log($"<<<<<<<<<< 任务目标：击杀{enemyGroup.enemyName}{enemyGroup.enemyCount}只。");

                    targetCount.Add(enemyGroup, enemyGroup.enemyCount);
                    QuestExterminateEvent?.Invoke(cell);
                    cell.currentQuestData.TestAction += (int targetID) => ExterminateQuest(targetID, enemyGroup, cell);
                }
                break;
            case QuestType.collect:
                foreach (var collectGroup in questDetails.collectGroupList)
                {
                    Debug.Log($"<<<<<<<<<< 任务目标：收集{collectGroup.collectName}{collectGroup.collectCount}个。");
                }
                break;
            case QuestType.survival:
                Debug.Log($"<<<<<<<<<< 任务目标：存活时间：{questDetails.survivalTime}。");
                break;
            case QuestType.Default:
                Debug.Log("<<<<<<<<<< 该任务无具体目标。");
                break;
        }
    }

    /// <summary>
    /// 更新击杀任务
    /// </summary>
    /// <param name="targetID"></param>
    /// <param name="enemyGroup"></param>
    /// <param name="cell"></param>
    private void ExterminateQuest(int targetID, QuestDetails.EnemyGroup enemyGroup, QuestCell cell)
    {
        if (targetID != enemyGroup.spawnMask.index || !targetCount.ContainsKey(enemyGroup)) return;

        targetCount[enemyGroup]--;

        if (targetCount[enemyGroup] > 0)
        {
            Debug.Log($"击杀了{enemyGroup.enemyName}，还需击杀{targetCount[enemyGroup]}只");
        }
        else
        {
            targetCount[enemyGroup] = 0;
            targetCount.Remove(enemyGroup);
            cell.currentQuestData.TestAction = null;
            Debug.Log($"{enemyGroup.enemyName}已全部击杀");
        }

        if(targetCount.Count == 0)
        {
            CompleteCurrentQuest(cell.currentQuestData);
            cell.RefreshUI();
            targetCount.Clear();
            Debug.Log("任务目标已全部完成");
        }
    }

    /// <summary>
    /// 完成当前任务
    /// </summary>
    /// <param name="localQuest"></param>
    public void CompleteCurrentQuest(LocalQuestData localQuest)
    {
        if (localQuest.questCompleted) return;
        localQuest.questCompleted = true;
        QuestEventForComplete?.Invoke(localQuest);
        DataManager.SaveData<QuestData>(questData, "QuestData");
        Debug.Log($"<<<<<<<<<< 任务完成。");
    }

    /// <summary>
    /// 获取报酬
    /// </summary>
    /// <param name="currentQuestData"></param>
    public void GetRemuneration(LocalQuestData localQuest)
    {
        if (!localQuest.questCompleted) return;

        localQuest.onQuest = false;
        GameManager.Instance.GetItemsById(localQuest.questData.remunerationIndex, localQuest.questData.remunerationCount);
        //ResetQuestData(localQuest);
        DataManager.SaveData<QuestData>(questData, "QuestData");

        Debug.Log($"<<<<<<<<<< 领取报酬。");
    }
}

public enum QuestType
{
    //无属性，歼灭，收集，存活
    Default,
    exterminate,
    collect,
    survival,
}
