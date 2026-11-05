using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipEquip : TooltipItem
    {
        public TextMeshProUGUI textSlotDescription;
        public TextMeshProUGUI textOnEquip;
        public TextMeshProUGUI textEquip;
        public override void SetItemData(ItemData data)
        {
            base.SetItemData(data);
            ItemDataEquip itemDataEquip = data as ItemDataEquip;
            textSlotDescription.text = itemDataEquip.slotDescription;
            // Equip Text
            textOnEquip.text = "";
            if (itemDataEquip.actionsEquip.Length > 0)
            {
                textEquip.enabled = true;
                textEquip.rectTransform.sizeDelta = Utils.ChangeY(
                    textEquip.rectTransform.sizeDelta,
                    textEquipHeight
                    );
                foreach (StatusActionApply action in itemDataEquip.actionsEquip)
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
            // Size
            rectTransform.sizeDelta = Utils.ChangeY(
                rectTransform.sizeDelta,
                headerHeight
                + textEquip.rectTransform.sizeDelta.y
                + textOnEquip.rectTransform.sizeDelta.y
                + textDescription.rectTransform.sizeDelta.y
                + 25//space down
                );
        }
    }
}