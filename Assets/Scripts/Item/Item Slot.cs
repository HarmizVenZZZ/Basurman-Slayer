using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class ItemSlot
{
    public EntityStats owner;
    public bool equip = false;
    public readonly UnityEvent onChange = new UnityEvent();
    Item _item;
    public Item item
    {
        set
        {
            if (value != item)
            {
                // Clear Old
                if (equip
                    && item != null 
                    && item is ItemEquip)
                { 
                    (item as ItemEquip).TakeOff();
                }
                if (item != null)
                {
                    item.onAmountUpdate.RemoveListener(OnAmountUpdate);
                }
                // Set New
                _item = value;
                if (item != null)
                {
                    item.onAmountUpdate.AddListener(OnAmountUpdate);
                }
                if (equip
                    && item != null
                    && item is ItemEquip)
                {
                    (item as ItemEquip).PutOn(owner);
                }
                onChange.Invoke();
            }
        }
        get => _item;
    }
    public void SwapItems(ItemSlot target)
    {
        Item item = target.item;
        target.item = this.item;
        this.item = item;
    }
    public void StackConsumable(ItemConsumable consumeSource)
    {
        if (consumeSource == this.item) return;

        ItemConsumable consume = item as ItemConsumable;
        int diff = consume.data.amountMax - consume.amount;
        diff = Mathf.Min(diff, consumeSource.amount);

        consumeSource.amount -= diff;
        consume.amount += diff;
    }
    public bool HaveSpaceForStacks(int stacks)
    {
        ItemConsumable consume = item as ItemConsumable;
        return consume.data.amountMax - consume.amount >= stacks;
    }
    public void InteractItem()
    {
        if (item is ItemEquip)
        {
            ItemSlot target = null;
            ItemDataEquip data = item.data as ItemDataEquip;
            switch (data.equipType)
            {
                case ItemEquipType.Weapon:
                    target = PlayerInventory.inst.slotWeapon;
                    break;
                case ItemEquipType.Armor:
                    target = PlayerInventory.inst.slotArmor;
                    break;
                case ItemEquipType.Ring:
                    target = PlayerInventory.inst.slotRing;
                    break;
                case ItemEquipType.Skill:
                    target = PlayerInventory.inst.slotSkill;
                    break;
            }
            if (target != this
                && target != null)
            {
                target.SwapItems(this);
            }
        }
        //
        if (item is ItemConsumable)
        {
            (item as ItemConsumable).Interact();
        }
    }
    public void OnAmountUpdate()
    {
        if (item is ItemConsumable && item.amount <= 0) item = null;
    }
}
