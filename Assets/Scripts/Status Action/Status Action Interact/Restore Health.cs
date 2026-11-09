using UnityEngine;

namespace StatusActions
{
    public class RestoreHealth : StatusActionInteract
    {
        public float amount;
        public override StatusAction Construct()
            => new RestoreHealth();
        public override string GetNameForContainer()
            => "Restore Health";
        public override string GetDescription()
        => "- Restores "+amount +" health";
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override void Interact()
        {
            PlayerStats.Instance.health += amount;
        }
    }
}