using UnityEngine;

namespace SkillActions
{
    public class Shield : SkillAction
    {
        public override SkillAction Construct()
        => new Shield();
        int statusEffectId;
        public override void Configure()
        {
            statusEffectId = (int)argsFloat[0];
        }
        public override void Action()
        {
            PlayerController.Instance.stats.effects.Add(StatusEffect.Create(statusEffectId));
        }
        public Shield()
        {
            name = "Shield";
        }
    }
}