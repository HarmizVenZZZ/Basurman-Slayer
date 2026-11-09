using UnityEngine;
namespace EnemyAI.Move
{
    public class Movable : EnemyMoveAI
    {
        private float pathUpdateCooldown = 0.1f;
        private float lastPathUpdateTime;

        public override bool MoveTo(Vector3 position)
        {
            if (host.agent.isStopped)
            {
                host.agent.isStopped = false;
            }

            if (Time.time - lastPathUpdateTime > pathUpdateCooldown)
            {
                UnityEngine.AI.NavMeshHit hit;
                if (UnityEngine.AI.NavMesh.SamplePosition(position, out hit, 1.0f, UnityEngine.AI.NavMesh.AllAreas))
                {
                    position = hit.position;
                }

                host.agent.SetDestination(position);
                lastPathUpdateTime = Time.time;
            }

            host.agent.speed = host.stats.moveSpeed;
            // 🔥 УБРАЛИ ПРОВЕРКУ isStuck — теперь проверяем ТОЛЬКО remainingDistance
            if (host.agent.remainingDistance > host.agent.stoppingDistance + 0.05f)
            {
                host.agent.acceleration = 9999f;
                host.sounds.TrackTimeOfFootstep(moveSpeed);
                FlipToPosition(position);
                host.animator.SetAnimation(EnemyAnimator.State.Walk);
                host.animator.animator.SetFloat("Move Speed", moveSpeed);
                return false; // Ещё идёт
            }
            else
            {
                host.agent.velocity = Vector3.zero;
                host.animator.SetAnimation(EnemyAnimator.State.Idle);
                return true; // Реально дошёл
            }
        }

        public override void StopMoving()
        {
            host.agent.isStopped = true;
            host.agent.ResetPath();
            host.animator.SetAnimation(EnemyAnimator.State.Idle);
        }
    }
}