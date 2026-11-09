using UnityEngine;

namespace StatusActions
{
    public class AddStatVitality : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Vitality";
        public override StatusAction Construct()
            => new AddStatVitality();
        public override string GetDescription()
        => "+ " + amount + " Vitality";
        public override void Apply()
        {
            PlayerStats.Instance.statVitality.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statVitality.current -= amount;
        }
    }
}