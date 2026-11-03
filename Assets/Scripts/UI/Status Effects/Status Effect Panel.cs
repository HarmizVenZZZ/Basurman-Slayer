using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class StatusEffectPanel : MonoBehaviour
    {
        public static StatusEffectPanel inst;
        public List<StatusEffectIcon> icons;
        private void Start()
        {
            inst = this;
            AttachToContainer(PlayerStats.Instance.effects);
        }
        void TestShow()
        {
            for (int i = 0; i < icons.Count; i++)
            {
                int n = i + 2;
                if (n >= 10) n = 9;
                icons[i].SetTarget(StatusEffect.Create((StatusEffectID)n));
            }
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
            if (TooltipController.inst.tooltipStatusEffect.isVisible) TooltipController.HideTooltips();
            for (int i = 0; i < icons.Count; i++)
            {
                if (effects.Count > i)
                {
                    icons[i].SetTarget(effects.Get(i));
                }
                else
                {
                    icons[i].SetTarget(null);
                }
            }
        }
    }
}