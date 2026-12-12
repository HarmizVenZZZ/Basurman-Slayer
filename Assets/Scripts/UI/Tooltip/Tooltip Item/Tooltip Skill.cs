using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipSkill : TooltipItem
    {
        public TextMeshProUGUI textDamage;
        public TextMeshProUGUI textManaCost;
        public TextMeshProUGUI textCooldown;
        public TextMeshProUGUI textOnEquip; // buffs from item
        public TextMeshProUGUI textEquip;
        public override void SetItemData(ItemData data)
        {
            base.SetItemData(data);
            ItemDataSkill itemDataSkill = data as ItemDataSkill;
            Debug.Log("TODO: Action description");
            //textDamage.text = "Damage: "
            //    + Utils.GetColoredString(
            //        itemDataSkill.damage.ToString(),
            //        Color.white);
            textManaCost.text = "Mana Cost: "
                + Utils.GetColoredString(
                    itemDataSkill.manaCost.ToString(),
                    Color.white);
            textCooldown.text = "Cooldown: "
                + Utils.GetColoredString(
                    itemDataSkill.cooldown.ToString(),
                    Color.white);
            // Equip Text
            textOnEquip.text = "";
            if (itemDataSkill.actionsEquip.Length > 0)
            {
                textEquip.enabled = true;
                textEquip.rectTransform.sizeDelta = Utils.ChangeY(
                    textEquip.rectTransform.sizeDelta,
                    textEquipHeight
                    );
                foreach (StatusActionApply action in itemDataSkill.actionsEquip)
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
                + textManaCost.rectTransform.sizeDelta.y
                + textCooldown.rectTransform.sizeDelta.y
                + textEquip.rectTransform.sizeDelta.y
                + textOnEquip.rectTransform.sizeDelta.y
                + textDescription.rectTransform.sizeDelta.y
                + 35//space down
                );
        }
    }
}