using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Item
{
    public ItemData data;
    // Modifiers
    public enum Rarity { Normal, Magic, Rare, Unique }

    public Rarity rarity = Rarity.Normal;
    public int itemLevel = 1;
    public int nameSeed;
    public readonly List<ItemModifier> modifiers = new List<ItemModifier>();
    // Amount
    public readonly UnityEvent onAmountUpdate = new UnityEvent();
    int _amount;
    public int amount
    {
        get => _amount;
        set
        {
            if (value != amount)
            {
                _amount = value;
                onAmountUpdate.Invoke();
            }
        }
    }
    public bool HaveMaximumAmount()
        => amount >= data.amountMax;
    //
    public static Item Create(ItemData data)
    {
        Item item;
        switch (data.itemType)
        {
            case ItemType.Consumable:
                item = new ItemConsumable();
                break;
            case ItemType.Usable:
                item = new Item();
                break;
            case ItemType.Weapon:
                item = new ItemWeapon();
                break;
            case ItemType.Skill:
            case ItemType.Equip:
                item = new ItemEquip();
                break;
            default:
                item = new Item();
                break;
        }
        item.data = data;
        item.amount = 1;
        return item;
    }
    public static Item Create(string id)
    => Create(ItemData.datas[id]);
    public static void PlaySound(ItemData data)
    { 
        
    }
}
