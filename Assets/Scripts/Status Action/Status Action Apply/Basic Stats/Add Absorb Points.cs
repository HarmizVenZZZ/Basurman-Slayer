using UnityEngine;

namespace StatusActions
{
    public class AddAbsorbPoints : StatusActionApply
    {
        public override string GetNameForContainer()
        => "Add Absorb Points";
        public override StatusAction Construct()
        => new AddAbsorbPoints();
        public override string GetDescription() => $"+{amount} Absorb";
        float amount = 0;
        public override void Apply() => stats.AbsorbGrant(amount);
        public override void Cancel() => stats.AbsorbRevoke(amount); 
        public override void ConfigureByContainer(StatusActionContainer c) => amount = c.arguments[0];
    }
}