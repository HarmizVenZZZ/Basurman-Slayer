using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipWeapon : TooltipItem
    {
        public TextMeshProUGUI textDamage;
        public TextMeshProUGUI textRateOfFire;
        public TextMeshProUGUI textRange;
        public TextMeshProUGUI textOnEquip; // buffs from item
        public TextMeshProUGUI textEquip;
        public override void SetItemData(ItemData data)
        {
            base.SetItemData(data);
            ItemDataWeapon itemDataWeapon = data as ItemDataWeapon;
            textDamage.text = "Damage: " 
                + Utils.GetColoredString(
                    itemDataWeapon.damageMin + " - " + itemDataWeapon.damageMax, 
                    Color.white);
            textRateOfFire.text = "Rate of fire: " 
                + Utils.GetColoredString(
                    itemDataWeapon.rateOfFire.ToString(), 
                    Color.white);
            textRange.text = "Range: "
                + Utils.GetColoredString(
                    itemDataWeapon.range.ToString(), 
                    Color.white);
            // Equip Text
            textOnEquip.text = "";
            if (itemDataWeapon.actionsEquip.Length > 0)
            {
                textEquip.enabled = true;
                textEquip.rectTransform.sizeDelta = Utils.ChangeY(
                    textEquip.rectTransform.sizeDelta,
                    textEquipHeight
                    );
                foreach (StatusActionApply action in itemDataWeapon.actionsEquip)
                {
                    textOnEquip.text += action.GetDescription() + "\n";
                }
                // Size
                textOnEquip.rectTransform.sizeDelta = new Vector2(
                    textOnEquip.rectTransform.sizeDelta.x,
                    textOnEquip.preferredHeight);
            }
            else
            {
                textEquip.enabled = false;
                textEquip.rectTransform.sizeDelta = Utils.ChangeY(
                    textEquip.rectTransform.sizeDelta,
                    0
                    );
                textOnEquip.rectTransform.sizeDelta = new Vector2(
                    textOnEquip.rectTransform.sizeDelta.x,
                    0);
            }
            rectTransform.sizeDelta = Utils.ChangeY(
                rectTransform.sizeDelta,
                headerHeight
                + textDamage.rectTransform.sizeDelta.y
                + textRateOfFire.rectTransform.sizeDelta.y
                + textRange.rectTransform.sizeDelta.y
                + textEquip.rectTransform.sizeDelta.y
                + textOnEquip.rectTransform.sizeDelta.y
                + textDescription.rectTransform.sizeDelta.y
                + 35//space down
                );
        }
    }
}