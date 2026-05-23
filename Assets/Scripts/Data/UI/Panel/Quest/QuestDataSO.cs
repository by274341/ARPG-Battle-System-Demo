using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestData_SO", menuName = "Data/Quest")]
public class QuestDataSO : ScriptableObject
{
    public List<QuestDetails> QuestDetailsList;
}

[Serializable]
public class QuestDetails
{
    [Header("任务数据")]
    [Header("任务信息")]
    public int questID;//任务ID
    public string questName;//任务名称
    public QuestType questType;//任务类型

    [Header("任务目标")]
    [Header("敌人数量以及类型")]
    public List<EnemyGroup> enemyGroupList;
    [Header("需要收集物品的数量以及类型")]
    public List<CollectGroup> collectGroupList;
    [Header("存活时长")]
    public float survivalTime;

    [Serializable]
    public class EnemyGroup
    {
        public string enemyName;
        [Tooltip("敌人数")] public int enemyCount;
        public ObjectMask spawnMask;
    }
    [Serializable]
    public class CollectGroup
    {
        public int collectID;//按照本地已经定义的ID
        public string collectName;
        [Tooltip("收集数")] public int collectCount;
    }

    [Header("参数")]

    [Header("任务报酬")]
    public int remunerationIndex;
    public int remunerationCount;

    [Header("是否为强制任务")]
    public bool isMandatoryQuest;

}
