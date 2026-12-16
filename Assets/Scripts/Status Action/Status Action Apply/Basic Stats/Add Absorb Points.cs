using UnityEngine;

namespace StatusActions
{
    public class AddAbsorbPoints : StatusActionApply
    {
        public override string GetNameForContainer()
        => "Add Absorb Points";
        public override StatusAction Construct()
        => new AddAbsorbPoints();
        public override string GetDescription()
        => "";
        float absorb = 0;
        public override void Apply()
        {
            stats.absorb += absorb;
        }
        public override void Cancel()
        {
            stats.absorbMax -= absorb;
        }
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            absorb = container.arguments[0];
        }
    }
}