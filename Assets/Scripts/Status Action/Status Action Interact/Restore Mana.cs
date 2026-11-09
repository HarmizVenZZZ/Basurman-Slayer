using UnityEngine;

namespace StatusActions
{
    public class RestoreMana : StatusActionInteract
    {
        public float amount;
        public override StatusAction Construct()
        => new RestoreMana();
        public override string GetNameForContainer()
            => "Restore Mana";
        public override string GetDescription()
        => "- Restores " + amount + " mana";
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override void Interact()
        {
            PlayerStats.Instance.mana += amount;
        }
    }
}