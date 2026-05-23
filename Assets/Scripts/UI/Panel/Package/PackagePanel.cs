using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum PackageMode
{
    delete = -1,
    equip = -2,
    weapon = 1,
    food = 2,
}

public class PackagePanel : BasePanel
{
    private Transform UIMenu;
    private Transform UIMenuWeapon;
    private Transform UIMenuFood;
    private Transform UIMenuWeaponSelectIcon;
    private Transform UIMenuWeaponDontSelectIcon;
    private Transform UIMenuFoodSelectIcon;
    private Transform UIMenuFoodDontSelectIcon;
    private Transform UILeftTopBtn;
    private Transform UIRightTopBtn;
    private Transform UIScrollView;
    private Transform UIDetailPanel;
    private Transform UIBottomMenu;
    private Transform UIDeleteBtn;
    private Transform UICloseBtn;
    private Transform UIDeletePanel;
    private Transform UIDeleteBackBtn;
    private Transform UIDeleteConfirmBtn;
    private Transform UIEquipBtn;
    private Transform UIEquipPanel;
    private Transform UIEquipBackBtn;
    private Transform UIEquipTools;

    public GameObject PackageUIItemPrefab;

    public List<string> deleteChooseUid;
    public List<string> equipChooseUid;

    public PackageMode CurrentMode = PackageMode.weapon;
    public PackageMode PreMode = PackageMode.weapon;

    //滚动视图
    public float offsetX;
    public float offsetY;
    private PackageCell cell;
    private Dictionary<int, List<string>> allUid;
    private List<PackageCell> showCellItems;
    private ScrollRect scrollRect;
    private RectTransform scrollContent;
    private int totalNum;
    private int column;
    private int row;
    private int preStateIndex;
    private int maxShowCellNum;
    private int totalRow;
    private float cellWidth;
    private float cellHeight;

    private string _chooseUid;

    public string ChooseUid
    {
        get
        {
            return _chooseUid;
        }
        set
        {
            _chooseUid = value;
            RefreshDescription();
        }
    }

    protected override void Awake()
    {
        base.Awake();

        InitUI();

        CurrentMode = PackageMode.weapon;
    }

    private void Start()
    {
        InitScrollView(CurrentMode);

        if(GameManager.Instance.equipChooseUid.Count > 0)
        {
            equipChooseUid = GameManager.Instance.equipChooseUid;

            RefreshToolPanel();
            RefreshEquipPanel();
        }
        else
        {
            equipChooseUid = new List<string>();
        }
    }

    public override void OpenPanel(string name)
    {
        base.OpenPanel(name);

        InitScrollView(CurrentMode);
    }

    public override void ClosePanel()
    {
        base.ClosePanel();
    }

    private void InitUI()
    {
        InitUIName();
        InitClick();
    }

    private void InitUIName()
    {
        UIMenu = transform.Find("CenterTop/Menu");
        UIMenuWeapon = transform.Find("CenterTop/Menu/Weapon");
        UIMenuWeaponSelectIcon = transform.Find("CenterTop/Menu/Weapon/SelectIcon");
        UIMenuWeaponDontSelectIcon = transform.Find("CenterTop/Menu/Weapon/DontSelectIcon");
        UIMenuFood = transform.Find("CenterTop/Menu/Food");
        UIMenuFoodSelectIcon = transform.Find("CenterTop/Menu/Food/SelectIcon");
        UIMenuFoodDontSelectIcon = transform.Find("CenterTop/Menu/Food/DontSelectIcon");
        UILeftTopBtn = transform.Find("LeftTop/Button");
        UIRightTopBtn = transform.Find("RightTop/Button");
        UIScrollView = transform.Find("Center/ScrollView");
        UIDetailPanel = transform.Find("Center/DetailPanel");
        UIBottomMenu = transform.Find("Bottom/BottomMenu");
        UIDeleteBtn = transform.Find("Bottom/BottomMenu/DeleteBtn");
        UICloseBtn = transform.Find("Bottom/BottomMenu/CloseBtn");
        UIDeletePanel = transform.Find("Bottom/DeletePanel");
        UIDeleteBackBtn = transform.Find("Bottom/DeletePanel/Back");
        UIDeleteConfirmBtn = transform.Find("Bottom/DeletePanel/ConfirmBtn");
        UIEquipBtn = transform.Find("Bottom/BottomMenu/EquipBtn");
        UIEquipPanel = transform.Find("Bottom/EquipPanel");
        UIEquipBackBtn = transform.Find("Bottom/EquipPanel/Back");
        UIEquipTools = transform.Find("Bottom/EquipPanel/Tools");

        UIMenuWeaponDontSelectIcon.gameObject.SetActive(false);
        UIMenuWeaponSelectIcon.gameObject.SetActive(true);
        UIMenuFoodSelectIcon.gameObject.SetActive(false);
        UIMenuFoodDontSelectIcon.gameObject.SetActive(true);
        UIEquipPanel.gameObject.SetActive(false);
    }

