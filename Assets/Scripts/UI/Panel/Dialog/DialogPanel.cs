using UnityEngine;
using UnityEngine.UI;

public class DialogPanel : BasePanel
{
    private Transform UIDialogText;
    private Transform UIDialogName;
    private Transform UIOptions;
    private Transform UINextBtn;

    protected override void Awake()
    {
        base.Awake();

        InitUI();
    }

    private void Start()
    {
        DialogManager.Instance.GetDialogPanel(this);
        DialogManager.Instance.UpdateCurrentDialogIndex();
        DialogManager.Instance.ShowDialogRow();
        UINextBtn.GetComponent<Button>().onClick.AddListener(OnNextClick);
    }

    public override void OpenPanel(string name)
    {
        base.OpenPanel(name);

        DialogManager.Instance.UpdateCurrentDialogIndex();

        DialogManager.Instance.ShowDialogRow();
    }

    public override void ClosePanel()
    {
        base.ClosePanel();

        MouseController.Instance.LockMouse();
    }

    private void OnDisable()
    {
        MouseController.Instance.LockMouse();
    }

    private  void InitUI()
    {
        UIDialogText = transform.Find("Bottom/Text/DialogText");
        UIDialogName = transform.Find("Bottom/Name/NameText");
        UIOptions = transform.Find("Center/Options");
        UINextBtn = transform.Find("Bottom/Text");

        foreach (var btn in UIOptions.GetComponentsInChildren<Button>())
        {
            btn.gameObject.SetActive(false);
        }
    }

    public void RefreshUI(string _text, string _name)
    {
        UIDialogText.GetComponent<Text>().text = _text;
        UIDialogName.GetComponent<Text>().text = _name;
    }

    public void RefreshOptions(int optionCount, string _text, int nextIndex)
    {
        UINextBtn.GetComponent<Button>().interactable = false;

        if(optionCount < UIOptions.childCount)
        {
            UIOptions.GetChild(optionCount).gameObject.SetActive(true);
        }
        else
        {
            GameObject optionButton = UIOptions.GetChild(0).gameObject;
            Instantiate(optionButton, UIOptions);
        }

        UIOptions.GetChild(optionCount).GetComponentInChildren<Text>().text = _text;
        UIOptions.GetChild(optionCount).GetComponent<Button>().onClick.AddListener(() => OnOptionClick(nextIndex));
    }

    private void OnNextClick()
    {
        DialogManager.Instance.ShowDialogRow();
    }

    private void OnOptionClick(int _id)
    {
        UINextBtn.GetComponent<Button>().interactable = true;

        foreach (var btn in UIOptions.GetComponentsInChildren<Button>())
        {
            btn.gameObject.SetActive(false);
        }
        DialogManager.Instance.OnOptionClick(_id);
    }
}
