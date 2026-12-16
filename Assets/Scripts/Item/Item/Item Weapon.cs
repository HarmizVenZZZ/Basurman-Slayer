using UnityEngine;

public class ItemWeapon : ItemEquip
{
    public ItemDataWeapon dataWeapon => data as ItemDataWeapon;
    /*
        Этот класс является отдельным, поскольку запланированы баффы для оружия,
    которые в будущем будут реализованы:
        - заточка
        - зачарование
        - сокеты для камней(часть ItemEquip)
    Также, для некоторых предметов можно будет придумать разные проки с кулдаунами.
     */
}
