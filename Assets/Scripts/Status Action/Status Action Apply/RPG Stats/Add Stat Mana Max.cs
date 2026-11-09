
namespace StatusActions
{
    public class AddStatManaMax : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Mana Max";
        public override StatusAction Construct()
            => new AddStatManaMax();
        public override string GetDescription()
        => "+ " + amount + " Mana";
        public override void Apply()
        {
            PlayerStats.Instance.manaMax += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.manaMax -= amount;
        }
    }
}