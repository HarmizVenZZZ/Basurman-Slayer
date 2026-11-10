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
        private void Update()
        {
            if (target != null
                && imgDuration.gameObject.activeInHierarchy)
            {
                UpdateDuration();
            }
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
                return;
            }
            // if target != null
            gameObject.SetActive(true);
            imgIcon.sprite = target.data.GetIcon();
            if (target.isDurationCounting)
            {
                imgDuration.gameObject.SetActive(true);
                UpdateDuration();
            }   
            else
                {
                    imgDuration.gameObject.SetActive(false);
                }
        }
        public void SetColor(Color color)
        {
            border.color = color;
        }
        void UpdateDuration()
        {
            imgDuration.fillAmount = 1f - target.duration / target.data.duration;
        }
    }
}