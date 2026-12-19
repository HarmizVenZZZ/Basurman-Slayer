using UnityEngine;
using System.Collections.Generic;
public class DataLoader : MonoBehaviour
{
    public static DataLoader inst;
    void Awake()
    {
        inst = this;
        ItemData.Init(
            itemsWeapon, 
            itemsEquip, 
            itemsSkill, 
            itemsConsume, 
            itemsUse,
            itemsNoone);
        StatusEffectData.Init(
            statusEffectDatas
            );
        RM.Init(sprites, sounds);
        EnemyData.Init(enemiesData);
        ModifierData.Init(modifiersData);
    }

    [Header("Item Data (JSON)")]
    public TextAsset[] itemsWeapon;
    public TextAsset[] itemsEquip;
    public TextAsset[] itemsSkill;
    public TextAsset[] itemsConsume;
    public TextAsset[] itemsUse;
    public TextAsset[] itemsNoone;
    public TextAsset[] skills; 
    public TextAsset[] modifiersData;
    [Header("Enemy & Effect Data")]
    public TextAsset[] enemiesData;
    public TextAsset[] statusEffectDatas;
    //
    [Header("Prefabs")]
    public Projectile[] projectiles;
    [SerializeField]
    public Dictionary<string, EnemyController> enemies;
    public string[] sprites;
    public string[] sounds;
    public int[] xpMax;
}
