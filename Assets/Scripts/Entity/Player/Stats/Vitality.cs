using System;
using UnityEngine;
/*
 */
[Serializable]
public class PlayerStatVitality : PlayerStat
{
    public const float START = 0.5f;
    public const float MAX = 5.5f;
    public static float ADD => MAX - START;
    public const float STAT_MAX = 100;
    public override void OnChange()
    {
        if (PlayerStats.Instance)
        {
            PlayerStats.Instance.healthRegen = GetHealthRegen();
        }
    }
    public float GetHealthRegen()
    {
        return START + current * ADD / STAT_MAX;
    }
    public override Color GetColor()
    => Color.violetRed;
    public override string GetName()
    => Utils.GetColoredString("Vitality", GetColor());
    public override string GetDescription()
    => "Formula: " + START + " + "+ Utils.GetColoredString("VIT" , GetColor())+" *" + (ADD / STAT_MAX);
    public override string GetEffectName()
    => "Health regen: ";
    public override string GetResult()
    => PlayerStats.Instance.healthRegen + " per second";
}
