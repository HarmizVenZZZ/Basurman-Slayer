using UnityEngine;

namespace ItemActions
{
    public class AddStat : ItemActionEquip
    {
        public int amount;
        public override void ConfigureByContainer(ItemActionContainer container)
        {
            amount = container.arguments[0];
        }
        public override string GetDescription()
        => "+ " + amount + "Stat by "+ToString();
    }
}