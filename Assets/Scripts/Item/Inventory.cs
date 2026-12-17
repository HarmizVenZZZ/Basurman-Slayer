using System;
using UnityEngine;

[Serializable]
public class Inventory
{
    public const int DEFAULT_SLOTS_COUNT = 8;
    public ItemSlot[] slots;
    EntityStats _owner;
    public EntityStats owner => _owner;
    public void SetOwner(EntityStats owner)
    {
        if (owner == this.owner) return;
        _owner = owner;
        foreach (ItemSlot slot in slots)
        {
            slot.owner = owner;
        }

    }
    public ItemSlot this[int index]
    {
        get => slots[index];
    }

    public int size => slots.Length;

    void InitSlots()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new ItemSlot();
        }
    }

    public ItemSlot FindSlotForItem(Item item)
    {
        foreach (ItemSlot slot in slots)
        {
            if (slot.item == null) return slot;
        }
        return null;
    }

    public ItemSlot FindSlotForConsumeStacks(ItemConsumable item)
    {
        foreach (ItemSlot slot in slots)
        {
            if (slot.item != null
                && slot.item.data == item.data
                && !(slot.item as ItemConsumable).HaveMaximumAmount())
            {
                return slot;
            }
        }
        return null;
    }

    public void AddItem(Item item)
    {
        if (item is ItemConsumable consumable)
        {
            ItemSlot slot = FindSlotForConsumeStacks(consumable);
            if (slot != null)
            {
                slot.StackConsumable(consumable);
                if (consumable.amount == 0) return;
            }
        }

        ItemSlot emptySlot = FindSlotForItem(item);
        if (emptySlot != null)
        {
            emptySlot.item = item;
        }
    }

    // === НОВЫЙ МЕТОД ДЛЯ ИНВЕНТАРЯ ПРОДАЖИ ===
    public void AddItemToSellInventory(Item item)
    {
        if (item == null) return;

        // 1. Попытка сложить в стак
        if (item is ItemConsumable consumable)
        {
            ItemSlot stackSlot = FindSlotForConsumeStacks(consumable);
            if (stackSlot != null)
            {
                stackSlot.StackConsumable(consumable);
                return;
            }
        }

        // 2. Попытка найти пустой слот
        ItemSlot emptySlot = FindSlotForItem(item);
        if (emptySlot != null)
        {
            emptySlot.item = item;
            return;
        }

        // 3. Инвентарь переполнен. Механика вытеснения (FIFO)
        int firstOccupiedIndex = -1;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item != null)
            {
                firstOccupiedIndex = i;
                break;
            }
        }

        if (firstOccupiedIndex != -1)
        {
            // Самый старый предмет исчезает (это автоматически вызовет onChange и очистит UI)
            slots[firstOccupiedIndex].item = null;

            // Сдвигаем все предметы на одну ячейку влево
            for (int i = firstOccupiedIndex; i < slots.Length - 1; i++)
            {
                // Присваивание вызовет set-метод и обновит UI этого слота
                slots[i].item = slots[i + 1].item;
            }

            // Последний слот теперь гарантированно пуст. Кладем туда новый предмет.
            slots[slots.Length - 1].item = item;
        }
    }
    // ===========================================
    public Item FindItemByData(ItemData data)
    {
        foreach (ItemSlot slot in slots)
        {
            if (slot.item != null && slot.item.data == data)
            {
                return slot.item;
            }
        }
        return null;
    }
    public Item FindItemById(string itemId)
        => FindItemByData(ItemData.datas[itemId]);

    public Inventory()
    {
        slots = new ItemSlot[DEFAULT_SLOTS_COUNT];
        InitSlots();
    }

    public Inventory(int slotsCount)
    {
        slots = new ItemSlot[slotsCount];
        InitSlots();
    }
}