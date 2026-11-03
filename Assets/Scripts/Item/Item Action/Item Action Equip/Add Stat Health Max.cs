using UnityEngine;


namespace ItemActions
{
    public class AddStatHealthMax : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Health Max";
        public override ItemAction Construct()
            => new AddStatHealthMax();
        public override string GetDescription()
        => "+ " + amount + " Health";
        public override void PutOn()
        {
            PlayerStats.Instance.healthMax += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.healthMax -= amount;
        }
    }
}