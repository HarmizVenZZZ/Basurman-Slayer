namespace StatusActions
{
    public class AddDamagePercent : StatusActionApply
    {
        public float amount;
        public override string GetNameForContainer() => "Add Damage Percent";
        public override StatusAction Construct() => new AddDamagePercent();
        public override void ConfigureByContainer(StatusActionContainer c) => amount = c.arguments[0];
        public override string GetDescription() => $"+{amount}% Damage";
        public override void Apply() => PlayerStats.Instance.damageIncreased += amount;
        public override void Cancel() => PlayerStats.Instance.damageIncreased -= amount;
    }
}