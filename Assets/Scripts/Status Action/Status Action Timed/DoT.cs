using UnityEngine;

namespace StatusActions
{
    public class DoT : StatusActionTimed
    {
        public float damage;
        //
        public override void DoTickAction()
        {
            EntityStats stats = host.host.host;
            if (stats)
            {
                stats.DealDamage(damage);
            }
        }
        //
        public override string GetNameForContainer()
            => "DoT";
        public override StatusAction Construct()
            => new DoT();
        public override string GetDescription()
        => "";
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            timeTick = container.arguments[0];
            damage = container.arguments[1];
            Debug.Log("time: "+timeTick+"; damage: "+damage);
        }
    }
}