    private void InitClick()
    {
        UIMenuWeapon.GetComponent<Button>().onClick.AddListener(OnClickWeapon);
        UIMenuFood.GetComponent<Button>().onClick.AddListener(OnClickFood);
        UILeftTopBtn.GetComponent<Button>().onClick.AddListener(OnClickLeft);
        UIRightTopBtn.GetComponent<Button>().onClick.AddListener(OnClickRight);
        UIDeleteBtn.GetComponent<Button>().onClick.AddListener(OnClickDelete);
        UICloseBtn.GetComponent<Button>().onClick.AddListener(OnClickClose);
        UIDeleteBackBtn.GetComponent<Button>().onClick.AddListener(OnDeleteBack);
        UIDeleteConfirmBtn.GetComponent<Button>().onClick.AddListener(OnDeleteConfirm);
        UIEquipBtn.GetComponent<Button>().onClick.AddListener(OnClickEquip);
        UIEquipBackBtn.GetComponent<Button>().onClick.AddListener(OnEquipBack);
    }

    private void InitScrollView(PackageMode packageMode)
    {
        totalNum = 0;
        totalNum = InitUidDict(packageMode);

        scrollRect = UIScrollView.GetComponent<ScrollRect>();
        scrollContent = scrollRect.content;

        for(int i = 0; i < scrollContent.childCount; i ++)
        {
            scrollContent.GetChild(i).gameObject.SetActive(false);
        }

        var rect = UIScrollView.GetComponent<RectTransform>().rect;
        float width = rect.width;
        float height = rect.height;

        cell = scrollContent.GetChild(0).GetComponent<PackageCell>();
        cell.gameObject.SetActive(true);
        var cellRect = cell.GetComponent<RectTransform>().rect;
        cellWidth = cellRect.width;
        cellHeight = cellRect.height;

        column = Mathf.FloorToInt(width / (cellWidth + offsetX));
        row = Mathf.CeilToInt(height / (cellHeight + offsetY));
        maxShowCellNum = column * (row + 1);
        Debug.Log("width: " + width);
        Debug.Log("height: " + height);
        totalRow = Mathf.CeilToInt((float)totalNum / column);

        cell.gameObject.SetActive(false);

        var contentHeight = totalRow * (cellHeight + offsetY);
        var contentWidth = scrollContent.sizeDelta.x;
        var contentSize = new Vector2(contentWidth, contentHeight);
        scrollContent.sizeDelta = contentSize;

        StartCoroutine(CreateCell(packageMode));

        scrollRect.onValueChanged.AddListener(ScrollViewOnValueChanged);
    }

    private void ScrollViewOnValueChanged(Vector2 pos)
    {
        UpdateScrollView(CurrentMode);
    }

    private void UpdateScrollView(PackageMode packageMode)
    {
        var y = scrollContent.anchoredPosition.y;
        y = Mathf.Max(0, y);

        var firstRow = Mathf.FloorToInt(y / (cellHeight + offsetY));
        if(firstRow >= 0 && (firstRow + row) < totalRow)
        {
            var firstIndex = firstRow * column;
            if (firstIndex == preStateIndex) return;

            for(int i = firstIndex; i < (firstIndex + maxShowCellNum); i ++)
            {
                var index = i;
                if (index > totalNum) return;

                ScrollUpdateCell(index, firstIndex, packageMode);
            }

            preStateIndex = firstIndex;
        }

        UIMenuWeaponDontSelectIcon.gameObject.SetActive(CurrentMode != PackageMode.weapon);
        UIMenuWeaponSelectIcon.gameObject.SetActive(CurrentMode == PackageMode.weapon);
        UIMenuFoodSelectIcon.gameObject.SetActive(CurrentMode == PackageMode.food);
        UIMenuFoodDontSelectIcon.gameObject.SetActive(CurrentMode != PackageMode.food);
    }

    private void ScrollUpdateCell(int index, int firstIndex, PackageMode packageMode)
    {
        if (index - firstIndex >= maxShowCellNum) return;
        if(index > totalNum) return;

        var packageCell = showCellItems[index - firstIndex];
        UpdateCell(packageCell, index, packageMode);
    }

