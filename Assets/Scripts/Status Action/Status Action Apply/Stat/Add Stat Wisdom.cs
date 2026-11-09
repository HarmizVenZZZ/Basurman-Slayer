using UnityEngine;

namespace StatusActions
{
    public class AddStatWisdom : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Wisdom";
        public override StatusAction Construct()
            => new AddStatWisdom();
        public override string GetDescription()
        => "+ " + amount + " Wisdom";
        public override void Apply()
        {
            PlayerStats.Instance.statWisdom.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statWisdom.current -= amount;
        }
    }
}