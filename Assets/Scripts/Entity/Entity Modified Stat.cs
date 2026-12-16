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
    public float Result => amount * Mathf.Max(modifier, 0);
    public EntityModifiedStat(float startValue)
    {
        amount = startValue;
    }
}