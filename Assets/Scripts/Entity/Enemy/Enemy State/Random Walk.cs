using UnityEngine;

namespace EnemyStates
{
    public class RandomWalk : EnemyState
    {
        Vector3 targetPosition;
        public override void Process()
        {
            if (host.aggression.TestAggro())
            {
                host.aggression.BecomeAggressive();
                return;
            }
            if (host.IsCloseEnoughTo(targetPosition, EnemyParameteres.inst.followDistance))
            {
                host.ChangeState(new EnemyStates.Idle(host));
            }
            else
            {
                host.moveAI.MoveTo(targetPosition);
            }
        }
        public override void OnRemove()
        {
            host.moveAI.StopMoving();
        }
        public RandomWalk(EnemyController host) : base(host)
        {
            float rad = Mathf.Deg2Rad * Random.Range(0, 360);
            targetPosition = host.startPosition
                + new Vector3(
                    Mathf.Cos(rad),
                    0,
                    Mathf.Sin(rad)
                    ) * 
                    Random.Range(
                        EnemyParameteres.inst.randomWalkDistanceMin,
                        EnemyParameteres.inst.randomWalkDistanceMax);
        }
    }
}