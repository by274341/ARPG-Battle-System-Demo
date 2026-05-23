using System.Collections.Generic;
using UnityEngine;

public class MainToolPanel : MonoBehaviour
{
    public List<Transform> toolList;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            toolList.Add(transform.GetChild(i));
        }
    }
}
