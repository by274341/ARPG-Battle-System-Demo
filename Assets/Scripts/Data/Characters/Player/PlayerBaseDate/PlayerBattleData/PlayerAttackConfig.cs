
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackConfig : SinglemonoBase<PlayerAttackConfig>
{
    //public HitData CurrentAttack;

    //public List<HitData> SwordCombo;

    //public HitData SwordAvoidAttack;

    //public HitData SwordJumpAttack;

    //public List<HitData> AllSwordAttack;

    protected override void Awake()
    {
        base.Awake();

        Init();
    }

    private void Init()
    {
        //AllSwordAttack = new List<HitData>();

        //foreach(var item in SwordCombo)
        //{
        //    AllSwordAttack.Add(item);
        //}

        //AllSwordAttack.Add(SwordAvoidAttack);
        //AllSwordAttack.Add(SwordJumpAttack);
    }
}
