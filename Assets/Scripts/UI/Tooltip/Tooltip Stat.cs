using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipStat : TooltipBase
    {
        public TextMeshProUGUI textName;
        public TextMeshProUGUI textCurrentAmount;
        public TextMeshProUGUI textEffectName;
        public TextMeshProUGUI textResult;
        public TextMeshProUGUI textDescription;
        public PlayerStat stat;
        public void UpdateText()
        {
            textName.text = stat.GetName();
            textCurrentAmount.text = stat.current.ToString();
            textEffectName.text = stat.GetEffectName();
            textResult.text = stat.GetResult();
            textDescription.text = stat.GetDescription();
        }
        public void SetStat(PlayerStat stat)
        {
            this.stat = stat;
            UpdateText();
        }
    }
}