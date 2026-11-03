using UnityEngine;

namespace ItemActions
{
    public class AddStatWisdom : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Wisdom";
        public override ItemAction Construct()
            => new AddStatWisdom();
        public override string GetDescription()
        => "+ " + amount + " Wisdom";
        public override void PutOn()
        {
            PlayerStats.Instance.statWisdom.current += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.statWisdom.current -= amount;
        }
    }
}