using System;
using UnityEngine;
//  debuff  = 0.5f
//  normal  = 1
//  buff    = 1.25
[Serializable]
public class PlayerStatAttack : PlayerStat
{
    public const float MULTI_START = 1f;
    public const float MULTI_MAX = 5f;
    public static float MULTI_ADD => MULTI_MAX - MULTI_START;
    public const float STAT_MAX = 100;
    public float attackMultiplier;
    public override void OnChange()
    {
        attackMultiplier = GetMultiplier();
    }
    public float GetMultiplier()
    {
        return MULTI_START + (current / STAT_MAX) * MULTI_ADD;
    }
    public override Color GetColor()
    => Color.purple;
    public override string GetName()
    => Utils.GetColoredString("Attack", GetColor());
    public override string GetEffectName()
    => "Multiplier: ";
    public override string GetDescription()
    => "Formula: "+MULTI_START+" + "+Utils.GetColoredString("ATT", GetColor())+" * " + (MULTI_ADD/ STAT_MAX);
    public override string GetResult()
    => attackMultiplier.ToString();
}
