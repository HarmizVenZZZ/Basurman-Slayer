using System.Collections.Generic;
using UnityEngine;

public class EnemyData
{
    public string name;
    public string description;
    public int id;
    public string level;         // only for display
    public int health;
    public float healthRegen;
    public int defense;
    public int rewardXp;
    public EnemyAI.EnemyCombatContainer combatStats;
    public EnemyAI.EnemyMoveContainer moveStats;
    public ItemDropTable itemDropTable;
    // Data base
    public static List<EnemyData> datas;
    public static void Init(TextAsset[] enemies)
    {
        // 0 = free slot
        datas = new List<EnemyData>();
        datas.Add(null);
        int id = 1;
        // Load
        foreach (TextAsset text in enemies)
        {
            EnemyData data = LoadFromJson(text.text);
            data.id = id;
            id++;
            datas.Add(data);
        }
    }
    public static EnemyData LoadFromJson(string text)
    {
        EnemyData data = JsonUtility.FromJson<EnemyData>(text);
        return data;
    }
    public static EnemyData GetById(int id)
    => datas[id];
    public static EnemyData GetById(EnemyDataId id)
        => GetById((int)id);
    // Apply
    public static void ApplyToEnemy(EnemyController enemy, EnemyDataId enemyDataId)
        => ApplyToEnemy(enemy, GetById(enemyDataId));
    public static void ApplyToEnemy(EnemyController enemy, int enemyDataId)
        => ApplyToEnemy(enemy, GetById(enemyDataId));
    public static void ApplyToEnemy(EnemyController enemy, EnemyData data)
    {
        enemy.data = data;
        // Components
        enemy.combatAI = EnemyAI.EnemyCombatAI.CreateByContainer(data.combatStats);
        enemy.combatAI.ApplyOnEnemy(enemy);
        enemy.combatAI.UpdateAttackClipLength();
        enemy.moveAI = EnemyAI.EnemyMoveAI.CreateByContainer(data.moveStats);
        enemy.moveAI.host = enemy;
        // Stats
        enemy.stats.healthMax = data.health;
        enemy.stats.health = enemy.stats.healthMax;
        enemy.stats.rewardXp = data.rewardXp;
        enemy.stats.moveSpeed.amount = enemy.data.moveStats.moveSpeed;
        enemy.stats.attacksPerSecond.amount = enemy.combatAI.stats.attacksPerSecond;
    }
}
