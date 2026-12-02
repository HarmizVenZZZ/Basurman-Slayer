using UnityEngine;

namespace RoomExitConditions
{
    public class KillAllEnemies : RoomExitCondition
    {
        public override void Init()
        {
            room.onEnemyRemove.AddListener(CheckEnemies);
        }
        public override void Stop()
        {
            room.onEnemyRemove.RemoveListener(CheckEnemies);
        }
        void CheckEnemies()
        {
            if (room.enemies.Count == 0)
            {
                Open();
            }
            else
            {
                Close();
            }
        }
        void Start()
        {
            if (room.enemies.Count == 0)
            {
                Open();
            }
        }
    }
}