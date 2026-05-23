using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToolCell : MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private int toolIndex;

    private Transform UITextIndex;
    private Transform UIIcon;
    private Transform UITextNum;

    private PackagePanel uiParent;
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

    public void Refresh(PackagePanel uiParent, string uid)
    {
        this.uiParent = uiParent;
        this.uid = uid;

        if (!uiParent.equipChooseUid.Contains(uid) || uid == null)
        {
            StartRefresh();
            return;
        }

        packageLocalItem = GameManager.Instance.GetPackageLocalItemByUId(uid);
        packageTableItem = GameManager.Instance.GetPackageTableItemById(packageLocalItem.id);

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

    public void OnPointerClick(PointerEventData eventData)
    {
        if (UIIcon.gameObject.activeSelf == false)
        {
            return;
        }

        uiParent.equipChooseUid[toolIndex] = null;
        Refresh(uiParent, uid);
    }
}
