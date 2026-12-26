using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static Item;

public static class ItemTooltip
{
    public static readonly Color ColorNormal = new Color(0.86f, 0.86f, 0.82f);
    public static readonly Color ColorMagic = new Color(0.38f, 0.58f, 1f);
    public static readonly Color ColorRare = new Color(1f, 0.84f, 0.28f);
    public static readonly Color ColorUnique = new Color(0.86f, 0.56f, 0.22f);
    public static readonly Color ColorModLine = new Color(0.62f, 0.74f, 1f);

    static readonly string[] rareA = { "Doom", "Grim", "Viper", "Blood", "Storm", "Iron", "Ash" };
    static readonly string[] rareB = { "Bane", "Song", "Mark", "Bite", "Ward", "Edge", "Veil" };

    public static Color GetRarityColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Magic: return ColorMagic;
            case Rarity.Rare: return ColorRare;
            case Rarity.Unique: return ColorUnique;
            default: return ColorNormal;
        }
    }
    public static Rarity GetEffectiveRarity(Item item)
        => HasModifiers(item) ? item.rarity : Rarity.Normal;

    public static bool HasModifiers(Item item)
        => item != null && item.modifiers != null && item.modifiers.Count > 0;

    static ModifierData SafeData(ItemModifier m)
    {
        if (m == null || string.IsNullOrEmpty(m.id)) return null;
        if (ModifierData.datas == null) return null;
        ModifierData d;
        return ModifierData.datas.TryGetValue(m.id, out d) ? d : null;
    }

    public static string GetDisplayName(Item item)
    {
        if (item == null || item.data == null) return "";
        return BuildName(item.data, item);
    }

    static string BuildName(ItemData data, Item item)
    {
        string baseName = data.name;
        if (!HasModifiers(item)) return baseName;

        if (item.rarity == Rarity.Rare || item.rarity == Rarity.Unique)
        {
            int seed = Mathf.Abs(item.nameSeed);
            return rareA[seed % rareA.Length] + rareB[(seed / rareA.Length) % rareB.Length] + " " + baseName;
        }

        string prefix = null, suffix = null;
        foreach (ItemModifier m in item.modifiers)
        {
            ModifierData d = SafeData(m);
            if (d == null) continue;
            if (d.kind == ModifierKind.Prefix && prefix == null) prefix = d.name;
            else if (d.kind == ModifierKind.Suffix && suffix == null) suffix = d.name;
        }
        string result = baseName;
        if (!string.IsNullOrEmpty(prefix)) result = prefix + " " + result;
        if (!string.IsNullOrEmpty(suffix)) result = result + " " + suffix;
        return result;
    }

    public static string GetModifiersText(Item item)
    {
        if (!HasModifiers(item)) return "";
        StringBuilder sb = new StringBuilder();
        foreach (ItemModifier m in item.modifiers)
        {
            if (m == null || m.actions == null) continue;
            StatusActionApply[] built = StatusActionApply.GetActionsFromContainer(m.actions);
            foreach (StatusActionApply a in built)
            {
                if (a == null) continue;
                string line = a.GetDescription();
                if (string.IsNullOrEmpty(line) || line.Trim().Length == 0) continue;
                sb.AppendLine(Utils.GetColoredString(line.Trim(), ColorModLine));
            }
        }
        return sb.ToString().TrimEnd('\n', '\r');
    }

    static string JoinDescriptions(StatusActionApply[] actions)
    {
        if (actions == null) return "";
        StringBuilder sb = new StringBuilder();
        foreach (StatusActionApply a in actions)
        {
            if (a == null) continue;
            string line = a.GetDescription();
            if (string.IsNullOrEmpty(line) || line.Trim().Length == 0) continue;
            sb.AppendLine(line.Trim());
        }
        return sb.ToString().TrimEnd('\n', '\r');
    }

    static string JoinInteract(StatusActionInteract[] actions)
    {
        if (actions == null) return "";
        StringBuilder sb = new StringBuilder();
        foreach (StatusActionInteract a in actions)
        {
            if (a == null) continue;
            string line = a.GetDescription();
            if (string.IsNullOrEmpty(line) || line.Trim().Length == 0) continue;
            sb.AppendLine(line.Trim());
        }
        return sb.ToString().TrimEnd('\n', '\r');
    }

    public static Dictionary<string, TooltipContent> BuildContent(ItemData data)
        => Build(data, null);

    public static Dictionary<string, TooltipContent> BuildContent(Item item)
        => Build(item != null ? item.data : null, item);

    static void Put(Dictionary<string, TooltipContent> d, string key, string body, string header = null)
    {
        if (string.IsNullOrEmpty(body)) return;
        d[key] = new TooltipContent { header = header, body = body };
    }

    static Dictionary<string, TooltipContent> Build(ItemData data, Item item)
    {
        var d = new Dictionary<string, TooltipContent>();
        if (data == null) return d;

        Put(d, "description", data.description);

        ItemDataEquip equip = data as ItemDataEquip;
        if (equip != null)
        {
            Put(d, "slot", equip.slotDescription);
            Put(d, "equip", JoinDescriptions(equip.actionsEquip), "On Equip");
        }
        ItemDataWeapon weapon = data as ItemDataWeapon;
        if (weapon != null)
        {
            int min, max;
            PreviewDamage(item, weapon.damageMin, weapon.damageMax, out min, out max);

            string line = "Damage: " + Utils.GetColoredString(min + " - " + max, Color.white);

            PlayerStats ps = PlayerStats.Instance;
            Item equipped = ps != null && ps.weapon.itemSlot != null ? ps.weapon.itemSlot.item : null;
            ItemDataWeapon eqData = equipped != null ? equipped.data as ItemDataWeapon : null;

            if (ps != null && equipped != item && eqData != null)
            {
                int curMin, curMax;
                ps.GetDamageRange(eqData.damageMin, eqData.damageMax, out curMin, out curMax);
                int dMin = min - curMin;
                int dMax = max - curMax;

                if (dMin != 0 || dMax != 0)
                {
                    string delta = dMin == dMax
                        ? (dMin > 0 ? "+" : "") + dMin
                        : (dMin > 0 ? "+" : "") + dMin + "/" + (dMax > 0 ? "+" : "") + dMax;
                    Color dc = (dMin + dMax) >= 0 ? new Color(0.45f, 0.85f, 0.45f) : new Color(0.9f, 0.4f, 0.4f);
                    line += "  " + Utils.GetColoredString("(" + delta + ")", dc);
                }
            }

            Put(d, "damage", line);
            Put(d, "rof", "Rate of fire: " + Utils.GetColoredString(
                weapon.rateOfFire.ToString(), Color.white));
            Put(d, "range", "Range: " + Utils.GetColoredString(
                weapon.range.ToString(), Color.white));
        }

        ItemDataSkill skill = data as ItemDataSkill;
        if (skill != null)
        {
            Put(d, "cooldown", "Cooldown: " + Utils.GetColoredString(
                skill.cooldown + " s", Color.white));
            Put(d, "mana", "Mana cost: " + Utils.GetColoredString(
                skill.manaCost.ToString(), Color.lightBlue));
        }

        ItemDataUsable usable = data as ItemDataUsable;
        if (usable != null)
            Put(d, "use", JoinInteract(usable.actionsInteract), "On Use");

        Put(d, "modifiers", GetModifiersText(item), "Properties");

        if (item != null && data.amountMax > 1)
            Put(d, "amount", item.amount + " / " + data.amountMax);

        Put(d, "cost",
            Utils.GetColoredString(data.costGoldBuy.ToString(), Color.yellow) + " buy  /  " +
            Utils.GetColoredString(data.costGoldSell.ToString(), Color.yellow) + " sell");

        return d;
    }
    static StatusActionApply[] BuildPreviewActions(Item item)
    {
        if (item == null) return null;
        List<StatusActionContainer> list = new List<StatusActionContainer>();

        ItemDataEquip equip = item.data as ItemDataEquip;
        if (equip != null && equip.actionsJson != null)
            list.AddRange(equip.actionsJson);

        if (item.modifiers != null)
            foreach (ItemModifier m in item.modifiers)
                if (m != null && m.actions != null)
                    list.AddRange(m.actions);

        if (list.Count == 0) return null;
        StatusActionApply[] actions = StatusActionApply.GetActionsFromContainer(list.ToArray());
        foreach (StatusActionApply a in actions)
            if (a != null) a.target = PlayerStats.Instance;
        return actions;
    }

    static void ApplyAll(StatusActionApply[] actions)
    {
        if (actions == null) return;
        foreach (StatusActionApply a in actions) if (a != null) a.Apply();
    }

    static void CancelAll(StatusActionApply[] actions)
    {
        if (actions == null) return;
        foreach (StatusActionApply a in actions) if (a != null) a.Cancel();
    }

    static void PreviewDamage(Item item, int baseMin, int baseMax, out int min, out int max)
    {
        min = baseMin;
        max = baseMax;

        PlayerStats ps = PlayerStats.Instance;
        if (ps == null || item == null) return;

        Item equipped = ps.weapon.itemSlot != null ? ps.weapon.itemSlot.item : null;

        // Предмет уже надет — все его бонусы и так в статах
        if (equipped == item)
        {
            ps.GetDamageRange(baseMin, baseMax, out min, out max);
            return;
        }

        // Свежие экземпляры экшенов: реальные состояния надетого предмета не трогаем
        StatusActionApply[] add = BuildPreviewActions(item);
        StatusActionApply[] remove = BuildPreviewActions(equipped);

        try
        {
            ApplyAll(add);        // плюс бонусы рассматриваемого предмета
            CancelAll(remove);    // минус бонусы текущего оружия
            ps.GetDamageRange(baseMin, baseMax, out min, out max);
        }
        finally
        {
            ApplyAll(remove);     // возврат как было
            CancelAll(add);
        }
    }
}