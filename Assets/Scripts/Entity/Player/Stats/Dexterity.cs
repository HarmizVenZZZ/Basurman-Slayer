using System;
using UnityEngine;
[Serializable]
public class PlayerStatDexterity : PlayerStat
{
    public const float ANIMATION_SECOND = 60f;
    public const float ANIMATION_TIME = 40f;
    public static float GetAnimationProp() => (ANIMATION_TIME / ANIMATION_SECOND);
    public const float ASPD_START = 0.6f;       // start = 0.5 attacks per second
    public const float ASPD_MAX = 6f;         // max = 6
    public static float ASPD_ADD => ASPD_MAX - ASPD_START;
    public const float STAT_MAX = 100;
    public override void OnChange()
    {
        if (PlayerStats.Instance)
        {
            PlayerStats.Instance.attacksPerSecond = GetAttacksPerSecond();
        }
        if (PlayerController.Instance
            && PlayerController.Instance.animator)
        {
            UpdateAnimatorValue();
        }
    }
    public void UpdateAnimatorValue()
    {
        PlayerController.Instance.animator.SetFloat("AttackSpeed", PlayerStats.Instance.attacksPerSecond * GetAnimationProp());
    }
    public float GetAttacksPerSecond()
    => ASPD_START + (ASPD_ADD / STAT_MAX) * current;
    public override Color GetColor()
    => Color.orange;
    public override string GetName()
    => Utils.GetColoredString("Dexterity", GetColor());
    public override string GetDescription()
    => "Formula: "+ASPD_START+" + "+ Utils.GetColoredString("DEX" , GetColor())+" * " + (ASPD_ADD / STAT_MAX);
    public override string GetEffectName()
    => "Attacks: ";
    public override string GetResult()
    => PlayerStats.Instance.attacksPerSecond + " per second";
}
