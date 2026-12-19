using System.Collections.Generic;
using UnityEngine;

public static class AffixRoller
{
    static readonly List<ModifierData> candidates = new List<ModifierData>();
    static readonly HashSet<string> takenGroups = new HashSet<string>();

    public static void Roll(Item item, Item.Rarity rarity, int itemLevel)
    {
        item.modifiers.Clear();
        takenGroups.Clear();
        item.rarity = rarity;
        item.itemLevel = itemLevel;
        item.nameSeed = Random.Range(0, 100000);

        if (rarity == Item.Rarity.Magic)
        {
            bool prefixFirst = Random.value < 0.5f;
            RollSide(item, prefixFirst ? ModifierKind.Prefix : ModifierKind.Suffix, 1);
            if (Random.value < 0.5f)
                RollSide(item, prefixFirst ? ModifierKind.Suffix : ModifierKind.Prefix, 1);
        }
        else if (rarity == Item.Rarity.Rare)
        {
            RollSide(item, ModifierKind.Prefix, Random.Range(1, 4));
            RollSide(item, ModifierKind.Suffix, Random.Range(1, 4));
        }
    }

    static void RollSide(Item item, ModifierKind kind, int count)
    {
        for (int i = 0; i < count; i++)
        {
            ModifierData d = Pick(item, kind);
            if (d == null) return;
            if (!string.IsNullOrEmpty(d.group)) takenGroups.Add(d.group);
            item.modifiers.Add(ItemModifier.Roll(d));
        }
    }

    static ModifierData Pick(Item item, ModifierKind kind)
    {
        candidates.Clear();
        float total = 0f;
        ItemEquip equip = item as ItemEquip;

        foreach (ModifierData d in ModifierData.datas.Values)
        {
            if (d.kind != kind) continue;
            if (d.levelRequired > item.itemLevel) continue;
            if (d.weight <= 0f) continue;
            if (!string.IsNullOrEmpty(d.group) && takenGroups.Contains(d.group)) continue;
            if (d.allowedSlots != null && d.allowedSlots.Length > 0)
            {
                bool ok = false;
                foreach (ItemEquipType s in d.allowedSlots)
                    if (equip != null && s == equip.dataEquip.equipType) { ok = true; break; }
                if (!ok) continue;
            }
            candidates.Add(d);
            total += d.weight;
        }
        if (candidates.Count == 0) return null;

        float roll = Random.value * total;
        foreach (ModifierData d in candidates)
        {
            roll -= d.weight;
            if (roll <= 0f) return d;
        }
        return candidates[candidates.Count - 1];
    }

    public static Item.Rarity RollRarity()
    {
        float r = Random.value * 100f;
        if (r < 10f) return Item.Rarity.Normal;
        if (r < 50f) return Item.Rarity.Magic;
        return Item.Rarity.Rare;
    }
}