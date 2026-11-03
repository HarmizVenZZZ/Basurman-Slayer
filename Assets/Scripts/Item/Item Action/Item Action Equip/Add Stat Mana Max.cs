
namespace ItemActions
{
    public class AddStatManaMax : AddStat
    {
        public override string GetNameForContainer()
            => "Add Stat Mana Max";
        public override ItemAction Construct()
            => new AddStatManaMax();
        public override string GetDescription()
        => "+ " + amount + " Mana";
        public override void PutOn()
        {
            PlayerStats.Instance.manaMax += amount;
        }
        public override void TakeOff()
        {
            PlayerStats.Instance.manaMax -= amount;
        }
    }
}