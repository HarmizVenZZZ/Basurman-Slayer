using UnityEngine;
namespace EnemyStates
{
    public class FollowPlayer : EnemyState
    {
        private float slotCheckCooldown = 0.25f;
        private float lastSlotCheckTime;
        private int mySlotIndex = -1;

        public FollowPlayer(EnemyController host) : base(host) { }

        public override void OnApply()
        {
            EnemyAttackManager.inst.RegisterChaser(host);
            mySlotIndex = EnemyAttackManager.inst.RequestSlot(host);
            lastSlotCheckTime = Time.time;
        }

        public override void Process()
        {
            if (!PlayerController.IsExists())
            {
                host.startPosition = host.GetPosition();
                host.ChangeState(new EnemyStates.Idle(host));
                return;
            }

            float dist = host.GetDistanceToPlayer();
            if (dist > host.aggression.distanceCancel)
            {
                host.startPosition = host.GetPosition();
                host.ChangeState(new EnemyStates.Idle(host));
                return;
            }

            float attackDistance = host.combatAI.stats.attackDistanceStart;

            // 🔥 ИСПРАВЛЕНИЕ: Проверяем атаку КАЖДЫЙ КАДР, а не только при hasArrived
            // Если игрок подошёл — сразу бьём, не ждём пока дойдём до слота
            if (dist <= attackDistance + 0.3f)
            {
                host.startPosition = host.GetPosition();
                host.ChangeState(new EnemyStates.Attack(host));
                return;
            }

            Vector3 playerPos = PlayerController.GetPosition();

            // Обновляем слот с кулдауном
            if (mySlotIndex == -1 || Time.time - lastSlotCheckTime > slotCheckCooldown)
            {
                mySlotIndex = EnemyAttackManager.inst.RequestSlot(host);
                lastSlotCheckTime = Time.time;
            }

            bool hasArrived = false;

            if (mySlotIndex != -1)
            {
                Vector3 targetPosition = EnemyAttackManager.inst.GetSlotWorldPosition(
                    playerPos,
                    mySlotIndex,
                    attackDistance
                );
                hasArrived = host.moveAI.MoveTo(targetPosition);
            }
            else
            {
                float outerRingRadius = attackDistance + 1.2f;
                int chaserIndex = EnemyAttackManager.inst.GetChaserIndex(host);
                if (chaserIndex == -1) chaserIndex = 0;
                int pseudoSlotIndex = chaserIndex % 12;
                Vector3 waitPosition = EnemyAttackManager.inst.GetSlotWorldPosition(
                    playerPos,
                    pseudoSlotIndex,
                    outerRingRadius
                );
                hasArrived = host.moveAI.MoveTo(waitPosition);
            }

            // 🔥 Если дошли до слота, но игрок всё ещё далеко — просто стоим
            if (hasArrived && dist > attackDistance + 0.5f)
            {
                host.animator.SetAnimation(EnemyAnimator.State.Idle);
            }
        }

        public override void OnRemove()
        {
            host.moveAI.StopMoving();
        }
    }
}