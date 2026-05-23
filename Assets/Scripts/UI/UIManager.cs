using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private static UIManager instance;

    private Transform uiRoot;

    //路径缓存字典
    public Dictionary<string, string> pathDict;
    //预制件缓存字典
    public Dictionary<string, GameObject> prefabDict;
    //已打开界面缓存字典
    public Dictionary<string, BasePanel> panelDict;

    public static UIManager Instance
    {
        get
        {
            if(instance == null)
            {
                instance = new UIManager();
            }

            return instance;
        }
    }

    public Transform UIRoot
    {
        get
        {
            if(uiRoot == null)
            {
                if(GameObject.Find("Canvas"))
                {
                    uiRoot = GameObject.Find("Canvas").transform;
                }
                else
                {
                    uiRoot = new GameObject("Canvas").transform;
                }
            }

            return uiRoot;
        }
    }

    private UIManager()
    {
        InitDicts();
    }

    private void InitDicts()
    {
        prefabDict = new Dictionary<string, GameObject>();
        panelDict = new Dictionary<string, BasePanel>();
        pathDict = new Dictionary<string, string>()
        {
            {UIConst.PackagePanel,"Package/PackagePanel" },
            {UIConst.MainPanel,"Main/MainPanel" },
            {UIConst.QuestPanel, "Quest/QuestPanel" },
            {UIConst.DialogPanel, "Dialog/DialogPanel" },
        };
    }

    public BasePanel OpenPanel(string name)
    {
        BasePanel panel = null;

        if(panelDict.TryGetValue(name, out panel))
        {
            if(panel.gameObject.activeSelf)
            {
                //Debug.LogError("界面已经打开" + name);

                return null;
            }
            else
            {
                panel.gameObject.SetActive(true);
                panel.OpenPanel(name);

                return panel;
            }

        }

        string path = "";
        if(!pathDict.TryGetValue(name, out path))
        {
            Debug.LogError("界面名称错误，未配置路径" + name);

            return null;
        }

        GameObject panelPrefab = null;
        if(!prefabDict.TryGetValue(name, out panelPrefab))
        {
            string realPath = "Prefab/Panel/" + path;

            panelPrefab = Resources.Load<GameObject>(realPath);
            prefabDict.Add(name, panelPrefab);
        }

        GameObject panelObject = GameObject.Instantiate(panelPrefab, UIRoot, false);
        panel = panelObject.GetComponent<BasePanel>();
        panelDict.Add(name, panel);
        panel.OpenPanel(name);

        return panel;
    }

    public bool ClosePanel(string name)
    {
        BasePanel panel = null;
        if(!panelDict.TryGetValue(name,out panel))
        {
            Debug.LogError("界面未被打开" + name);

            return false;
        }

        panel.ClosePanel();

        return true;
    }
}

public class UIConst
{
    public const string PackagePanel = "PackagePanel";

    public const string MainPanel = "MainPanel";

    public const string QuestPanel = "QuestPanel";

    public const string DialogPanel = "DialogPanel";
}
