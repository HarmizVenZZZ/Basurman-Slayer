using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class StatusEffectIcon : MonoBehaviour
    {
        public Image imgIcon;
        public Image imgDuration;
        public Image border;
        public GUIClickController clicker;
        private void Start()
        {
            clicker.onEnter.AddListener(MouseEnter);
            clicker.onLeave.AddListener(MouseLeave);
        }
        void MouseEnter() 
        {
            TooltipController.ShowTooltipStatusEffect(target);
        }
        void MouseLeave()
        {
            TooltipController.HideTooltips();
        }
        StatusEffect target;
        public void SetTarget(StatusEffect target)
        {
            this.target = target;
            if (target == null)
            {
                gameObject.SetActive(false);
            }
            else
                {
                    gameObject.SetActive(true);
                    imgIcon.sprite = target.data.GetIcon();
                }
        }
        public void SetColor(Color color)
        {
            border.color = color;
        }
    }
}