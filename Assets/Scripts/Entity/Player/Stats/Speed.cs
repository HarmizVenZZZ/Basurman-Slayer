using System;
using UnityEngine;
/*
    Формулы и значения:
    - Min:  2f
    - Max:  8f
    - Formula: 2f + (speed / 100f) * 6f
1.7 better 2 for start
 */
[Serializable]
public class PlayerStatSpeed : PlayerStat
{
    public const float ANIMATION_PROP = 2.2f;
    public static float fMultiplier = 3f;
    public static float fDivide = 100f;
    public override void OnChange()
    {
        if (PlayerStats.Instance)
        PlayerStats.Instance.moveSpeed.amount = GetMoveSpeed();
    }
    public float GetMoveSpeed()
        => 2f + (current / fDivide) * fMultiplier;
    public override Color GetColor()
    => Color.green;
    public override string GetName()
    => Utils.GetColoredString("Speed", GetColor());
    public override string GetEffectName()
    => "Move Speed: ";
    public override string GetDescription()
    => "Formula: 2 + "+ Utils.GetColoredString( "SPD", GetColor())+" * "+(fMultiplier / fDivide);
    public override string GetResult()
    => PlayerStats.Instance.moveSpeed.Result + " meters / second";
}
