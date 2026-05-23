using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestData
{
    public List<LocalQuestData> localQuestDataList;
}

[Serializable]
public class LocalQuestData
{
    [Header("数据获取")]

    public QuestDetails questData;

    public string questTarget;

    public bool isClear;
    public bool missID;

    [Header("任务进行中数据")]
    [Header("任务状态")]
    public bool onQuest;

    [Header("任务是否完成")]
    public bool questCompleted;

    public Action<int> TestAction;
}
