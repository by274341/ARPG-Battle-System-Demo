using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogData
{
    public List<LocalDialogData> dialogDataList;
}

[Serializable]
public class LocalDialogData
{
    public DialogDataInfo dialogDataInfo;
    public bool isDialogEnd;
    public int currentDialogIndex;
}
