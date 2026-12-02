using UnityEngine;

public class RoomEnemyMarker : RoomMarker
{
    public EnemyDataId enemyDataId;
    public override void Deploy(Room room)
    {
        EnemyController enemy = EnemyController.Spawn(transform.position, enemyDataId);
        enemy.transform.SetParent(transform.parent);
        room.enemies.Add(enemy);
        enemy.onDeath.AddListener(room.RemoveEnemy);
        Destroy(gameObject);
    }
}
