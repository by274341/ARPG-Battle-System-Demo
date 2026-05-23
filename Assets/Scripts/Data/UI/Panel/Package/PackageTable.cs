using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data/Panel", menuName = "PackageTable")]
public class PackageTable : ScriptableObject
{
    public List<PackageTableItem> DataList = new List<PackageTableItem>();
}

[System.Serializable]
public class PackageTableItem
{
    public int id;
    public int type;
    public int star;
    public string name;
    public float gain;
    public string description;
    public string skillDescription;
    public string imagePath;
    public int num;
    public bool canOverlay;

    public ObjectMask spawnMask;
}
