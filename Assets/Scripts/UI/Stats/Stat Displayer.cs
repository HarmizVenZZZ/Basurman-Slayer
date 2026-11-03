using TMPro;
using UnityEngine;

namespace UI
{
    public class StatDisplayer : MonoBehaviour
    {
        public TextMeshProUGUI text;
        public string statName;
        public PlayerStat playerStat;
        public GUIClickController clicker;
        private void Start()
        {
            clicker.onEnter.AddListener(MouseEnter);
            clicker.onLeave.AddListener(MouseLeave);
        }
        private void MouseEnter()
        {
            TooltipController.ShowTooltipStat(playerStat);
        }
        private void MouseLeave()
        {
            TooltipController.HideTooltips();
        }
        public void SetPlayerStat(PlayerStat stat)
        {
            playerStat = stat;
            playerStat.onChanged.AddListener(OnStatChanged);
            OnStatChanged();
        }
        void OnStatChanged()
        {
            text.text = statName + " " + playerStat.current;
        }
    }
}