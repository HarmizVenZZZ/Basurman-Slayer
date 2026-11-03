using UnityEngine;

namespace ItemActions
{
    public class AddStatSpeed : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Speed";
        public override ItemAction Construct()
            => new AddStatSpeed();
        public override string GetDescription()
        => "+ " + amount + " Speed";
        public override void PutOn()
        {
            PlayerStats.Instance.statSpeed.current += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.statSpeed.current -= amount;
        }
    }
}