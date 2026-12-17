namespace StatusActions
{
    public class AddCooldownReduction : StatusActionApply
    {
        public float amount;
        public override string GetNameForContainer() => "Add Cooldown Reduction";
        public override StatusAction Construct() => new AddCooldownReduction();
        public override void ConfigureByContainer(StatusActionContainer c) => amount = c.arguments[0];
        public override string GetDescription() => $"+{amount}% cooldown reduction";
        public override void Apply() => PlayerStats.Instance.cooldownReduction += amount;
        public override void Cancel() => PlayerStats.Instance.cooldownReduction -= amount;
    }
}