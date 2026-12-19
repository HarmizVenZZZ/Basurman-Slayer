using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class TooltipController : MonoBehaviour
    {
        public static TooltipController inst;
        public List<TooltipBase> tooltips;
        public TooltipUsable tooltipUsable;
        public TooltipWeapon tooltipWeapon;
        public TooltipSkill tooltipSkill;
        public TooltipEquip tooltipEquip;
        public TooltipXp tooltipXp;
        public TooltipStat tooltipStat;
        public TooltipStatusEffect tooltipStatusEffect;
        public TooltipItem tooltipBaseItem;
        public float tooltipWidth = 420;
        private void Awake()
        {
            inst = this;
            tooltips = new List<TooltipBase>()
            {
                tooltipUsable,
                tooltipWeapon,
                tooltipEquip,
                tooltipSkill,
                tooltipXp,
                tooltipStat,
                tooltipBaseItem,
                tooltipStatusEffect
            };
            HideTooltips();
        }
        bool tooltipActive = false;
        private void Update()
        {
            if (tooltipActive)
            {
                float pointX = CursorController.inst.rectTransform.anchoredPosition.x + tooltipWidth;
                float canvasWidth = CanvasManager.inst.rectTransform.sizeDelta.x / 2f;
                if (pointX > canvasWidth)
                {
                    SetAnchorRight();
                }
                else
                {
                    SetAnchorLeft();
                }
            }
        }
        // Item Slot
        void OnItemSlotTrackedUpdate()
        {
            if (slotTracked.item == null)
            {
                HideTooltips();
            }
        }
        public ItemSlot slotTracked;
        public static void ShowTooltipItem(ItemSlot itemSlot)
        {
            Item item = itemSlot.item;
            HideTooltips();
            inst.slotTracked = itemSlot;
            itemSlot.onChange.AddListener(inst.OnItemSlotTrackedUpdate);
            if (item != null)
            {
                TooltipItem target = null;
                switch (item.data.itemType)
                {
                    case ItemType.Consumable:
                    case ItemType.Usable:
                        target = inst.tooltipUsable;
                        break;
                    case ItemType.Equip:
                        target = inst.tooltipEquip;
                        break;
                    case ItemType.Weapon:
                        target = inst.tooltipWeapon;
                        break;
                    case ItemType.Skill:
                        target = inst.tooltipSkill;
                        break;
                    case ItemType.Noone:
                        target = inst.tooltipBaseItem;
                        break;
                }
                target = inst.tooltipBaseItem;
                if (target != null)
                {
                    inst.tooltipActive = true;
                    target.Show();
                    target.SetItem(item);
                }
            }
        }
        // Xp
        public static void ShowTooltipXp()
        {
            HideTooltips();
            inst.tooltipXp.Show();
            inst.tooltipXp.UpdateText();
        }
        // Stat
        public static void ShowTooltipStat(PlayerStat stat)
        {
            HideTooltips();
            inst.tooltipStat.Show();
            inst.tooltipStat.SetStat(stat);
        }
        // Status Effect
        public static void ShowTooltipStatusEffect(StatusEffect effect)
        {
            HideTooltips();
            inst.tooltipStatusEffect.Show();
            inst.tooltipStatusEffect.SetStatusEffect(effect);
        }
        // Misc
        public static void HideTooltips()
        {
            if (inst.slotTracked != null)
            {
                inst.slotTracked.onChange.RemoveListener(inst.OnItemSlotTrackedUpdate);
                inst.slotTracked = null;
            }
            foreach (TooltipBase tooltip in inst.tooltips)
            {
                tooltip.Hide();
            }
            inst.tooltipActive = false;
        }
        // Anchor
        public void SetAnchorLeft()
        {
            foreach (TooltipBase tooltip in tooltips)
            {
                tooltip.rectTransform.pivot = new Vector2(0, 0);
                tooltip.rectTransform.anchoredPosition = Vector2.zero;
            }
        }
        public void SetAnchorRight()
        {
            foreach (TooltipBase tooltip in tooltips)
            {
                tooltip.rectTransform.pivot = new Vector2(1, 0);
                tooltip.rectTransform.anchoredPosition = Vector2.zero;
            }
        }
    }
}