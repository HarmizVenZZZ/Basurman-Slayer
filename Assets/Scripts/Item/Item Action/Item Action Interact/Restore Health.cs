using UnityEngine;

namespace ItemActions
{
    public class RestoreHealth : ItemActionInteract
    {
        public int amount;
        public override ItemAction Construct()
            => new RestoreHealth();
        public override string GetNameForContainer()
            => "Restore Health";
        public override string GetDescription()
        => "- Restores "+amount +" health";
        public override void ConfigureByContainer(ItemActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override void Interact()
        {
            PlayerStats.Instance.health += amount;
        }
    }
}