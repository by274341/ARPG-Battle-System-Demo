using System;
using UnityEngine;

[Serializable]
public class EnemyBaseData
{
    [Header("BaseMathDate")]
    public float gravity;
    public float groundGravity;
    public float rotateTimer;
    [Header("LayerMaskDate")]
    public LayerMask groundedLayerMask;
}
