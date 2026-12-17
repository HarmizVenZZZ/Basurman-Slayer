namespace StatusActions
{
    public class AddManaCostReduction : StatusActionApply
    {
        public float amount;
        public override string GetNameForContainer() => "Add Mana Cost Reduction";
        public override StatusAction Construct() => new AddManaCostReduction();
        public override void ConfigureByContainer(StatusActionContainer c) => amount = c.arguments[0];
        public override string GetDescription() => $"+{amount}% manacost reduction";
        public override void Apply() => PlayerStats.Instance.manaCostReduction += amount;
        public override void Cancel() => PlayerStats.Instance.manaCostReduction -= amount;
    }
}