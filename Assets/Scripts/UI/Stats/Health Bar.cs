using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthBar : MonoBehaviour
    {
        public Image[] imgColor;
        public TextMeshProUGUI textAmount;
        public TextMeshProUGUI textRegen;
        void Start()
        {
            PlayerStats.Instance.onHealthChanged.AddListener(OnChanged);
            PlayerStats.Instance.onHealthMaxChanged.AddListener(OnChanged);
            PlayerStats.Instance.onHealthRegenChanged.AddListener(OnRegenChanged);
            OnChanged();
            OnRegenChanged();
        }
        void OnChanged()
        {
            textAmount.text = (int)PlayerStats.Instance.health + " / "+ (int)PlayerStats.Instance.healthMax;
            foreach (Image img in imgColor)
            {
                img.fillAmount = PlayerStats.Instance.health / PlayerStats.Instance.healthMax;
            }
        }
        void OnRegenChanged()
        {
            textRegen.text = "+" + PlayerStats.Instance.healthRegen;
        }
    }
}