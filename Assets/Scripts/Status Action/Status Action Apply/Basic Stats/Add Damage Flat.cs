namespace StatusActions
{
    public class AddDamageFlat : StatusActionApply
    {
        public int amount;
        public override string GetNameForContainer() => "Add Damage Flat";
        public override StatusAction Construct() => new AddDamageFlat();
        public override void ConfigureByContainer(StatusActionContainer c) => amount = (int)c.arguments[0];
        public override string GetDescription() => $"+{amount} Damage";
        public override void Apply()
        {
            PlayerStats.Instance.damageFlatMax += amount;
            PlayerStats.Instance.damageFlatMin += amount;
        }
        public override void Cancel()
        {
            PlayerStats.Instance.damageFlatMax -= amount;
            PlayerStats.Instance.damageFlatMin -= amount;
        }
    }
}