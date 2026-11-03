using TMPro;
using UnityEngine;


namespace UI
{
    public class TooltipItem : TooltipBase
    {
        public TextMeshProUGUI textName;
        public TextMeshProUGUI textTier;
        public TextMeshProUGUI textDescription;
        // parameteres of size
        public static float headerHeight = 30;
        public static float textEquipHeight = 25;
        public virtual void SetItemData(ItemData data)
        {
            textName.text = data.name;
            textTier.text = data.tier;
            textDescription.text = data.description;
            textDescription.rectTransform.sizeDelta = Utils.ChangeY(
                textDescription.rectTransform.sizeDelta,
                textDescription.preferredHeight);
        }

    }
}