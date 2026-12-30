using UnityEngine;
namespace EnemyStates
{
    public class Idle : EnemyState
    {
        public float randomWalkTimer;

        public override void OnApply()
        {
            host.animator.SetAnimation(EnemyAnimator.State.Idle);
            EnemyAttackManager.inst.ReleaseSlot(host);
            EnemyAttackManager.inst.UnregisterChaser(host);
        }

        public override void Process()
        {
            if (host.aggression.TestAggro())
            {
                host.aggression.BecomeAggressive();
                return;
            }
            if (EnemyParameteres.inst.enableRandomWalk)
            {
                randomWalkTimer -= Time.deltaTime;
                if (randomWalkTimer <= 0)
                {
                    if (Random.Range(0, 10) > 9)
                    {
                        host.sounds.PlayRandom();
                    }
                    host.ChangeState(new EnemyStates.RandomWalk(host));
                }
            }
        }

        public Idle(EnemyController host) : base(host)
        {
            randomWalkTimer = Random.Range(
                EnemyParameteres.inst.randomWalkTimerMin,
                EnemyParameteres.inst.randomWalkTimerMax
            );
        }
    }
}