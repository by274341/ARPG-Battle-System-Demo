using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class DialogManager : SinglemonoBase<DialogManager>
{
    [SerializeField] private DialogDataSO dialogDataSO;
    private DialogData dialogData;
    private Action<LocalDialogData> _currentDialogEvent;
    public event Action<LocalDialogData> currentDialogEvent
    {
        add => _currentDialogEvent += value;   // 订阅时添加
        remove => _currentDialogEvent -= value; // 取消订阅时移除
    }
    private Dictionary<string, LocalDialogData> dialogDictionary = new Dictionary<string, LocalDialogData>();
    private string[] dialogRows;

    private DialogPanel dialogPanel;
    private int currentDialogIndex;
    private int optionCount;

    private LocalQuestData currentQuest;
    private LocalDialogData currentDialog;

    [SerializeField] TextAsset testText;

    protected override void Awake()
    {
        base.Awake();

        InitDialogDict();
    }

    private void Start()
    {
        AddEvent();

        ReadText("测试对话");
    }

    /// <summary>
    /// 初始化对话字典
    /// </summary>
    private void InitDialogDict()
    {
        dialogData = DataManager.LoadData<DialogData>("DialogData");

        dialogDictionary.Clear();

        if (dialogData.dialogDataList != null)
        {
            foreach (var dialog in dialogData.dialogDataList)
            {
                //如果字典中没有该对话，则添加该对话
                if (!dialogDictionary.ContainsKey(dialog.dialogDataInfo.dialogName))
                {
                    dialogDictionary.Add(dialog.dialogDataInfo.dialogName, dialog);
                }
            }
        }
        else
        {
            dialogData = new();
            dialogData.dialogDataList = new();
        }
        /*
        //检查json保存文本是否正确，如果错误则重新生成所有对话
        foreach (var dialog in dialogData.dialogDataList)
        {
            if (string.IsNullOrWhiteSpace(dialog.dialogDataInfo.textAsset.text))
            {
                testText = null;
                break;
            }
            else
            {
                testText = dialog.dialogDataInfo.textAsset;
            }
        }

        if (testText == null)
        {
            foreach (var dialogInfo in dialogDataSO.dialogDataList)
            {
                if (dialogDictionary.TryGetValue(dialogInfo.dialogName, out LocalDialogData localDialog))
                {
                    localDialog.dialogDataInfo = dialogInfo;
                }
            }
        }
        */
        foreach (var dialogInfo in dialogDataSO.dialogDataList)
        {
            if (dialogDictionary.TryGetValue(dialogInfo.dialogName, out LocalDialogData localDialog))
            {
                localDialog.dialogDataInfo = dialogInfo;
            }
        }
        bool isDataUpdate = false;
        foreach(var dialogInfo in dialogDataSO.dialogDataList)
        {
            if(!dialogDictionary.ContainsKey(dialogInfo.dialogName))
            {
                LocalDialogData newLocalDialogData = new LocalDialogData()
                {
                    dialogDataInfo = dialogInfo,
                    isDialogEnd = false,
                    currentDialogIndex = 0,
                };

                dialogData.dialogDataList.Add(newLocalDialogData);
                dialogDictionary.Add(dialogInfo.dialogName, newLocalDialogData);

                isDataUpdate = true;
            }
        }

        if(isDataUpdate)
        {
            DataManager.SaveData<DialogData>(dialogData, "DialogData");
        }
    }

    public LocalDialogData GetDialogFromDict(string _dialogName)
    {
        if(dialogDictionary.TryGetValue(_dialogName, out LocalDialogData dialog))
        {
            return dialog;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// 获取当前的对话面板
    /// </summary>
    /// <param name="_dialogPanel"></param>
    public void GetDialogPanel(DialogPanel _dialogPanel)
    {
        dialogPanel = _dialogPanel;
    }

    /// <summary>
    /// 读取指定名称的对话文本
    /// </summary>
    /// <param name="dialogName"></param>
    public void ReadText(string dialogName)
    {
        InitDialogDict();

        if (dialogDictionary.TryGetValue(dialogName, out LocalDialogData _dialogData))
        {
            TextAsset textAsset = _dialogData.dialogDataInfo.textAsset;
            dialogRows = textAsset.text.Split('\n');
            currentDialog = _dialogData;
            currentDialogIndex = 0;
            optionCount = 0;
        }
        else
        {
            Debug.LogError($"Dialog with name {dialogName} not found.");
        }
    }

    public void OnOptionClick(int _id)
    {
        if (currentDialog == null) return;

        currentDialog.currentDialogIndex = _id;
        ShowDialogRow();
    }    

    /// <summary>
    /// 展示当前对话行，并根据对话类型进行处理，最后更新到对话面板
    /// </summary>
    public void ShowDialogRow()
    {
        if(dialogRows == null || currentDialog.currentDialogIndex >= dialogRows.Length)
        {
            //Debug.Log("No more dialog rows to show.");
            UIManager.Instance.OpenPanel(UIConst.MainPanel);
            dialogPanel.ClosePanel();
            return;
        }

        if(dialogPanel == null)
        {
            //Debug.LogError("DialogPanel is not assigned.");
            UIManager.Instance.OpenPanel(UIConst.MainPanel);
            //dialogPanel.ClosePanel();
            return;
        }
        currentQuest = QuestManager.Instance.GetQuestByID(currentDialog.dialogDataInfo.startQuestID);
        currentDialogIndex = currentDialog.currentDialogIndex;
        Debug.Log(currentDialogIndex);

        for (int i = currentDialogIndex; i < dialogRows.Length; i ++)
        {
            string[] row = dialogRows[i].Split(',');

            switch (row[0])
            {
                case "#":
                    if (int.Parse(row[1]) == currentDialogIndex)
                    {
                        dialogPanel.RefreshUI(row[3], row[2]);
                        currentDialog.currentDialogIndex = int.Parse(row[4]);
                        return;
                    }
                    break;
                case "&":
                    if (int.Parse(row[1]) == currentDialogIndex)
                    {
                        CreateOption(i);

                        return;
                    }
                    break;
                case "$":
                    if (int.Parse(row[1]) == currentDialogIndex)
                    {
                        if(currentQuest != null && !currentQuest.questCompleted)
                        {
                            dialogPanel.RefreshUI(row[3], row[2]);
                            currentDialog.currentDialogIndex = int.Parse(row[4]);

                            return;
                        }

                        currentDialog.currentDialogIndex = int.Parse(row[4]);
                    }
                    break;
                case "END":
                    if (int.Parse(row[1]) == currentDialogIndex)
                    {
                        if (row[5] != "N")
                        {
                            _currentDialogEvent?.Invoke(currentDialog);
                            currentQuest = QuestManager.Instance.GetQuestByID(currentDialog.dialogDataInfo.startQuestID);

                            if(currentQuest == null)
                            {
                                Debug.Log("currentQuest is null");
                                currentQuest = QuestManager.Instance.GetQuestByID(currentDialog.dialogDataInfo.startQuestID);
                                return;
                            }

                            UpdateCurrentDialogIndex();
                        }
                        else
                        {
                            currentDialog.isDialogEnd = true;
                        }

                        DataManager.SaveData<DialogData>(dialogData, "DialogData");

                        dialogPanel.ClosePanel();
                        UIManager.Instance.OpenPanel(UIConst.MainPanel);

                        return;
                    }
                    break;
            }
        }
    }

    public void UpdateCurrentDialogIndex()
    {
        if (currentQuest == null) return;

        if (currentQuest.questCompleted)
        {
            currentDialog.currentDialogIndex = currentDialog.dialogDataInfo.dialogIndexForComplete;
        }
        else
        {
            currentDialog.currentDialogIndex = currentDialog.dialogDataInfo.dialogIndexForNoComplete;
        }
    }

    /// <summary>
    /// 通过递归创建选项
    /// </summary>
    /// <param name="_index"></param>
    private void CreateOption(int _index)
    {
        string[] row = dialogRows[_index].Split(',');
        if (row[0] == "&")
        {
            dialogPanel.RefreshOptions(optionCount, row[3], int.Parse(row[4]));
            optionCount++;
            CreateOption(_index + 1);
        }

        optionCount = 0;
    }

    private void AddEvent()
    {
        QuestManager.Instance.QuestEventForComplete += CompleteQuest;
    }

    private void CompleteQuest(LocalQuestData localQuest)
    {
        if (localQuest != null && localQuest.questCompleted)
        {
            currentDialog.currentDialogIndex = currentDialog.dialogDataInfo.dialogIndexForComplete;
        }
    }

    public void ClearCurrentDialogEvent()
    {
        _currentDialogEvent = null;
    }
}

