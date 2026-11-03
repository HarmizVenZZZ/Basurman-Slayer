using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class XpBar : MonoBehaviour
    {
        public Image imgColor;
        public GUIClickController clickerTooltip;
        public Color colorXp = Color.gray;
        public Color colorMax = Color.gray;
        void Start()
        {
            PlayerStats.Instance.xp.onCurrentChanged.AddListener(OnChanged);
            PlayerStats.Instance.xp.onMaxChanged.AddListener(OnChanged);
            clickerTooltip.onEnter.AddListener(TooltipController.ShowTooltipXp);
            clickerTooltip.onLeave.AddListener(TooltipController.inst.tooltipXp.Hide);
            OnChanged();
        }
        void OnChanged()
        {
            if (PlayerStats.Instance.xp.levelIsMax)
            {
                imgColor.fillAmount = 1;
                imgColor.color = colorMax;
            }
            else
            {
                imgColor.fillAmount = PlayerStats.Instance.xp.current / (float)PlayerStats.Instance.xp.max;
                imgColor.color = colorXp;
            }
        }
    }
}