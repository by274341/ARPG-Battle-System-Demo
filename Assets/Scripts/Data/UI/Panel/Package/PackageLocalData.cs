using UnityEngine;
using System.Collections.Generic;

public class PackageLocalData
{
    private static PackageLocalData instance;

    public static PackageLocalData Instance
    {
        get
        {
            if(instance == null)
            {
                instance = new PackageLocalData();
            }

            return instance;
        }
    }

    public List<PackageLocalItem> Items;

    public void Init()
    {
        Items = LoadPackage();
    }

    public void SavePackage()
    {
        DataManager.SaveData<PackageLocalData>(this, "PackageLocalData");
    }

    public List<PackageLocalItem> LoadPackage()
    {
        if(Items != null)
        {
            return Items;
        }
        if(DataManager.LoadData<PackageLocalData>("PackageLocalData") == null)
        {
            Items = new List<PackageLocalItem>();
            DataManager.SaveData<PackageLocalData>(this, "PackageLocalData");
        }

        return DataManager.LoadData<PackageLocalData>("PackageLocalData").Items;
    }
}

[System.Serializable]
public class PackageLocalItem
{
    public string uid;
    public int id;
    public int index;
    public int num;
    public int level;
    public bool isNew;
    public override string ToString()
    {
        return string.Format("[id]:{0}[num]:{1}", id, num);
    }
}


