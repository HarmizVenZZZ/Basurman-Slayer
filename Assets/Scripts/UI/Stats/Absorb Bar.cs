using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class AbsorbBar : MonoBehaviour
    {
        public Image imgBar;
        void Start()
        {
            PlayerStats.Instance.onAbsorbChange.AddListener(OnAbsorbChange);
            OnAbsorbChange();
        }
        void OnAbsorbChange()
        {
            float absorb = PlayerStats.Instance.absorb;
            float absorbMax = PlayerStats.Instance.absorbMax;
            if (absorbMax > 0)
            {
                imgBar.fillAmount = absorb / absorbMax;
            }
            else
            {
                imgBar.fillAmount = 0;
            }
        }
    }
}
