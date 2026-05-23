
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VFXManager : SinglemonoBase<VFXManager>
{
    [SerializeField]private List<VFXPool> allPools;

    private Dictionary<int, Queue<GameObject>> PlayerPoolDictionary;
    private Dictionary<int, Queue<GameObject>> EnemyPoolDictionary;

    protected override void Awake()
    {
        base.Awake();

        PlayerPoolDictionary = new Dictionary<int, Queue<GameObject>>();
        EnemyPoolDictionary = new Dictionary<int, Queue<GameObject>>();

        
    }

    private void Start()
    {
        foreach (var pool in allPools)
        {
            Queue<GameObject> poolGameObject = new Queue<GameObject>();
            GameObject obj = Instantiate(pool.VFXprefab);
            obj.SetActive(false);
            poolGameObject.Enqueue(obj);

            if (pool.vfxTag == VFXTag.Player)
            {
                PlayerPoolDictionary.Add(pool.index, poolGameObject);
            }
            else if (pool.vfxTag == VFXTag.Enemy)
            {
                EnemyPoolDictionary.Add(pool.index, poolGameObject);
            }
        }
    }

    public Dictionary<int, Queue<GameObject>> GetPlayerPoolDictionary()
    {
        return PlayerPoolDictionary;
    }

    public Dictionary<int, Queue<GameObject>> GetEnemyPoolDictionary()
    {
        return EnemyPoolDictionary;
    }
    public GameObject SpawnVFX(Dictionary<int, Queue<GameObject>> poolDictionary,int index,Vector3 position,Quaternion rotation,Transform parent)
    {
        if(!poolDictionary.ContainsKey(index))
        {
            return null;
        }

        GameObject obj = poolDictionary[index].Dequeue();
        obj.SetActive(true);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.transform.SetParent(parent);
        StartCoroutine(ReturnToPoolAfterFinish(poolDictionary,index, obj, 0.8f));

        return obj;
    }

    private IEnumerator ReturnToPoolAfterFinish(Dictionary<int, Queue<GameObject>> poolDictionary ,int index,GameObject obj,float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
        poolDictionary[index].Enqueue(obj);
    }
}

[Serializable]
public class VFXPool
{
    public int index;
    public VFXTag vfxTag;
    public GameObject VFXprefab;
}

public enum VFXTag
{
    Player,
    Enemy
}
