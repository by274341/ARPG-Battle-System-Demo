using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public enum PanelType
{
    gamePanel,
    uiPanel,
}

public class GameManager : SinglemonoBase<GameManager>
{
    private static GameManager instance;

    private PackageTable packageTable;

    public Player player;

    public int CurrentConst = GameConst.PackageTypeWeapon;

    //public float waitTime;

    public List<string> equipChooseUid;

    public PanelType currentPanelType = PanelType.uiPanel;
    public event Action<int> GetItemEvent;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
        GetPackageLocalData();
        LoadEquipItem();

        PackageLocalData.Instance.Init();
    }

    private void Start()
    {
        UIManager.Instance.OpenPanel(UIConst.MainPanel);

        AddLockMouse();
    }

    public void AddLockMouse()
    {
        if (player == null) return;

        player.GetPlayerInput().playerActions.Mouse.performed += OnMouseUnLocked;
        player.GetPlayerInput().playerActions.Mouse.canceled += OnMouseLocked;
    }

    public void RemoveLockMouse()
    {
        if (player == null) return;

        player.GetPlayerInput().playerActions.Mouse.performed -= OnMouseUnLocked;
        player.GetPlayerInput().playerActions.Mouse.canceled -= OnMouseLocked;
    }

    public PackageTable GetPackageTable()
    {
        if(packageTable == null)
        {
            packageTable = Resources.Load<PackageTable>("Data/Package/PackageTable");
        }

        return packageTable;
    }

    public List<PackageLocalItem> GetPackageLocalData()
    {
        return PackageLocalData.Instance.LoadPackage();
    }

    public PackageTableItem GetPackageTableItemById(int id)
    {
        List<PackageTableItem> packageTableItems = GetPackageTable().DataList;

        foreach(PackageTableItem item in packageTableItems)
        {
            if(item.id == id)
            {
                return item;
            }
        }

        return null;
    }

    public PackageLocalItem GetPackageLocalItemByUId(string uid)
    {
        List<PackageLocalItem> packageLocalItems = GetPackageLocalData();

        foreach(PackageLocalItem item in packageLocalItems)
        {
            if(item.uid == uid)
            {
                return item;
            }
        }

        return null;
    }

    public List<PackageLocalItem> GetSortPackageLocalData(int packageType)
    {
        List<PackageLocalItem> packageLocalItems = GetPackageLocalData();

        if (packageLocalItems == null) return null;

        List<PackageLocalItem> packageLocalWeaponItems = new List<PackageLocalItem>();
        List<PackageLocalItem> packageLocalFoodItems = new List<PackageLocalItem>();

        packageLocalItems.Sort(new PackageItemComparer());

        foreach(PackageLocalItem item in packageLocalItems)
        {
            //PackageTableItem currentItem = GameManager.instance.GetPackageTableItemById(item.id);

            PackageTableItem currentItem = GetPackageTableItemById(item.id);

            switch (currentItem.type)
            {
                case GameConst.PackageTypeWeapon:
                    packageLocalWeaponItems.Add(item);
                    item.index = packageLocalWeaponItems.Count - 1;
                    break;
                case GameConst.PackageTypeHPFood:
                    packageLocalFoodItems.Add(item);
                    item.index = packageLocalFoodItems.Count - 1;
                    break;
            }
        }

        Debug.Log("食物数量: " + packageLocalFoodItems.Count);

        switch (packageType)
        {
            case GameConst.PackageTypeWeapon:
                return packageLocalWeaponItems;
            case GameConst.PackageTypeHPFood:
                return packageLocalFoodItems;
            default:
                return null;
        }
    }

    public void DeletePackageItem(string uid,bool needSave = true)
    {
        PackageLocalItem packageLocalItem = GetPackageLocalItemByUId(uid);
        if (packageLocalItem == null)
        {
            return;
        }

        PackageLocalData.Instance.Items.Remove(packageLocalItem);

        if(needSave)
        {
            PackageLocalData.Instance.SavePackage();
        }
    }

    public void DeletePackageItems(List<string> uidList)
    {
        foreach(string uid in uidList)
        {
            DeletePackageItem(uid, false);
        }

        PackageLocalData.Instance.SavePackage();
    }

    public PackageLocalItem GetDropByType(int type)
    {
        PackageLocalItem packageLocalItem = null;
        List<PackageTableItem> packageTableItemList = GetPackageDataByType(type);
        int randomIndex = UnityEngine.Random.Range(0, packageTableItemList.Count);
        PackageTableItem packageTableItem = packageTableItemList[randomIndex];
        Debug.Log(PackageLocalData.Instance.Items);
        foreach(PackageLocalItem item in PackageLocalData.Instance.Items)
        {
            if(packageTableItem.id == GetPackageLocalItemByUId(item.uid).id && packageTableItem.canOverlay)
            {
                item.num++;
                packageLocalItem = item;
                break;
            }
        }
        if (packageLocalItem == null)
        {
            packageLocalItem = new PackageLocalItem()
            {
                uid = Guid.NewGuid().ToString(),
                id = packageTableItem.id,
                num = 1,
                level = 1,
                isNew = true,
            };

            PackageLocalData.Instance.Items.Add(packageLocalItem);
        }

        if(equipChooseUid.Contains(packageLocalItem.uid))
        {
            MainPanel.Instance.RefreshToolPanel();
        }

        PackageLocalData.Instance.SavePackage();
        GetItemEvent?.Invoke(packageLocalItem.id);

        return packageLocalItem;
    }

    public void GetItemById(int index)
    {
        /*PackageTableItem packageTableItem = GetPackageTableItemById(index);
        PackageLocalItem packageLocalItem = null;

        foreach(var item in PackageLocalData.Instance.Items)
        {
            if(item.id == index)
            {
                packageLocalItem = item; 
            }
        }

        foreach (PackageLocalItem item in PackageLocalData.Instance.Items)
        {
            if (packageTableItem == GetPackageTableItemById(item.id) && packageTableItem.canOverlay)
            {
                item.num++;
                packageLocalItem = item;
            }
        }

        if(packageLocalItem != null)
        {
            if(packageTableItem.canOverlay)
            {
                packageLocalItem.num++;
            }
            else
            {
                packageLocalItem = new PackageLocalItem()
                {
                    uid = Guid.NewGuid().ToString(),
                    id = packageTableItem.id,
                    num = 1,
                    level = 1,
                    isNew = true,
                };
            }
        }
        else
        {
            packageLocalItem = new PackageLocalItem()
            {
                uid = Guid.NewGuid().ToString(),
                id = packageTableItem.id,
                num = 1,
                level = 1,
                isNew = true,
            };
        }

        PackageLocalData.Instance.Items.Add(packageLocalItem);

        if (equipChooseUid.Contains(packageLocalItem.uid))
        {
            MainPanel.Instance.RefreshToolPanel();
        }

        PackageLocalData.Instance.SavePackage();*/

        PackageLocalItem packageLocalItem = null;
        PackageTableItem packageTableItem = GetPackageTableItemById(index);
        if (packageTableItem == null) return;

        foreach (PackageLocalItem item in PackageLocalData.Instance.Items)
        {
            if (packageTableItem.id == GetPackageLocalItemByUId(item.uid).id && packageTableItem.canOverlay)
            {
                item.num++;
                packageLocalItem = item;
                break;
            }
        }
        if (packageLocalItem == null)
        {
            packageLocalItem = new PackageLocalItem()
            {
                uid = Guid.NewGuid().ToString(),
                id = packageTableItem.id,
                num = 1,
                level = 1,
                isNew = true,
            };

            PackageLocalData.Instance.Items.Add(packageLocalItem);
        }

        if (equipChooseUid.Contains(packageLocalItem.uid))
        {
            MainPanel.Instance.RefreshToolPanel();
        }

        PackageLocalData.Instance.SavePackage();
        GetItemEvent?.Invoke(packageLocalItem.id);
    }

    public void GetItemsById(int index, int num)
    {
        Debug.Log("获得物品:" + index + " 数量:" + num);
        for (int i = 0; i < num; i++)
        {
            GetItemById(index);
        }

        GetItemEvent?.Invoke(index);
    }

    public List<PackageTableItem> GetPackageDataByType(int type)
    {
        List<PackageTableItem> packageTableItemList = new List<PackageTableItem>();
        foreach(PackageTableItem item in GetPackageTable().DataList)
        {
            if(item.type == type)
            {
                packageTableItemList.Add(item);
            }
        }

        return packageTableItemList;
    }

    public void SaveEquipItem()
    {
       
    }

    public List<string> LoadEquipItem()
    {
        return null;
    }

    private void OnMouseUnLocked(InputAction.CallbackContext context)
    {
        MouseController.Instance.UnLockMouse();
    }

    private void OnMouseLocked(InputAction.CallbackContext context)
    {
        MouseController.Instance.LockMouse();
    }
}

public class PackageItemComparer : IComparer<PackageLocalItem>
{
    public int Compare(PackageLocalItem x, PackageLocalItem y)
    {
        PackageTableItem a = GameManager.Instance.GetPackageTableItemById(x.id);
        PackageTableItem b = GameManager.Instance.GetPackageTableItemById(y.id);

        int starComparison = b.star.CompareTo(a.star);

        if(starComparison == 0)
        {
            int idComparison = b.id.CompareTo(a.id);
            

            if(idComparison == 0)
            {
                return y.level.CompareTo(x.level);
            }

            return idComparison;
        }

        return starComparison;
    }
}

public class GameConst
{
    public const int PackageTypeWeapon = 1;
    public const int PackageTypeHPFood = 2;
    public const int PackageTypeAtkFood = 3;
    public const int PackageTypePrefectFood = 0;
}
