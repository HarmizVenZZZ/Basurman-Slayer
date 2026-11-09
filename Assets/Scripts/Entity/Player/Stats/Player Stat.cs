using System;
using UnityEngine;
using UnityEngine.Events;
/*
    Базовый класс шаблонка для остальных статов.
 */
[Serializable]
public class PlayerStat
{
    public UnityEvent onChanged = new UnityEvent();
    float _current;
    public float current
    {
        get => _current;
        set
        {
            if (value != current)
            {
                _current = value;
                OnChange();
                onChanged.Invoke();
            }
        }
    }
    public virtual void OnChange()
    { 
    
    }
    public virtual string GetName() => "Test stat";
    public virtual string GetDescription() => "";
    public virtual string GetResult() => "";
    public virtual string GetEffectName() => "";
    public virtual Color GetColor() => Color.white;
    public PlayerStat()
    {
        OnChange();
    }

}
