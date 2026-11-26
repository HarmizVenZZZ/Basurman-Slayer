using UnityEngine;
namespace EnemyStates
{
    public class FollowPlayer : EnemyState
    {
        public FollowPlayer(EnemyController host) : base(host) { }

        public override void OnApply()
        {
        }
        public override void OnRemove()
        {
            host.startPosition = host.GetPosition();
            host.moveAI.StopMoving();
        }
        public override void Process()
        {
            //
            if (!PlayerController.IsExists())
            {
                host.aggression.StopAgression();
                return;
            }
            //
            float dist = host.GetDistanceToPlayer();
            if (dist > host.aggression.distanceCancel)
            {
                host.aggression.StopAgression();
                return;
            }
            //
            float attackDistance = host.combatAI.stats.attackDistanceStart;
            if (dist <= attackDistance)
            {
                host.ChangeState(new EnemyStates.Attack(host));
                return;
            }
            // Обновляем слот с кулдауном
            if (host.aggression.SlotTimeIsUp())
            {
                host.aggression.RequestSlot();
            }
            Vector3 targetPosition = host.aggression.GetSlotPosition();
            if (host.GetDistanceToPlayer() < Mathf.Max(EnemyAttackManager.DIST_RING + 0.1f, host.combatAI.stats.attackDistanceStop))
            {
                targetPosition = PlayerController.GetPosition();
            }
            // 🔥 Если дошли до слота, но игрок всё ещё далеко — просто стоим
            if (host.moveAI.MoveTo(targetPosition)
                && dist > attackDistance)
            {
                host.animator.SetAnimation(EnemyAnimator.State.Idle);
            }
        }

    }
}