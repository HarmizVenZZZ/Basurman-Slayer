using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
    public int id;
    public ItemID itemID => (ItemID)id;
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
    public static List<ItemData> datas;

    public static void Init(TextAsset[] weapon, TextAsset[] equip, TextAsset[] skill, TextAsset[] consume, TextAsset[] use, TextAsset[] notUsable)
    {
        // 0 = free slot
        datas = new List<ItemData>();
        datas.Add(null);
        int id = 1;
        // Weapon
        foreach (TextAsset text in weapon)
        {
            ItemDataWeapon data = ItemDataWeapon.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Weapon;
            id++;
            datas.Add(data);
        }
        // Equip
        foreach (TextAsset text in equip)
        {
            ItemDataEquip data = ItemDataEquip.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Equip;
            id++;
            datas.Add(data);
        }
        // Skill
        foreach (TextAsset text in skill)
        {
            ItemDataEquip data = ItemDataSkill.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Skill;
            id++;
            datas.Add(data);
        }
        // Consumable
        foreach (TextAsset text in consume)
        {
            ItemDataConsumable data = ItemDataConsumable.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Consumable;
            id++;
            datas.Add(data);
        }
        // Usable
        foreach (TextAsset text in use)
        {
            ItemDataUsable data = ItemDataUsable.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Usable;
            id++;
            datas.Add(data);
        }
        // Not usable
        foreach (TextAsset text in notUsable)
        {
            ItemData data = ItemData.LoadFromJson(text.text);
            data.id = id;
            data.itemType = ItemType.Noone;
            id++;
            datas.Add(data);
        }
    }
    public static ItemData LoadFromJson(string text)
    {
        ItemData data = JsonUtility.FromJson<ItemData>(text);
        return data;
    }
    public static ItemData GetById(ItemID id)
        => GetById((int)id);
    public static ItemData GetById(int id)
        => datas[id];
    public void PlaySoundPlace()
    {
        Sound.Play(soundPlace, soundPlaceVolume);
    }
}