    private IEnumerator CreateCell(PackageMode packageMode)
    {
        var showCellNum = Mathf.Min(maxShowCellNum, totalNum);

        showCellItems = new(showCellNum);

        for(int i = 0; i < showCellNum; i ++)
        {
            yield return null;

            int index = i;

            if(scrollContent.childCount < showCellNum)
            {
                Instantiate(cell.gameObject, scrollContent);
            }
            else if(!scrollContent.GetChild(index).gameObject.activeSelf)
            {
                scrollContent.GetChild(index).gameObject.SetActive(true);
            }

            var packageCell = scrollContent.GetChild(index).gameObject.GetComponent<PackageCell>();
            packageCell.gameObject.SetActive(false);
            UpdateCell(packageCell, index, packageMode);

            showCellItems.Add(packageCell);
        }
    }

    private void UpdateCell(PackageCell cell, int index, PackageMode packageMode)
    {
        if (cell == null || index >= totalNum) return;

        cell.gameObject.SetActive(true);
        var localItem = GameManager.Instance.GetPackageLocalItemByUId(allUid[(int)packageMode][index]); 
        cell.Refresh(localItem, this, UpdateCellPos(localItem.index));
    }

    private Vector2 UpdateCellPos(int index)
    {
        var curColumn = index % column;
        var curX = curColumn * (cellWidth + offsetX);

        var curRow = index / column;
        var curY = -curRow * (cellHeight + offsetY);

        var pos = new Vector2(curX + 140, curY - 95);

        return pos;
    }

    private int InitUidDict(PackageMode packageMode)
    {
        List<string> uid = new();

        if (allUid == null || allUid.Count == 0)
        {
            allUid = new();
        }

        foreach (var item in GameManager.Instance.GetSortPackageLocalData((int)packageMode))
        {
            uid.Add(item.uid);
        }

        if (!allUid.ContainsKey((int)packageMode))
        {
            allUid.Add((int)packageMode, uid);
        }
        else
        {
            allUid[(int)packageMode] = uid;
        }

        return uid.Count;
    }

    public void AddChooseDeleteUid(string uid)
    {
        deleteChooseUid ??= new List<string>();
        if(!deleteChooseUid.Contains(uid))
        {
            deleteChooseUid.Add(uid);
        }
        else
        {
            deleteChooseUid.Remove(uid);
        }

        RefreshDeletePanel();
    }

    public void AddChooseEquipUid(string uid)
    {
        if (GameManager.Instance.equipChooseUid.Count > 0)
        {
            equipChooseUid = GameManager.Instance.equipChooseUid;
        }
        else
        {
            equipChooseUid = new List<string>();
        }

        PackageLocalItem packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(uid);
        PackageTableItem packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

        if(packageTableItem.type != GameConst.PackageTypeHPFood)
        {
            return;
        }

        if (equipChooseUid.Count >= UIEquipTools.childCount && !equipChooseUid.Contains(null))
        {
            return;
        }

        if (!equipChooseUid.Contains(uid))
        {
            if(equipChooseUid.Contains(null))
            {
                for (int i = 0; i < equipChooseUid.Count; i++)
                {
                    if (equipChooseUid[i] == null)
                    {
                        equipChooseUid[i] = uid;
                        break;
                    }
                }
            }
            else
            {
                equipChooseUid.Add(uid);
            }

            GameManager.Instance.equipChooseUid = equipChooseUid;
            //GameManager.Instance.SaveEquipItem();
        }

        RefreshToolPanel();
        RefreshEquipPanel();
    }

    private void RefreshDeletePanel()
    {
        RectTransform scrollContent = UIScrollView.GetComponent<ScrollRect>().content;
        foreach(Transform cell in scrollContent)
        {
            PackageCell packageCell = cell.GetComponent<PackageCell>();
            packageCell.RefreshDeleteState();
        }
    }

    private void RefreshEquipPanel()
    {
        RectTransform scrollContent = UIScrollView.GetComponent<ScrollRect>().content;
        foreach (Transform cell in scrollContent)
        {
            PackageCell packageCell = cell.GetComponent<PackageCell>();
            packageCell.RefreshEquipState();
        }
    }

    private void RefreshToolPanel()
    {
        List<Transform> equipCellList = UIEquipTools.GetComponent<ToolPanel>().toolList;
        for (int i = 0; i < equipCellList.Count; i++)
        {
            ToolCell toolCell = equipCellList[i].GetComponent<ToolCell>();

            if(i < equipChooseUid.Count)
            {
                toolCell.Refresh(this, equipChooseUid[i]);
            }
            else
            {
                toolCell.StartRefresh();
            }
        }
    }

