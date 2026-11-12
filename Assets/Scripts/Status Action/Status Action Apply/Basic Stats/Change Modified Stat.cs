using UnityEngine;
// slow argument
// 0-100
// FLOAT slow = (100 - arg) / 100
namespace StatusActions
{
    public class ChangeModifiedStat : StatusActionApply
    {
        public const string STAT_DEFENSE = "Defense";
        public const string STAT_ATTACKS_PER_SECOND = "Attacks Per Second";
        public const string STAT_MOVE_SPEED = "Move Speed";
        public float modifier;
        public string key;
        public override string GetNameForContainer()
            => "Change Modified Stat";
        public override StatusAction Construct()
            => new ChangeModifiedStat();
        public override string GetDescription()
        => "";
        public override void Apply()
        {
            GetStat(key).modifier += modifier;
        }
        public override void Cancel()
        {
            GetStat(key).modifier -= modifier;
        }
        public EntityModifiedStat GetStat(string key)
        {
            if (host != null
                && host.host != null
                && host.host.host != null)
            {
                switch (key)
                {
                    case STAT_DEFENSE:
                        return host.host.host.defense;
                    case STAT_ATTACKS_PER_SECOND:
                        return host.host.host.attacksPerSecond;
                    case STAT_MOVE_SPEED:
                        return host.host.host.moveSpeed;
                }
            }
            return null;
        }
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            key = container.texts[0];
            modifier = container.arguments[0] / 100f;
        }
    }
}