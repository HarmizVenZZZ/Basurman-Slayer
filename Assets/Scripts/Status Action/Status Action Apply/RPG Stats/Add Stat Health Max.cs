using UnityEngine;


namespace StatusActions
{
    public class AddStatHealthMax : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Health Max";
        public override StatusAction Construct()
            => new AddStatHealthMax();
        public override string GetDescription()
        => "+ " + amount + " Health";
        public override void Apply()
        {
            PlayerStats.Instance.healthMax += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.healthMax -= amount;
        }
    }
}