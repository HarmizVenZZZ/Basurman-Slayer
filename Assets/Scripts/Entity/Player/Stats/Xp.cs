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
        max = DataLoader.inst.xpMax[level - 1];
    }
}