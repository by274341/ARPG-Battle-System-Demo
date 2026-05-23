using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerBattleData
{
    [Header("Equip")]
    public float equipSpeedModifier;

    [Header("UnEquip")]
    public float unEquipSpeedModifier;

    [Header("Avoid")]
    public float avoidSpeedModifier;
    public bool isAvoid = false;
    public float staminaAvoidCost;
    public float perfectAvoidTimeScale;
    public float perfectAvoidDuration;

    [Header("Sword")]
    public float SwordIdleSpeedModifier;
    public float SwordRunSpeedModifier;
    public float SwordRunEndSpeedModifier;
    public List<HitData> SwordCombo;
    public HitData SwordAvoidAttack;
    public HitData SwordJumpAttack;
    public AudioClip[] SwordClip;
    public AudioClip finishSwordAttackClip;

    [Header("AttackDamage")]
    public float AttackNormalDamageModifier;

    [Header("Defense")]
    public float DefenseLoopSpeedModifier;
    public float DefenseHitSpeedMidifier;
    public float DefenseHitRotationSpeed;
    public bool canBeUpdateDefense = true;
}
