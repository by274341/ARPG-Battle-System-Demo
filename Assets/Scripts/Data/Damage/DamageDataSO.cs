
using UnityEngine;

[CreateAssetMenu(fileName = "DamageData", menuName = "TakeDamage/DamageData", order = 0)]
public class DamageDataSO : ScriptableObject
{
    [Header("基础伤害配置")]
    [Tooltip("基础伤害值")]
    public float baseDamage = 10f;

    [Header("物理效果配置")]
    [Tooltip("击退力度（0表示无击退）")]
    public float knockbackForce = 5f;
    [Tooltip("击退高度(影响y轴方向，0表示无击退)")]
    public float knockbackHeight = 0f;

    [Header("伤害属性")]
    [Tooltip("是否无视无敌帧")]
    public bool ignoreInvincibility = false;

    [Header("范围伤害额外配置")]
    [Tooltip("范围伤害半径（0表示非范围伤害）")]
    public float aoeRadius = 0f;
    [Tooltip("伤害衰减（距离越远伤害越低）")]
    [Range(0f, 1f)] public float damageFalloff = 0.5f;

}
