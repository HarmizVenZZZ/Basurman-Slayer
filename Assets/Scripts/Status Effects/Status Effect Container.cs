using NUnit.Framework.Internal;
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
        effect.OnAdd(this);
        effects.Add(effect);
        onUpdate.Invoke();
        return effect;
    }
    public StatusEffect Add(StatusEffectID effect)
    {
        return Add(StatusEffect.Create(effect));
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
    public void Remove(StatusEffectID effect)
    {
        for (int i = Count - 1; i >= 0; i--)
        {
            if (effects[i].data.effectID == effect)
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
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Add(StatusEffect.Create(StatusEffectID.AltarAttack));
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (effects.Count > 0)
            {
                Remove(0);
            }
        }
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
}
