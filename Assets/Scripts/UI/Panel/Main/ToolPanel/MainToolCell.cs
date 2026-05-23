using UnityEngine;
using UnityEngine.UI;

public class MainToolCell : MonoBehaviour
{
    [SerializeField] private int toolIndex;

    private Transform UITextIndex;
    private Transform UIIcon;
    private Transform UITextNum;

    private MainPanel uiParent;
    private string uid;
    private PackageLocalItem packageLocalItem;
    private PackageTableItem packageTableItem;

    public string Uid => uid;

    private void Awake()
    {
        InitUI();
    }

    private void InitUI()
    {
        UITextIndex = transform.Find("TextIndex");
        UIIcon = transform.Find("Icon");
        UITextNum = transform.Find("Icon/TextNum");

        UIIcon.gameObject.SetActive(false);
    }

    public void Refresh(MainPanel uiParent, string uid)
    {
        this.uiParent = uiParent;
        this.uid = uid;

        if (!uiParent.equipChooseUid.Contains(uid) || uiParent.equipChooseUid[toolIndex] == null)
        {
            StartRefresh();
            return;
        }

        packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(uid);
        packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

        if(packageLocalItem.num <= 0)
        {
            GameManager.Instance.DeletePackageItem(uid);
            GameManager.Instance.equipChooseUid[toolIndex] = null;
            //GameManager.Instance.SaveEquipItem();
            StartRefresh();
            return;
        }

        UIIcon.gameObject.SetActive(true);

        UITextNum.GetComponent<Text>().text = packageLocalItem.num.ToString();

        RefreshImage();
    }

    public void StartRefresh()
    {
        UIIcon.gameObject.SetActive(false);
    }

    private void RefreshImage()
    {
        Texture2D t = (Texture2D)Resources.Load(packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;
    }
}