    private void RefreshDescription()
    {
        PackageLocalItem packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(_chooseUid);
        UIDetailPanel.GetComponent<PackageDetail>().Refresh(packageLocalItem, this);
    }

    private void OnDeleteConfirm()
    {
        print("<<<<< 确认删除被点击");

        if(deleteChooseUid == null)
        {
            return;
        }
        if(deleteChooseUid.Count == 0)
        {
            return;
        }

        GameManager.Instance.DeletePackageItems(deleteChooseUid);

        InitScrollView(PreMode);
    }

    private void OnDeleteBack()
    {
        print("<<<<< 删除返回被点击");

        CurrentMode = PreMode;
        UIMenuWeapon.GetComponent<Button>().interactable = true;
        UIMenuFood.GetComponent<Button>().interactable = true;
        UILeftTopBtn.GetComponent<Button>().interactable = true;
        UIRightTopBtn.GetComponent<Button>().interactable = true;
        UIDeletePanel.gameObject.SetActive(false);
        deleteChooseUid = new List<string>();
        RefreshDeletePanel();
    }

    private void OnClickClose()
    {
        print("<<<<< 关闭被点击");

        GameManager.Instance.currentPanelType = PanelType.gamePanel;

        UIManager.Instance.OpenPanel(UIConst.MainPanel);
        ClosePanel();
    }

    private void OnClickDelete()
    {
        print("<<<<< 删除被点击");

        PreMode = CurrentMode;
        CurrentMode = PackageMode.delete;

        UIMenuWeapon.GetComponent<Button>().interactable = false;
        UIMenuFood.GetComponent<Button>().interactable = false;
        UILeftTopBtn.GetComponent<Button>().interactable = false;
        UIRightTopBtn.GetComponent<Button>().interactable = false;
        UIDeletePanel.gameObject.SetActive(true);
    }

    private void OnClickRight()
    {
        print("<<<<< 向右被点击");

        if((int)CurrentMode>= 2)
        {
            return;
        }

        CurrentMode++;

        InitScrollView(CurrentMode);
        UpdateScrollView(CurrentMode);
    }

    private void OnClickLeft()
    {
        print("<<<<< 向左被点击");

        if((int)CurrentMode <= 1)
        {
            return;
        }

        CurrentMode--;

        InitScrollView(CurrentMode);
        UpdateScrollView(CurrentMode);
    }

    private void OnClickFood()
    {
        print("<<<<< 食物被点击");

        if (CurrentMode == PackageMode.food)
        {
            return;
        }

        CurrentMode = PackageMode.food;

        InitScrollView(CurrentMode);
        UpdateScrollView(CurrentMode);
    }

    private void OnClickWeapon()
    {
        print("<<<<< 武器被点击");

        if(CurrentMode == PackageMode.weapon)
        {
            return;
        }

        CurrentMode = PackageMode.weapon;

        InitScrollView(CurrentMode);
        UpdateScrollView(CurrentMode);
    }

    private void OnEquipBack()
    {
        print("<<<<< 装备返回被点击");

        CurrentMode = PreMode;
        UIEquipPanel.gameObject.SetActive(false);
        UIMenuWeapon.GetComponent<Button>().interactable = true;
        UIMenuFood.GetComponent<Button>().interactable = true;
        UILeftTopBtn.GetComponent<Button>().interactable = true;
        UIRightTopBtn.GetComponent<Button>().interactable = true;
        RefreshEquipPanel();
    }

    private void OnClickEquip()
    {
        print("<<<<< 装备被点击");

        PreMode = CurrentMode;
        CurrentMode = PackageMode.equip;
        UIMenuWeapon.GetComponent<Button>().interactable = false;
        UIMenuFood.GetComponent<Button>().interactable = false;
        UILeftTopBtn.GetComponent<Button>().interactable = false;
        UIRightTopBtn.GetComponent<Button>().interactable = false;
        UIEquipPanel.gameObject.SetActive(true);

        RefreshToolPanel();
    }

    protected override void AddInputActionsCallbacks()
    {
        GameManager.Instance.player.GetPlayerInput().playerActions.Package.started += OnPackageStarted;
    }

    protected override void RemoveInputActionCallbacks()
    {
        GameManager.Instance.player.GetPlayerInput().playerActions.Package.started -= OnPackageStarted;
    }

    private void OnPackageStarted(InputAction.CallbackContext context)
    {
        UIManager.Instance.OpenPanel(UIConst.MainPanel);
        ClosePanel();
    }
}
