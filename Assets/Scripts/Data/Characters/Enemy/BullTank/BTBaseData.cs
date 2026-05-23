using System;
using UnityEngine;

[Serializable]
public class BTBaseData
{
    [Header("速度相关")]
    public float baseSpeed;
    public float runSpeed;
    [Header("重力相关")]
    public float gravity;
    public float groundGravity;
    [Header("旋转相关")]
    public float rotateSpeed;
    public float rootMotionWeight;
}
