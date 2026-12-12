using UnityEngine;

namespace SkillActions
{
    public class Wave : SkillAction
    {
        public override SkillAction Construct()
        => new Wave();
        float damage;
        float speed;
        float dist;
        public override void Action()
        {
            Projectile prj = Projectile.Create(
                PlayerController.Instance.transform.position,
                speed,
                dist,
                (
                    Utils.Vector3WithoutY(MouseController.position) -
                    Utils.Vector3WithoutY(PlayerController.Instance.transform.position)
                ).normalized,
                PhysMaskType.Enemy,
                ProjectileID.Shield
                );
            prj.damage = damage;
        }
        public override void Configure()
        {
            damage = argsFloat[0];
            speed = argsFloat[1];
            dist = argsFloat[2];
        }
        public Wave()
        {
            name = "Wave";
        }
    }
}
