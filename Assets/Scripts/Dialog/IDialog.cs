using System.Collections.Generic;
using UnityEngine;

public class IDialog : MonoBehaviour
{
    private LocalDialogData currentDialog;
    [SerializeField] private List<string> dialogNameList;

    public void GetCurrentDialog(int _index = 0)
    {
        if(_index < dialogNameList.Count)
        {
            LocalDialogData dialog = DialogManager.Instance.GetDialogFromDict(dialogNameList[_index]);
            if (dialog.isDialogEnd)
            {
                GetCurrentDialog(_index + 1);
            }
            else
            {
                currentDialog = dialog;
            }
        }
        else
        {
            currentDialog = null;
            Debug.Log("没有找到对应名字的对话");
        }
    }

    public void RunDialog()
    {
        if (currentDialog == null) return;

        DialogManager.Instance.ReadText(currentDialog.dialogDataInfo.dialogName);
        UIManager.Instance.ClosePanel(UIConst.MainPanel);
        UIManager.Instance.OpenPanel(UIConst.DialogPanel);
    }
}
