using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipUsable : TooltipItem
    {
        public TextMeshProUGUI textOnUsage;
        public TextMeshProUGUI textEffects;
        public override void SetItemData(ItemData data)
        {
            ItemDataUsable itemDataUsable = data as ItemDataUsable;
            base.SetItemData(data);
            // Usage Text
            textEffects.text = "";
            if (itemDataUsable.actionsInteract.Length > 0)
            {
                textOnUsage.enabled = true;
                textOnUsage.rectTransform.sizeDelta = Utils.ChangeY(
                    textOnUsage.rectTransform.sizeDelta,
                    textEquipHeight
                    );
                foreach (StatusActionInteract action in itemDataUsable.actionsInteract)
                {
                    textEffects.text += action.GetDescription() + "\n";
                }
                // Size
                textEffects.rectTransform.sizeDelta = new Vector2(
                    textEffects.rectTransform.sizeDelta.x,
                    textEffects.preferredHeight);
            }
            else
            {
                textOnUsage.enabled = false;
                textOnUsage.rectTransform.sizeDelta = Utils.ChangeY(
                    textOnUsage.rectTransform.sizeDelta,
                    0
                    );
                textEffects.rectTransform.sizeDelta = new Vector2(
                    textEffects.rectTransform.sizeDelta.x,
                    0);
            }
            // Size
            rectTransform.sizeDelta = Utils.ChangeY(
                rectTransform.sizeDelta,
                headerHeight
                + textEffects.rectTransform.sizeDelta.y
                + textOnUsage.rectTransform.sizeDelta.y
                + textDescription.rectTransform.sizeDelta.y
                + 25//space down
                );
        }
    }
}