using UnityEngine;
using UnityEngine.Events;

public class EntityModifiedStat
{
    public UnityEvent onChange = new UnityEvent();
    float _amount = 0;
    float _modifier = 1;
    public float amount
    { 
        get => _amount;
        set
        {
            if (value == amount) return;
            _amount = value;
            onChange.Invoke();
        }
    }
    float _flat = 0;
    public float flat
    {
        get => _flat;
        set
        {
            if (value == _flat) return;
            _flat = value;
            onChange.Invoke();
        }
    }
    public float modifier
    {
        get => _modifier;
        set
        {
            if (value == modifier) return;
            _modifier = value;
            onChange.Invoke();
        }
    }
    public float Result => Mathf.Max(0f, (amount + flat) * Mathf.Max(modifier, 0f));
    public EntityModifiedStat(float startValue)
    {
        amount = startValue;
    }
}