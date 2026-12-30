using System.Collections.Generic;
using UnityEngine;

public class EnemyData
{
    public string name;
    public string description;
    public string id;
    public string level;         // only for display
    public int levelValue = 1;
    public int health;
    public float healthRegen;
    public int defense;
    public int rewardXp;
    public EnemyAI.EnemyCombatContainer combatStats;
    public EnemyAI.EnemyMoveContainer moveStats;
    public ItemDropTable itemDropTable;
    public AbilityContainer[] abilitiesJson;
    // Data base
    public static Dictionary<string, EnemyData> datas;
    public static void Init(TextAsset[] enemies)
    {
        // 0 = free slot
        datas = new Dictionary<string, EnemyData>();
        // Load
        foreach (TextAsset text in enemies)
        {
            EnemyData data = LoadFromJson(text.text);
            datas.Add(data.id, data);
        }
    }
    public static EnemyData LoadFromJson(string text)
    {
        EnemyData data = JsonUtility.FromJson<EnemyData>(text);
        return data;
    }
    public static EnemyData GetById(string id)
    {
        if (datas.ContainsKey(id)) return datas[id];
        Debug.Log($"EnemyData.GetById: Error! No data by key: [{id}]");
        return null;
    }
    // Apply
    public static void ApplyToEnemy(EnemyController enemy, string enemyDataId)
    {
        if (!datas.ContainsKey(enemyDataId)) 
        { 
            Debug.Log($"Error by [EnemyData.ApplyToEnemy]! ID: [{enemyDataId}]");
            return;
        }
        ApplyToEnemy(enemy, GetById(enemyDataId));
    }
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
        enemy.stats.healthRegen = data.healthRegen;
        enemy.stats.rewardXp = data.rewardXp;
        enemy.stats.moveSpeed.amount = enemy.data.moveStats.moveSpeed;
        enemy.stats.attacksPerSecond.amount = enemy.combatAI.stats.attacksPerSecond;
        enemy.stats.defense.amount = enemy.data.defense;
    }
}
