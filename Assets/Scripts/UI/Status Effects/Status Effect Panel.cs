using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class StatusEffectPanel : MonoBehaviour
    {
        public static StatusEffectPanel inst;
        public List<StatusEffectIcon> icons;
        public Color colorBuff;
        public Color colorDebuff;
        private void Start()
        {
            inst = this;
            AttachToContainer(PlayerStats.Instance.effects);
        }
        StatusEffectContainer effects;
        public static void AttachToContainer(StatusEffectContainer container)
        {
            Clear();
            inst.effects = container;
            if (inst.effects != null)
            {
                inst.effects.onUpdate.AddListener(inst.OnEffectsUpdate);
            }
            inst.OnEffectsUpdate();
        }
        public static void Clear()
        {
            if (inst.effects != null)
            {
                inst.effects.onUpdate.RemoveListener(inst.OnEffectsUpdate);
                inst.effects = null;
            }
        }
        void OnEffectsUpdate()
        {
            // Clear old
            if (TooltipController.inst.tooltipStatusEffect.isVisible) TooltipController.HideTooltips();
            foreach (StatusEffectIcon icon in icons)
            {
                icon.SetTarget(null);
            }
            // Collect all
            List<StatusEffect> buffs = effects.CollectAllByType(StatusEffectType.Buff);
            List<StatusEffect> debuffs = effects.CollectAllByType(StatusEffectType.Debuff);
            // Buffs
            for (int i = 0; i < buffs.Count && i < icons.Count; i++)
            {
                icons[i].SetTarget(buffs[i]);
                icons[i].SetColor(colorBuff);
            }
            // Debuffs
            int n = 0;
            for (int i = icons.Count-1; i >= 0; i--)
            {
                if (n == debuffs.Count) break;
                icons[i].SetTarget(debuffs[n]);
                icons[i].SetColor(colorDebuff);
                n++;
            }
        }
    }
}