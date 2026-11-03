using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ManaBar : MonoBehaviour
    {
        public Image imgColor;
        public TextMeshProUGUI textAmount;
        public TextMeshProUGUI textRegen;
        void Start()
        {
            PlayerStats.Instance.onManaChanged.AddListener(OnChanged);
            PlayerStats.Instance.onManaMaxChanged.AddListener(OnChanged);
            PlayerStats.Instance.onManaRegenChanged.AddListener(OnRegenChanged);
            OnChanged();
            OnRegenChanged();
        }
        void OnChanged()
        {
            textAmount.text = (int)PlayerStats.Instance.mana + " / " + (int)PlayerStats.Instance.manaMax;
            imgColor.fillAmount = PlayerStats.Instance.mana / PlayerStats.Instance.manaMax;
        }
        void OnRegenChanged()
        {
            textRegen.text = "+" + PlayerStats.Instance.manaRegen;
        }
    }
}