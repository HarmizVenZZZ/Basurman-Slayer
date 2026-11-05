using UnityEngine;

namespace StatusActions
{
    public class AddStatAttack : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Attack";
        public override StatusAction Construct()
            => new AddStatAttack();
        public override string GetDescription()
        => "+ " + amount + " Attack";
        public override void Apply()
        {
            PlayerStats.Instance.statAttack.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statAttack.current -= amount;
        }
    }
}