using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogData_SO", menuName = "Data/Dialog")]
public class DialogDataSO : ScriptableObject
{
    public List<DialogDataInfo> dialogDataList;
}

[Serializable]
public class DialogDataInfo
{
    public string dialogName;
    public TextAsset textAsset;
    public int dialogIndexForNoComplete;
    public int dialogIndexForComplete;
    
    public int startQuestID;
}