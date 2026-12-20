using UnityEngine;


namespace EnemyAI.Combat
{
    public class Melee : EnemyCombatAI
    {
        public override void ApplyOnEnemy(EnemyController enemy)
        {
            host = enemy;
            host.animator.events.onAttackHit.AddListener(OnAttackHit);
        }
        void OnAttackHit()
        {
            Vector3 delta = PlayerController.GetPosition() - host.GetPosition();
            Sound.Play3D(stats.soundAttack, stats.soundAttackVolume, host.GetPosition());
            if (delta.magnitude <= stats.attackDistanceStop)
            {
                int raw = Mathf.Max(Random.Range(stats.damageMin, stats.damageMax + 1), 1);
                float dealt = CombatResolver.Hit(host.stats, PlayerStats.Instance, raw);
                FloatText.CreateDamageText(PlayerController.GetPosition(), dealt);
                PlayerController.Instance.sounds.PlayImpact();
                PlayerController.Instance.animator.Play("Hited");
            }
        }
    }
}