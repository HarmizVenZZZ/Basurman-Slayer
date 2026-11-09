using UnityEngine;

namespace StatusActions
{
    public class AddStat : StatusActionApply
    {
        public float amount;
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override string GetDescription()
        => "+ " + amount + "Stat by "+ToString();
    }
}