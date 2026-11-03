using UnityEngine;
namespace EnemyStates
{
    public class WaitAfterAttack : EnemyState
    {
        public float time;

        public override void OnApply()
        {
            host.animator.SetAnimation(EnemyAnimator.State.Idle);
        }

        public override void Process()
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                if (PlayerController.IsExists()
                    && host.GetDistanceToPlayer() < host.aggression.distanceCancel)
                {
                    // 🔥 ИСПРАВЛЕНИЕ: Если игрок всё ещё в радиусе атаки —
                    // бьём сразу, не идём через FollowPlayer
                    float attackDistance = host.combatAI.stats.attackDistanceStart;
                    if (host.GetDistanceToPlayer() <= attackDistance + 0.3f)
                    {
                        host.ChangeState(new EnemyStates.Attack(host));
                    }
                    else
                    {
                        host.ChangeState(new EnemyStates.FollowPlayer(host));
                    }
                }
                else
                {
                    host.ChangeState(new EnemyStates.Idle(host));
                }
            }
        }

        public WaitAfterAttack(EnemyController host) : base(host)
        {
            time = Random.Range(
                host.combatAI.stats.timeAfterAttackMin,
                host.combatAI.stats.timeAfterAttackMax
            );
        }
    }
}