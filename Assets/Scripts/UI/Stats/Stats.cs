using TMPro;
using UnityEngine;

namespace UI
{
    public class Stats : MonoBehaviour
    {
        public TextMeshProUGUI textLevel;
        public StatDisplayer attack;
        public StatDisplayer defense;
        public StatDisplayer speed;
        public StatDisplayer dexterity;
        public StatDisplayer vitality;
        public StatDisplayer wisdom;
        private void Start()
        {
            PlayerStats.Instance.xp.onLevelChanged.AddListener(OnLevelChanged);
            OnLevelChanged();
            attack.SetPlayerStat(PlayerStats.Instance.statAttack);
            defense.SetPlayerStat(PlayerStats.Instance.statDefense);
            speed.SetPlayerStat(PlayerStats.Instance.statSpeed);
            dexterity.SetPlayerStat(PlayerStats.Instance.statDexterity);
            vitality.SetPlayerStat(PlayerStats.Instance.statVitality);
            wisdom.SetPlayerStat(PlayerStats.Instance.statWisdom);
        }
        void OnLevelChanged()
        {
            textLevel.text = "Level "+PlayerStats.Instance.xp.level;
        }
    }
}