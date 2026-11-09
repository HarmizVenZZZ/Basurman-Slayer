using UnityEngine;
// slow argument
// 0-100
// FLOAT slow = (100 - arg) / 100
namespace StatusActions
{
    public class DoSlowMoveSpeed : StatusActionApply
    {
        public float slow;
        public override string GetNameForContainer()
            => "Do Slow Move Speed";
        public override StatusAction Construct()
            => new DoSlowMoveSpeed();
        public override string GetDescription()
        => "";
        public override void Apply()
        {
            EntityStats stats = host.host.host;
            stats.moveSpeed *= slow;
        }
        public override void Cancel()
        {
            EntityStats stats = host.host.host;
            stats.moveSpeed /= slow;
        }
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            slow = (100 - container.arguments[0]) / 100f;
        }
    }
}