using UnityEngine;

namespace ItemActions
{
    public class RestoreMana : ItemActionInteract
    {
        public int amount;
        public override ItemAction Construct()
        => new RestoreMana();
        public override string GetNameForContainer()
            => "Restore Mana";
        public override string GetDescription()
        => "- Restores " + amount + " mana";
        public override void ConfigureByContainer(ItemActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override void Interact()
        {
            PlayerStats.Instance.mana += amount;
        }
    }
}