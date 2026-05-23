
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackConfig : SinglemonoBase<EnemyAttackConfig>
{
    public HitData CurrentAttack;

    public HitData NormalAttack;
    public HitData LightAttack;
    public HitData MidAttackForward;
    public HitData MidAttackBack;

    public List<HitData> Attack;
}
