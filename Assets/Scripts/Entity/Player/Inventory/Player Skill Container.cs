using System;
using UnityEngine;
[Serializable]
public class PlayerSkillContainer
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
            // zeroing
        }
        else
        {
            ItemData data = GetSkillData();
            // update data
        }
    }
    public bool IsEmpty =>
        itemSlot == null
        || itemSlot.item == null;
    public ItemDataSkill GetSkillData()
    {
        if (!IsEmpty)
        {
            return itemSlot.item.data as ItemDataSkill;
        }
        return null;
    }
    // Cooldown
    float _cooldown = 0;
    public float cooldown => _cooldown;
    float _cooldownMax = 1;
    public float cooldownMax => _cooldownMax;
    public bool IsReady() 
        => cooldown == 0;
    public int GetManaCost() 
        => GetSkillData().manaCost;
    public bool IsEnoughMana() 
        => PlayerStats.Instance.mana >= GetManaCost();
    public void TakeManaCost()
        => PlayerStats.Instance.mana -= GetManaCost();
    public void CountCooldown() => _cooldown = Mathf.Max(cooldown - Time.deltaTime, 0);
    public void Use()
    {
        if (!IsEmpty)
        {
            ItemDataSkill data = GetSkillData();
            data.Use();
            _cooldown = data.cooldown;
            _cooldownMax = data.cooldown;
            TakeManaCost();
        }
    }
}
/* TODO:
//  1. ItemDataSkill
        - Cooldown
        - ManaCost
        - Skill Script Name

    2. Cooldown counter on container
    Потому что используемые предметы должны иметь собственное кд вне зависимости от слота,
    а слотовый скилл же привязан к игроку самому.

    3. Сам скилл
*/  