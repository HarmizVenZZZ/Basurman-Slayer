using UnityEngine;

public class RoomEnemyMarker : RoomMarker
{
    public EnemyDataId enemyDataId;
    public override void Deploy()
    {
        EnemyController enemy = EnemyController.Spawn(transform.position, enemyDataId);
        enemy.transform.SetParent(transform.parent);
        Destroy(gameObject);
    }
}
