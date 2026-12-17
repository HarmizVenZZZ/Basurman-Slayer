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
        public const string MODE_FLAT = "flat";
        public float value;
        public string key; 
        public bool isFlat;
        public override string GetNameForContainer()
            => "Change Modified Stat";
        public override StatusAction Construct()
            => new ChangeModifiedStat();
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            key = container.texts[0];
            isFlat = container.texts.Length > 1 && container.texts[1] == MODE_FLAT;
            value = isFlat ? container.texts.Length > 0 ? container.arguments[0] : 0f
                           : container.arguments[0] / 100f;
        }
        public override string GetDescription()
        => (value >= 0 ? "+" : "") + Mathf.RoundToInt(value * 100f) + "% " + key;
        public override void Apply()
        {
            EntityModifiedStat stat = GetStat(key);
            if (stat == null) return;
            if (isFlat) stat.flat += value;
            else stat.modifier += value;
        }
        public override void Cancel()
        {
            EntityModifiedStat stat = GetStat(key);
            if (stat == null) return;
            if (isFlat) stat.flat -= value;
            else stat.modifier -= value;
        }
        public EntityModifiedStat GetStat(string key)
        {
            EntityStats s = stats;
            if (s == null) return null;
            switch (key)
            {
                case STAT_DEFENSE:
                    return stats.defense;
                case STAT_ATTACKS_PER_SECOND:
                    return stats.attacksPerSecond;
                case STAT_MOVE_SPEED:
                    return stats.moveSpeed;
            }
            Debug.Log($"< Change Modified Stat >: неизвестный ключ [{key}]");
            return null;
        }
    }
}