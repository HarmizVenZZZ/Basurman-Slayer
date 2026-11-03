using TMPro;
using UnityEngine;

namespace UI
{
    public class TooltipXp : TooltipBase
    {
        public TextMeshProUGUI textAmount;
        public TextMeshProUGUI textRemaining;
        public void UpdateText()
        {
            if (PlayerStats.Instance.xp.levelIsMax)
            {
                textAmount.text = "MAX";
                textRemaining.text = "0";
            }
            else
            {
                textAmount.text = PlayerStats.Instance.xp.current + " / " + PlayerStats.Instance.xp.max;
                textRemaining.text = (PlayerStats.Instance.xp.max - PlayerStats.Instance.xp.current).ToString();
            }
        }
    }
}