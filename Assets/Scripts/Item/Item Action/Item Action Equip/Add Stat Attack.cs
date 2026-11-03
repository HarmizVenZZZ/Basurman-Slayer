using UnityEngine;

namespace ItemActions
{
    public class AddStatAttack : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Attack";
        public override ItemAction Construct()
            => new AddStatAttack();
        public override string GetDescription()
        => "+ " + amount + " Attack";
        public override void PutOn()
        {
            PlayerStats.Instance.statAttack.current += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.statAttack.current -= amount;
        }
    }
}