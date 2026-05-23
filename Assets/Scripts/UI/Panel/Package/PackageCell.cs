using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PackageCell : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Transform UIWeaponIcon;
    private Transform UIFoodIcon;
    private Transform UISelect;
    private Transform UIDelectSelect;
    private Transform UIEquipSelect;
    private Transform UILevel;
    private Transform UIStar;
    private Transform UINew;

    private Transform UISelectAnim;
    private Transform UIMouseOverAnim;

    private PackageLocalItem packageLocalItem;
    private PackageTableItem packageTableItem;
    private PackagePanel uiParent;

    public int index;

    private void Awake()
    {
        InitName();
    }

    private void Update()
    {
        if(uiParent != null && uiParent.ChooseUid != packageLocalItem.uid)
        {
            UISelect.gameObject.SetActive(false);
        }
    }

    private void InitName()
    {
        UIWeaponIcon = transform.Find("Top/WeaponIcon");
        UIFoodIcon = transform.Find("Top/FoodIcon");
        UISelect = transform.Find("Select");
        UIDelectSelect = transform.Find("DelectSelect");
        UIEquipSelect = transform.Find("EquipSelect");
        UILevel = transform.Find("Bottom/TextLevel");
        UIStar = transform.Find("Bottom/Stars");
        UINew = transform.Find("Top/New");

        UISelectAnim = transform.Find("SelectAnim");
        UIMouseOverAnim = transform.Find("MouseOverAnim");

        UIFoodIcon.gameObject.SetActive(false);
        UISelect.gameObject.SetActive(false);
        UIDelectSelect.gameObject.SetActive(false);
        UISelectAnim.gameObject.SetActive(false);
        UIMouseOverAnim.gameObject.SetActive(false);
    }

    public void Refresh(PackageLocalItem packageLocalItem,PackagePanel uiParent, Vector2 newPos)
    {
        this.uiParent = uiParent;
        this.packageLocalItem = packageLocalItem;
        packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

        RefreshPos(newPos);

        if(packageTableItem.type == GameConst.PackageTypeWeapon)
        {
            UILevel.GetComponent<Text>().text = "Lv." + this.packageLocalItem.level.ToString();
        }
        else
        {
            UILevel.GetComponent<Text>().text = "Num." + this.packageLocalItem.num.ToString();
        }
        UINew.gameObject.SetActive(this.packageLocalItem.isNew);

        RefreshImage();

        RefreshStars();
    }

    private void RefreshPos(Vector2 position)
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = position;

        index = packageLocalItem.index;
    }

    public void RefreshImage()
    {
        Texture2D t = (Texture2D)Resources.Load(packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));

        switch(packageTableItem.type)
        {
            case GameConst.PackageTypeWeapon:
                UIWeaponIcon.GetComponent<Image>().sprite = temp;
                UIWeaponIcon.gameObject.SetActive(true);
                UIFoodIcon.gameObject.SetActive(false);
                break;
            case GameConst.PackageTypeHPFood:
                UIFoodIcon.GetComponent<Image>().sprite = temp;
                UIWeaponIcon.gameObject.SetActive(false);
                UIFoodIcon.gameObject.SetActive(true);
                break;
        }
    }

    public void RefreshStars()
    {
        for(int i = 0; i < UIStar.childCount;i ++)
        {
            Transform star = UIStar.GetChild(i);
            if(packageTableItem.star > i)
            {
                star.gameObject.SetActive(true);
            }
            else
            {
                star.gameObject.SetActive(false);
            }
        }
    }

    public void RefreshDeleteState()
    {
        if(uiParent.deleteChooseUid.Contains(packageLocalItem.uid))
        {
            UIDelectSelect.gameObject.SetActive(true);
        }
        else
        {
            UIDelectSelect.gameObject.SetActive(false);
        }
    }

    public void RefreshEquipState()
    {
        if (packageLocalItem == null) return;

        if(uiParent.equipChooseUid.Contains(packageLocalItem.uid))
        {
            UIEquipSelect.gameObject.SetActive(true);
        }
        else
        {
            UIEquipSelect.gameObject.SetActive(false);
        }
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        print("<<<<鼠标被点击");

        if(uiParent.CurrentMode == PackageMode.delete)
        {
            uiParent.AddChooseDeleteUid(packageLocalItem.uid);
        }

        if(uiParent.CurrentMode == PackageMode.equip)
        {
            uiParent.AddChooseEquipUid(packageLocalItem.uid);
        }

        if(uiParent.ChooseUid == packageLocalItem.uid)
        {
            return;
        }

        uiParent.ChooseUid = packageLocalItem.uid;
        UISelect.gameObject.SetActive(true);
        UISelectAnim.gameObject.SetActive(true);
        UISelectAnim.GetComponent<Animator>().SetTrigger("In");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        print("<<<<鼠标进入");

        UIMouseOverAnim.gameObject.SetActive(true);
        UIMouseOverAnim.GetComponent<Animator>().SetTrigger("Enter");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        print("<<<<鼠标离开");

        UIMouseOverAnim.GetComponent<Animator>().SetTrigger("Exit");
    }
}
