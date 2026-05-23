using System.Collections.Generic;
using UnityEngine;
using static QuestDetails;

public class SpawnEnemys : MonoBehaviour
{
    [SerializeField] private Transform spawnParent;
    private List<Transform> spawnTransform;
    private List<QuestCell> currentQuestCellList;

    private void Awake()
    {
        InitSpawnTransform();

        currentQuestCellList = new();
    }

    private void Start()
    {
        QuestManager.Instance.QuestExterminateEvent += Instance_QuestExterminateEvent;
    }

    private void InitSpawnTransform()
    {
        spawnTransform = new List<Transform>();
        for(int i = 0; i < transform.childCount; i ++)
        {
            spawnTransform.Add(transform.GetChild(i));
        }
    }
    private void Instance_QuestExterminateEvent(QuestCell cell)
    {
        if (currentQuestCellList.Contains(cell)) return;

        currentQuestCellList.Add(cell);

        SpawnEnemy(cell);
    }

    private void SpawnEnemy(QuestCell cell)
    {
        if(spawnTransform == null || spawnTransform.Count == 0) return;

        List<EnemyGroup> enemyGroups = cell.currentQuestData.questData.enemyGroupList;
        foreach(var enemy in enemyGroups)
        {
            enemy.spawnMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.Enemy, enemy.spawnMask.index);
            ObjectPoolManager.Instance.Spawn(enemy.spawnMask, spawnTransform, transform.rotation, spawnParent, enemy.enemyCount + 1);
        }
    }
}
