using UnityEngine;

public static class CombatResolver
{
    public static float Hit(EntityStats source, EntityStats target, float rawDamage, bool ignoreDefense = false)
    {
        if (target == null || !target.IsAlive()) return 0f;

        PlayerStats ps = source as PlayerStats;

        // 1. Дебаффы накладываются ДО расчёта урона.
        //    effects.Add → OnAdd → Apply() синхронно, поэтому срез брони
        //    действует уже на этот самый удар.
        if (ps != null)
        {
            for (int i = 0; i < ps.weaponProcs.Count; i++)
            {
                WeaponProc p = ps.weaponProcs[i];
                if (p == null || string.IsNullOrEmpty(p.effectId)) continue;
                if (Random.value * 100f >= p.chance) continue;
                target.effects.AddOrRefresh(p.effectId);
            }
        }

        // 2. Урон по уже изменённой броне
        float dealt = target.DealDamage(rawDamage, ignoreDefense);

        // 3. Вампиризм от фактического урона по здоровью
        if (ps != null && ps.lifeSteal > 0f && dealt > 0f)
            ps.health += dealt * ps.lifeSteal / 100f;

        return dealt;
    }
}