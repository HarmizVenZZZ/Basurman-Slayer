using UnityEngine;


namespace EnemyAI.Combat
{
    public class Range : EnemyCombatAI
    {
        public override void ApplyOnEnemy(EnemyController enemy)
        {
            host = enemy;
            host.animator.events.onAttackHit.AddListener(OnAttackHit);
        }
        void OnAttackHit()
        {
            Sound.Play3D(stats.soundAttack, stats.soundAttackVolume, host.GetPosition());
            Vector3 delta = PlayerController.GetPosition() - host.GetPosition();
            Projectile prj = Projectile.Create(
                host.GetPosition(),
                stats.prjSpeed,
                stats.prjDistance,
                delta.normalized,
                PhysMaskType.Player,
                stats.prjId
                );
            prj.damage = Random.Range(stats.damageMin, stats.damageMax + 1);
            prj.source = host.stats;
        }
    }
}