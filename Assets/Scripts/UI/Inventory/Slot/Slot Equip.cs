using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SlotEquip : SlotBase
    {
        public ItemEquipType equipType;
        public Image imgCooldown;
        public TextMeshProUGUI textCooldown;
        private void Update()
        {
            if (slot == PlayerStats.Instance.skill.itemSlot)
            {
                float cd = PlayerStats.Instance.skill.cooldown;
                imgCooldown.fillAmount = cd / PlayerStats.Instance.skill.cooldownMax;
                if (cd > 0)
                {
                    if (cd > 1)
                    {

                        textCooldown.text = ((int)cd).ToString();
                    }
                    else
                    {
                        textCooldown.text = cd.ToString("F1");
                    }

                }
                else
                {
                    textCooldown.text = "";
                }
            }
            else
            {
                textCooldown.text = "";
                imgCooldown.fillAmount = 0;

            }
        }
        public override void OnRightPressed()
        {
            
        }
    }
}