    using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
// collects all buffs for target
public class StatusEffectContainer
{
    #region Management
    public EntityStats host;
    public readonly UnityEvent onUpdate = new UnityEvent();
    public int Count => effects.Count;
    public StatusEffect Get(int n) => effects[n];
    List<StatusEffect> effects = new List<StatusEffect>();
    public void Add(StatusEffect effect)
    {
        effects.Add(effect);
        effect.OnAdd(this);
        onUpdate.Invoke();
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
}
