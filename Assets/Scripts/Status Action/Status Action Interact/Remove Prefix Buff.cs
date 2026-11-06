using UnityEngine;

namespace StatusActions
{
    public class RemovePrefixBuff : StatusActionInteract
    {
        public string prefix;
        public override StatusAction Construct()
            => new RemovePrefixBuff();
        public override string GetNameForContainer()
            => "Remove Prefix Buff";
        public override string GetDescription()
        => "";
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            prefix = container.texts[0];
        }
        public override void Interact()
        {
            Debug.Log("Remove Altar Buffs");
            StatusEffectContainer effects = PlayerStats.Instance.effects;
            effects.RemoveByPrefix(prefix);
        }
    }
}