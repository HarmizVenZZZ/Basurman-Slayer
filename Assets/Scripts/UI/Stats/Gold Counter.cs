using TMPro;
using UnityEngine;

namespace UI
{
    public class GoldCounter : MonoBehaviour
    {
        public TextMeshProUGUI textCounter;
        public string goldName = "GOLD: ";
        public Color colorText = Color.yellow;
        private void Start()
        {
            PlayerInventory.inst.onGoldChange.AddListener(OnGoldUpdate);
            OnGoldUpdate();
        }
        void OnGoldUpdate()
        {
            textCounter.text = Utils.GetColoredString(goldName, colorText) + PlayerInventory.inst.gold;
        }
    }
}