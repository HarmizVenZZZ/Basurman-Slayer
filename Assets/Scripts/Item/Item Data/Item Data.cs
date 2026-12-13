using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
    public string id;
    public ItemType itemType;
    public bool IsEquipable()
        => itemType == ItemType.Equip
        || itemType == ItemType.Weapon;
    public bool IsUsable()
        => itemType == ItemType.Consumable
        || itemType == ItemType.Usable;
    public string tier;
    public string name = "Test Item";
    public string description = "Another test item. Its a test description. Enjoy!";
    public string icon;
    public string soundPlace;
    public float soundPlaceVolume = 0;
    public StatusActionContainer[] actionsJson;
    public Sprite GetIcon()
        => RM.sprites[icon];
    public int amountMax = 1;
    public int costGoldBuy = 999;
    public int costGoldSell = 888;
    // Data base
    public static Dictionary<string, ItemData> datas;
    public static ItemData GetById(string id)
    {
        if (datas.ContainsKey(id))
        {
            return datas[id];
        }
        if (id != null) Debug.Log($"Error by ItemData.GetDataById: No datas by id: [{id}]");
        return null;
    }

    public static void Init(TextAsset[] weapon, TextAsset[] equip, TextAsset[] skill, TextAsset[] consume, TextAsset[] use, TextAsset[] notUsable)
    {
        // 0 = free slot
        datas = new Dictionary<string, ItemData>();
        // Weapon
        foreach (TextAsset text in weapon)
        {
            ItemDataWeapon data = ItemDataWeapon.LoadFromJson(text.text);
            data.itemType = ItemType.Weapon;
            datas.Add(data.id, data);
        }
        // Equip
        foreach (TextAsset text in equip)
        {
            ItemDataEquip data = ItemDataEquip.LoadFromJson(text.text);
            data.itemType = ItemType.Equip;
            datas.Add(data.id, data);
        }
        // Skill
        foreach (TextAsset text in skill)
        {
            ItemDataEquip data = ItemDataSkill.LoadFromJson(text.text);
            data.itemType = ItemType.Skill;
            datas.Add(data.id, data);
        }
        // Consumable
        foreach (TextAsset text in consume)
        {
            ItemDataConsumable data = ItemDataConsumable.LoadFromJson(text.text);
            data.itemType = ItemType.Consumable;
            datas.Add(data.id, data);
        }
        // Usable
        foreach (TextAsset text in use)
        {
            ItemDataUsable data = ItemDataUsable.LoadFromJson(text.text);
            data.itemType = ItemType.Usable;
            datas.Add(data.id, data);
        }
        // Not usable
        foreach (TextAsset text in notUsable)
        {
            ItemData data = ItemData.LoadFromJson(text.text);
            data.itemType = ItemType.Noone;
            datas.Add(data.id, data);
        }
    }
    public static ItemData LoadFromJson(string text)
    {
        ItemData data = JsonUtility.FromJson<ItemData>(text);
        return data;
    }
    public void PlaySoundPlace()
    {
        Sound.Play(soundPlace, soundPlaceVolume);
    }
}
