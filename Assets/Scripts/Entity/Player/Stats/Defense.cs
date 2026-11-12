using System;
using UnityEngine;
[Serializable]
public class PlayerStatDefense : PlayerStat
{
    public override void OnChange()
    {
        if (PlayerStats.Instance)
        {
            PlayerStats.Instance.defense.amount = current;
        }
    }
    public override Color GetColor()
    => Color.darkGray;
    public override string GetName()
    => Utils.GetColoredString("Defense", GetColor());
    public override string GetEffectName()
    => " ";
    public override string GetDescription()
    => "Every point decreases damage by 1";
    public override string GetResult()
    => "";
}
