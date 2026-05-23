using System;
using UnityEngine;

[Serializable]
public class EnemyBattleData
{
    [Header("AttackInfo")]
    public HitData NormalAttack;
    public HitData LightAttack;
    public HitData AfarAttack;
    public HitData MidAttackForward;
    public HitData MidAttackJumpBack;
    [Header("ConfrontationTime")]
    public float ConfrontationTimer;
    [Header("AttackRadius")]
    public float NormalAttackRadius;
    public float LightAttackRadius;
    public float AfarAttackRadius;
    [Header("OutRadius")]
    public float OutRadius;
    [Header("Prefabs")]
    public int swordIndex;
    public float swordSpawnRadius;
}
