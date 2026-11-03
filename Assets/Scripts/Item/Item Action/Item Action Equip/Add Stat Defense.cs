using UnityEngine;

namespace ItemActions
{
    public class AddStatDefense : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Defense";
        public override ItemAction Construct()
            => new AddStatDefense();
        public override string GetDescription()
        => "+ " + amount + " Defense";
        public override void PutOn()
        {
            PlayerStats.Instance.defense += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.defense -= amount;
        }
    }
}