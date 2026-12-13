using UnityEngine;

namespace SkillActions
{
    public class Rage : SkillAction
    {
        public override SkillAction Construct()
        => new Rage();
        string statusEffectId;
        public override void Configure()
        {
            statusEffectId = argsString[0];
        }
        public override void Action()
        {
            PlayerController.Instance.stats.effects.Add(statusEffectId);
        }
        public Rage()
        {
            name = "Rage";
        }
    }
}