using UnityEngine;
using UnityEngine.UI;

public class RemunerationCell : MonoBehaviour
{
    private Transform UIIcon;
    private Transform UITextNum;

    private PackageTableItem packageTableItem;

    private void Awake()
    {
        UIIcon = transform.Find("Icon");
        UITextNum = transform.Find("TextNum");
    }

    public void RefreshUI(QuestDetails currentQuestData)
    {
        packageTableItem = GameManager.Instance.GetPackageTableItemById(currentQuestData.remunerationIndex);
        Texture2D t = (Texture2D)Resources.Load(packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp; 

        UITextNum.GetComponent<Text>().text = "x" + currentQuestData.remunerationCount;
    }
}
