namespace StatusActions
{
    public class AddLifeSteal : StatusActionApply
    {
        public float amount;
        public override string GetNameForContainer() => "Add Life Steal";
        public override StatusAction Construct() => new AddLifeSteal();
        public override void ConfigureByContainer(StatusActionContainer c) => amount = c.arguments[0];
        public override string GetDescription() => $"+{amount}% life steal";
        public override void Apply() => PlayerStats.Instance.lifeSteal += amount; 
        public override void Cancel() => PlayerStats.Instance.lifeSteal -= amount;
    }
}