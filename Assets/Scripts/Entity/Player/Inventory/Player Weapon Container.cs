using System;
using UnityEngine;
[Serializable]
public class PlayerWeaponContainer
{
    // Item Slot
    ItemSlot _itemSlot;
    public ItemSlot itemSlot => _itemSlot;
    public void AttachItemSlot(ItemSlot slot)
    {
        if (slot != itemSlot)
        {
            // Clear Old
            if (_itemSlot != null)
            {
                StopListenSlot();
            }
            // Set New
            _itemSlot = slot;
            if (slot != null)
            {
                StartListenSlot();
            }
            OnItemChange();
        }
    }
    void StartListenSlot()
    {
        _itemSlot.onChange.AddListener(OnItemChange);
    }
    void StopListenSlot()
    {
        _itemSlot.onChange.RemoveListener(OnItemChange);
    }
    void OnItemChange()
    {
        if (IsEmpty)
        {
            _damageMin = 0;
            _damageMax = 0;
        }
        else
        {
            ItemDataWeapon data = GetWeaponData();
            _damageMin = data.damageMin;
            _damageMax = data.damageMax;
        }
    }
    public bool IsEmpty =>
        itemSlot == null
        || itemSlot.item == null;
    public ItemDataWeapon GetWeaponData()
    {
        if (!IsEmpty)
        {
            return itemSlot.item.data as ItemDataWeapon;
        }
        return null;
    }
    // Damage
    int _damageMin;
    int _damageMax;
    public int damageMin => _damageMin;
    public int damageMax => _damageMax;
    public int GetDamageValue()
        => UnityEngine.Random.Range(damageMin, damageMax + 1);
}
