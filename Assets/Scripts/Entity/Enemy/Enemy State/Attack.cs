using UnityEditor;
using UnityEngine;

namespace EnemyStates
{
    public class Attack : EnemyState
    {
        public override void OnApply()
        {
            host.moveAI.StopMoving();
            host.animator.SetAnimation(EnemyAnimator.State.Attack);
            host.animator.events.onAttackRelax.AddListener(OnAttackRelax); 
        }
        public override void OnRemove()
        {
            host.animator.events.onAttackRelax.RemoveListener(OnAttackRelax);
            if (!host.stats.IsAlive())
            {
                host.aggression.StopAgression();
            }
        }
        void OnAttackRelax()
        {
            if (host.combatAI.stats.timeAfterAttackMax > 0)
            {
                host.ChangeState(new EnemyStates.WaitAfterAttack(host));
            }
            else
            {
                host.ChangeState(new EnemyStates.FollowPlayer(host));
            }
        }
        public override void Process()
        {
            host.animator.animator.SetFloat("Attack Speed", host.stats.attacksPerSecond.Result / host.combatAI.attackClipLength);
            if (PlayerController.IsExists())
            {
                host.moveAI.FlipToPosition(PlayerController.GetPosition());
            }
            else
            {
                host.ChangeState(new EnemyStates.Idle(host));
            }
        }
        public Attack(EnemyController host) : base(host) { }
    }
}