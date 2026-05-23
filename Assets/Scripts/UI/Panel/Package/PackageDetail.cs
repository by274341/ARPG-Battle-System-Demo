using UnityEngine;
using UnityEngine.UI;

public class PackageDetail : MonoBehaviour
{
    private Transform UITextName;
    private Transform UIDescription;
    private Transform UIWeaponIcon;
    private Transform UIFoodIcon;
    private Transform UIStar;
    private Transform UISkillDescription;

    private PackageLocalItem packageLocalItem;
    private PackageTableItem packageTableItem;
    private PackagePanel uiParent;

    private void Awake()
    {
        InitName();
    }

    private void InitName()
    {
        UITextName = transform.Find("Top/TextName");
        UIDescription = transform.Find("Center/Description");
        UIWeaponIcon = transform.Find("Center/WeaponIcon");
        UIFoodIcon = transform.Find("Center/FoodIcon");
        UIStar = transform.Find("Center/Stars");
        UISkillDescription = transform.Find("Bottom/Description");

        UIFoodIcon.gameObject.SetActive(false);
    }

    public void Refresh(PackageLocalItem packageLocalItem , PackagePanel uiParent)
    {
        this.packageLocalItem = packageLocalItem;
        packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);
        this.uiParent = uiParent;

        UITextName.GetComponent<Text>().text = packageTableItem.name;
        UIDescription.GetComponent<Text>().text = packageTableItem.description;
        UISkillDescription.GetComponent<Text>().text = packageTableItem.skillDescription;
        RefreshImage();
        RefreshStar();
    }

    public void RefreshImage()
    {
        Texture2D t = (Texture2D)Resources.Load(packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));

        switch (packageTableItem.type)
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

    public void RefreshStar()
    {
        for(int i = 0; i < UIStar.childCount; i ++)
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
}
