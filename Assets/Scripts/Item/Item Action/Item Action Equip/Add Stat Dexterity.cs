using UnityEngine;

namespace ItemActions
{
    public class AddStatDexterity : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Dexterity";
        public override ItemAction Construct()
            => new AddStatDexterity();
        public override string GetDescription()
        => "+ " + amount + " Dexterity";
        public override void PutOn()
        {
            PlayerStats.Instance.statDexterity.current += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.statDexterity.current -= amount;
        }
    }
}