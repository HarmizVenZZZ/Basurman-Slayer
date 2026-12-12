using UnityEngine;

namespace SkillActions
{
    public class Rage : SkillAction
    {
        public override SkillAction Construct()
        => new Rage();
        int statusEffectId;
        public override void Configure()
        {
            statusEffectId = (int)argsFloat[0];
        }
        public override void Action()
        {
            Debug.Log("status effect id: "+statusEffectId);
            PlayerController.Instance.stats.effects.Add(statusEffectId);
        }
        public Rage()
        {
            name = "Rage";
        }
    }
}