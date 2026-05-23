using System.Collections.Generic;
using UnityEngine;

public class ToolPanel : MonoBehaviour
{
    public List<Transform> toolList;

    private void Awake()
    {
        InitUI();
    }

    private void InitUI()
    {
        for(int i = 0; i < this.transform.childCount; i ++)
        {
            toolList.Add(this.transform.GetChild(i));
        }
    }
}
