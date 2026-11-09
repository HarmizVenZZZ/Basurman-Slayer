using UnityEngine;

namespace StatusActions
{
    public class AddStatDefense : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Defense";
        public override StatusAction Construct()
            => new AddStatDefense();
        public override string GetDescription()
        => "+ " + amount + " Defense";
        public override void Apply()
        {
            PlayerStats.Instance.statDefense.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statDefense.current -= amount;
        }
    }
}