using UnityEngine;

namespace StatusActions
{
    public class AddStatDexterity : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Dexterity";
        public override StatusAction Construct()
            => new AddStatDexterity();
        public override string GetDescription()
        => "+ " + amount + " Dexterity";
        public override void Apply()
        {
            PlayerStats.Instance.statDexterity.current += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.statDexterity.current -= amount;
        }
    }
}