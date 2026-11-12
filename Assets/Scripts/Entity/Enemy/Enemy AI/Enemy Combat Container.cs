using UnityEngine;

namespace EnemyAI
{
    [System.Serializable]
    public class EnemyCombatContainer
    {
        public int damageMin;
        public int damageMax;
        public float timeAfterAttackMin;
        public float timeAfterAttackMax;
        public float attacksPerSecond;
        public float attackDistanceStart;
        public float attackDistanceStop;
        public float prjDistance;
        public float prjSpeed;
        public bool canMoveDuringAttack;
        public EnemyCombatType combatType;
        public string soundAttack;
        public float soundAttackVolume;
        public ProjectileID prjId;
    }
}