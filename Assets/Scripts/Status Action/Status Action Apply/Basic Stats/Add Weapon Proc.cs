namespace StatusActions
{
    public class AddWeaponProc : StatusActionApply
    {
        public string effectId;
        public string display;
        public float chance;
        WeaponProc instance;

        public override string GetNameForContainer() => "Add Weapon Proc";
        public override StatusAction Construct() => new AddWeaponProc();

        public override void ConfigureByContainer(StatusActionContainer c)
        {
            effectId = c.texts[0];
            chance = c.arguments[0];
            display = c.texts.Length > 1 ? c.texts[1] : effectId;
        }

        public override string GetDescription() => $"{chance}%: {display} on hit";

        public override void Apply()
        {
            instance = new WeaponProc { effectId = effectId, chance = chance };
            PlayerStats.Instance.weaponProcs.Add(instance);
        }

        public override void Cancel()
        {
            if (instance != null) PlayerStats.Instance.weaponProcs.Remove(instance);
            instance = null;
        }
    }
}