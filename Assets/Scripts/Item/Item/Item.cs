using UnityEngine;
using UnityEngine.Events;

public class Item
{
    public ItemData data;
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
                item = new ItemConsumable() { amount = 1 };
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

        return item;
    }
    public static Item Create(int id)
    => Create(ItemData.datas[id]);
    public static Item Create(ItemID id)
    => Create((int)id);
    public static void PlaySound(ItemData data)
    { 
        
    }
}
