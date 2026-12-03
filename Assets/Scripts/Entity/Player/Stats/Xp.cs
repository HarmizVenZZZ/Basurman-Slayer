using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class PlayerXp
{
    public const int LEVEL_MAX = 20;
    public bool levelIsMax => level == LEVEL_MAX;
    public readonly UnityEvent onLevelChanged = new UnityEvent();
    public readonly UnityEvent onCurrentChanged = new UnityEvent();
    public readonly UnityEvent onMaxChanged = new UnityEvent();
    // Level
    int _level = 1;
    public int level
    {
        get => _level;
        set
        {
            if (value != level)
            {
                _level = value;
                onLevelChanged.Invoke();
            }
        }
    }
    // XP
    int _current = 3;
    int _max = 10;
    public int current
    {
        get => _current;
        set
        {
            value = Mathf.Min(value, max);
            if (value != current)
            {
                _current = value;
                onCurrentChanged.Invoke();
            }
        }
    }
    public int max
    {
        get => _max;
        set
        {
            if (value != max)
            {
                _max = value;
                onMaxChanged.Invoke();
            }
        }
    }
    public void AddXp(int add)
    {
        if (!levelIsMax)
        {
            _current += add;
            // Level Up
            while (current >= max
                && !levelIsMax)
            {
                current -= max;
                level++;
                if (levelIsMax)
                {
                    current = max;
                }
                else
                {
                    UpdateMax();
                }
                UI.LevelUpNotification.inst.StartAnimation();
            }
            onCurrentChanged.Invoke();
        }
        else current = max;
    }
    public void UpdateMax()
    {
        // add stats
        for (int i = 0; i < 6; i++)
        {
            PlayerStat stat = i switch
            {
                0 => PlayerStats.Instance.statAttack,
                1 => PlayerStats.Instance.statDefense,
                2 => PlayerStats.Instance.statDexterity,
                3 => PlayerStats.Instance.statSpeed,
                4 => PlayerStats.Instance.statWisdom,
                5 => PlayerStats.Instance.statVitality,
                _ => null
            };
            stat.current += 1;
        }
        // Health + Mana
        PlayerStats.Instance.healthMax += 1;
        PlayerStats.Instance.manaMax += 1;
        max = DataLoader.inst.xpMax[level - 1];
    }
}