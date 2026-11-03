using UnityEngine;

namespace ItemActions
{
    public class AddStatVitality : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Vitality";
        public override ItemAction Construct()
            => new AddStatVitality();
        public override string GetDescription()
        => "+ " + amount + " Vitality";
        public override void PutOn()
        {
            PlayerStats.Instance.statVitality.current += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.statVitality.current -= amount;
        }
    }
}