using MagicaCloth2;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ObjectPoolManager : SinglemonoBase<ObjectPoolManager>
{
    [SerializeField] private EnemysTable enemysTable;
    [SerializeField] private VFXTable vfxTable;
    private Dictionary<ObjectMask, Queue<GameObject>> spawnPoolDict;
    private Queue<GameObject> newObjectQueue = new();

    protected override void Awake()
    {
        base.Awake();

        spawnPoolDict = new Dictionary<ObjectMask, Queue<GameObject>>();
    }

    public List<GameObject> Spawn(ObjectMask spawnMask, List<Transform> spawnTransform, Quaternion spawnRotation, Transform parent, int count)
    {
        List<GameObject> spawnedObjects = new List<GameObject>();
        if (count <= 0 || spawnMask == null || spawnMask.spawnObj == null) return spawnedObjects;

        if(!spawnPoolDict.ContainsKey(spawnMask))
        {
            newObjectQueue = new Queue<GameObject>();
            spawnPoolDict.Add(spawnMask, newObjectQueue);
        }

        Queue<GameObject> objectQueue = spawnPoolDict[spawnMask];
        List<Transform> normalSpawnTransform = new List<Transform>(spawnTransform);

        for(int i = 0; i < count; i ++)
        {
            GameObject obj;
            if (objectQueue.Count == 0)
            {
                obj = Instantiate(spawnMask.spawnObj);
                obj.SetActive(false);
            }
            else
            {
                obj = objectQueue.Dequeue();
            }

            if(normalSpawnTransform.Count == 0)
            {
                normalSpawnTransform = new List<Transform>(spawnTransform);
            }    

            int spawnCount = normalSpawnTransform.Count;
            int rangeIndex = UnityEngine.Random.Range(0, spawnCount);
            Transform rangeTransform = normalSpawnTransform[rangeIndex];
            normalSpawnTransform.RemoveAt(rangeIndex);
            obj.SetActive(true);

            obj.transform.SetParent(parent, false);
            obj.transform.position = rangeTransform.position;
            obj.transform.rotation = spawnRotation;
            spawnedObjects.Add(obj);
        }

        return spawnedObjects;
    }

    public GameObject Spawn(ObjectMask spawnMask, Vector3 spawnPosition, Quaternion spawnRotation, Transform parent)
    {
        if (!spawnPoolDict.ContainsKey(spawnMask))
        {
            newObjectQueue = new Queue<GameObject>();
            spawnPoolDict.Add(spawnMask, newObjectQueue);
        }

        Queue<GameObject> objectQueue = spawnPoolDict[spawnMask];
        GameObject obj;
        if (objectQueue.Count == 0)
        {
            obj = Instantiate(spawnMask.spawnObj);
            obj.SetActive(false);
        }
        else
        {
            obj = objectQueue.Dequeue();
        }

        obj.transform.SetParent(parent, false);
        obj.transform.position = spawnPosition;
        obj.transform.rotation = spawnRotation;
        obj.SetActive(true);

        return obj;
    }

    public void DeSpawn(ObjectMask spawnMask, GameObject obj)
    {
        if (obj == null || spawnMask == null || spawnMask.spawnObj == null) return;


        if (!spawnPoolDict.ContainsKey(spawnMask))
        {
            spawnPoolDict.Add(spawnMask, new Queue<GameObject>());
        }

        Queue<GameObject> targetQueue = spawnPoolDict[spawnMask];

        obj.SetActive(false);
        if(obj.transform.parent != null)
        {
            obj.transform.SetParent(null);
        }
        obj.transform.position = Vector3.zero;
        obj.transform.rotation = Quaternion.identity;

        targetQueue.Enqueue(obj);
    }

    public ObjectMask GetObjectByID(ObjectTag objectTag, int ID)
    {
        List<ObjectMask> objectMasks;
        switch(objectTag)
        {
            case ObjectTag.Enemy:
                objectMasks = new List<ObjectMask>(enemysTable.enemyMaskList);
                break;
            case ObjectTag.VFX:
                objectMasks = new List<ObjectMask>(vfxTable.vfxMaskList);
                break;
            default:
                objectMasks = new List<ObjectMask>();
                return null;
        }

        if(objectMasks.Count == 0) return null;

        foreach (var objectMask in objectMasks)
        {
            if (objectMask.index == ID)
            {
                return objectMask;
            }
        }
        
        return null;
    }
}

[Serializable]
public class ObjectMask
{
    public int index;
    public GameObject spawnObj;
    public ObjectTag spawnTag;

    public override int GetHashCode()
    {
        return index ^ spawnObj.GetHashCode() ^ spawnTag.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        if (obj is not ObjectMask other) return false;
        return index == other.index && spawnObj == other.spawnObj && spawnTag == other.spawnTag;
    }
}

public enum ObjectTag
{
    Drop,
    Enemy,
    VFX,
}
