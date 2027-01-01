using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
// collects all buffs for target
public class StatusEffectContainer
{
    #region Management
    public EntityStats host;
    public readonly UnityEvent onUpdate = new UnityEvent();
    public int Count => effects.Count;
    public StatusEffect Get(int n) => effects[n];
    List<StatusEffect> effects = new List<StatusEffect>();
    public StatusEffect Add(StatusEffect effect)
    {
        effect.host = this;
        effect.OnAdd(this);
        effects.Add(effect);
        onUpdate.Invoke();
        return effect;
    }
    public StatusEffect Add(string effect)
    {
        return Add(StatusEffect.Create(effect));
    }
    public StatusEffect AddOrRefresh(string id)
    {
        for (int i = 0; i < Count; i++)
        {
            StatusEffect e = Get(i);
            if (e.data.id == id)
            {
                e.AddStack(1);   // обновляет длительность, урон не множится
                return e;
            }
        }
        return Add(id);
    }
    public void Remove(StatusEffect effect)
    {
        if (effects.Remove(effect))
        {
            effect.OnRemove(this);
            onUpdate.Invoke();
        } 
    }
    public void Remove(int n)
    {
        effects[n].OnRemove(this);
        effects.RemoveAt(n);
        onUpdate.Invoke();
    }
    public void Remove(string id)
    {
        for (int i = Count - 1; i >= 0; i--)
        {
            if (effects[i].data.id == id)
            {
                Remove(i);
            }
        }
    }
    public void RemoveByPrefix(string prefix)
    { 
        for (int i = Count - 1; i >= 0; i--)
        {
            if (effects[i].data.prefix == prefix)
            {
                Remove(i);
            }
        }
    }
    #endregion
    public void ProcessEffects()
    {
        StatusEffect[] effs = effects.ToArray();
        foreach (StatusEffect effect in effs)
        {
            effect.Process(this);
        }
    }
    public List<StatusEffect> CollectAllByType(StatusEffectType type)
    {
        List<StatusEffect> list = new List<StatusEffect>();
        foreach (StatusEffect effect in effects)
        {
            if (effect.data.effectType == type)
            {
                list.Add(effect);
            }
        }
        return list;
    }
    public void NotifyHostDeath()
    {
        for (int i = Count - 1; i >= 0; i--)
        {
            StatusEffect e = Get(i);
            if (e != null) e.OnHostDeath();
        }
    }
}
