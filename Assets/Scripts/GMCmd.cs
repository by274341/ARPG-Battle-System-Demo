using System;
using System.Collections.Generic;
using UnityEngine;

public class GMCmd : MonoBehaviour
{
    [UnityEditor.MenuItem("GMCmd/读取表格")]

    public static void ReadTable()
    {
        PackageTable packageTable = Resources.Load<PackageTable>("Panel/Package/PackageTable");

        foreach (PackageTableItem packageTableItem in packageTable.DataList)
        {
            Debug.Log(string.Format("【id】: {0},【name】: {1}", packageTableItem.id, packageTableItem.name));
        }
    }

    [UnityEditor.MenuItem("GMCmd/创建背包测试数据")]
    public static void CreateLocalPackageData()
    {
        PackageLocalData.Instance.Items = new List<PackageLocalItem>();

        for (int i = 0; i < 23; i++)
        {
            PackageLocalItem packageLocalItem = new()
            {
                uid = Guid.NewGuid().ToString(),
                id = i,
                num = 1,
                level = 1,
                isNew = i % 2 == 1,
            };

            PackageLocalData.Instance.Items.Add(packageLocalItem);
        }

        PackageLocalData.Instance.SavePackage();
    }

    [UnityEditor.MenuItem("GMCmd/添加随机背包测试数据")]
    public static void CreateRandomLocalPackageData()
    {
        for(int i = 0; i < 10; i ++)
        {
            GameManager.Instance.GetDropByType(1);
        }
    }

    [UnityEditor.MenuItem("GMCmd/添加指定id背包测试数据")]
    public static void CreateLocalPackageDataById()
    {
        GameManager.Instance.GetItemById(16);
    }

    [UnityEditor.MenuItem("GMCmd/读取背包测试数据")]
    public static void ReadLocalPackageData()
    {
        List<PackageLocalItem> readItem = PackageLocalData.Instance.LoadPackage();
        foreach (PackageLocalItem item in readItem)
        {
            Debug.Log(item);
        }
    }

    [UnityEditor.MenuItem("GMCmd/打开背包主页面")]
    public static void OpenPackagePanel()
    {
        UIManager.Instance.OpenPanel(UIConst.PackagePanel);
    }
}
