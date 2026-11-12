using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipStatusEffect : TooltipBase
    {
        public TextMeshProUGUI textName;
        public TextMeshProUGUI textDescription;
        [System.NonSerialized] public StatusEffect target;
        public void UpdateText()
        {
            textName.text = target.data.name;
            textDescription.text = target.data.description;
        }
        public void SetStatusEffect(StatusEffect effect)
        {
            target = effect;
            UpdateText();
        }
    }
}