using UnityEngine;

[System.Serializable]
public class PlayerBaseData
{
    [Header("BaseMathDate")]
    public float gravity;
    public float groundGravity;
    public float rotateSpeed;
    [Header("LayerMaskDate")]
    public LayerMask groundedLayerMask;

    public float test;

}
