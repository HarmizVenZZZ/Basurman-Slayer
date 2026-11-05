using UnityEngine;

namespace StatusActions
{
    public class AddStatSpeed : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Speed";
        public override StatusAction Construct()
            => new AddStatSpeed();
        public override string GetDescription()
        => "+ " + amount + " Speed";
        public override void Apply()
        {
            PlayerStats.Instance.statSpeed.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statSpeed.current -= amount;
        }
    }
}