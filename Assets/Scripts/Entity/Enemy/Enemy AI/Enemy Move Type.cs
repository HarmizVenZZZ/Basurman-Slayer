using UnityEngine;

namespace EnemyAI
{
    public enum EnemyMoveType : int
    {
        Noone,      // immovable, static
        Movable,    // just walk
        Jump,       // like slime
        MAX
    }
}