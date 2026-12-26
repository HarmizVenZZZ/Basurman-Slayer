using System.Collections.Generic;
using UnityEngine;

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
            PlayerStats.Instance.weaponProcs.Add(new WeaponProc
            {
                effectId = effectId,
                chance = chance
            }); 
            Debug.Log($"procs after TakeOff: {PlayerStats.Instance.weaponProcs.Count}");
        }
        public override void Cancel()
        {
            List<WeaponProc> list = PlayerStats.Instance.weaponProcs;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].effectId == effectId && Mathf.Approximately(list[i].chance, chance))
                {
                    list.RemoveAt(i);
                    return;
                }
            }
            Debug.Log($"procs after TakeOff: {PlayerStats.Instance.weaponProcs.Count}");
        }
    }
}