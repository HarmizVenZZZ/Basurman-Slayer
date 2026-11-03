using UnityEngine;

namespace EnemyAI
{
    public class EnemyMoveAI
    {
        public static Vector3 transformScaledRight = new Vector3(1, 1, 1);
        public static Vector3 transformScaledLeft = new Vector3(-1, 1, 1);
        public EnemyController host;
        public float moveSpeed;
        // Control
        public virtual bool MoveTo(Vector3 position) => false;
        public virtual bool CanMoveTo(Vector3 position) 
            => false;
        public virtual void StopMoving() { }
        public void FlipToPosition(Vector3 position)
        {
            float deltaX = position.x - host.GetPosition().x;
            if (deltaX > 0)
            {
                host.flipTargetTransform.localScale = transformScaledRight;
            }
            else
            {
                if (deltaX < 0)
                    host.flipTargetTransform.localScale = transformScaledLeft;
            }
        }
        // Create
        public static EnemyMoveAI CreateByType(EnemyMoveType type)
        {
            switch (type)
            {
                case EnemyMoveType.Noone:
                    break;
                case EnemyMoveType.Movable:
                    return new Move.Movable();
                case EnemyMoveType.Jump:
                    // TODO
                    break;
                case EnemyMoveType.MAX:
                    break;
            }
            return new EnemyMoveAI();
        }
        public static EnemyMoveAI CreateByContainer(EnemyMoveContainer container)
        {
            EnemyMoveAI move = CreateByType(container.moveType);
            //
            move.moveSpeed = container.moveSpeed;
            //
            return move;
        }
    }
}