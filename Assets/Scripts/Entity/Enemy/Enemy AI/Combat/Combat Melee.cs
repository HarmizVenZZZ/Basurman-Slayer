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
                int damage = Mathf.Max( Random.Range(stats.damageMin, stats.damageMax + 1), 1);
                FloatText.Create(
                    PlayerController.GetPosition() + new Vector3(0, 1, 0),
                    EnemyParameteres.inst.fTextSpeed,
                    EnemyParameteres.inst.fTextTime,
                    EnemyParameteres.inst.fTextSizeAdd,
                    "- " + damage);
                PlayerStats.Instance.DealDamage(damage);
                PlayerController.Instance.sounds.PlayImpact();
                PlayerController.Instance.animator.Play("Hited");
            }
        }
    }
}