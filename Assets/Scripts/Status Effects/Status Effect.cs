using UnityEngine;
using UnityEngine.Events;
public class StatusEffect
{
    public StatusEffectContainer host;
    // Data
    public StatusEffectData data;
    public static StatusEffect Create(StatusEffectID id)
        => Create((int)id);
    public StatusActionTimed[] actionsTimed;
    public StatusActionApply[] actionsApply;
    //
    public void Process(StatusEffectContainer container)
    {
        //
        foreach (StatusActionTimed action in actionsTimed)
        {
            if (action.IsTimed())
            {
                action.DoTickAction();
            }
        }
        //
        if (durationCount)
        {
            duration -= Time.deltaTime;
            if (duration <= 0)
            {
                container.Remove(this);
                return;
            }
        }
    }
    // Duration
    public float duration;
    public bool durationCount = false;
    //
    public UnityEvent onStacksChange = new UnityEvent();
    int _stacks = 1;
    public int stacks
    {
        get => _stacks;
        set
        {
            if (stacks != value)
            {
                _stacks = value;
                onStacksChange.Invoke();
            }
        }
    }
    public void AddStack(int add)
    {
        stacks += add;
        if (data.timerMax > 0) duration = data.timerMax;
    }
    //
    public void OnAdd(StatusEffectContainer container)
    {
        host = container;
        Debug.Log("Status Effect Add: "+data.name);
        // 1. <Status Action>-s: Apply
        foreach (StatusActionApply action in actionsApply)
        {
            action.Apply();
        }
        // 2. <Status Actions>-s: Interact
        foreach (StatusActionInteract action in data.actionsInteract)
        {
            action.Interact();
        }
    }
    public void OnRemove(StatusEffectContainer container)
    {
        Debug.Log("Status Effect Remove: "+data.name);
        // 1. <Status Action>-s Apply
        foreach (StatusActionApply action in actionsApply)
        {
            action.Cancel();
        }
    }
    // Create
    public static StatusEffect Create(int id)
    {
        StatusEffect effect = new StatusEffect(id);
        if (effect.data.actionsTimedJson.Length > 0)
        {
            effect.actionsTimed = StatusActionTimed.GetActionsFromContainer(effect.data.actionsTimedJson);
            foreach (StatusActionTimed action in effect.actionsTimed)
            {
                action.host = effect;
            }
            effect.actionsApply = StatusActionApply.GetActionsFromContainer(effect.data.actionsApplyJson);
            foreach (StatusActionApply action in effect.actionsApply)
            {
                action.host = effect;
            }
        }
        if (effect.data.timerMax > 0)
        {
            effect.durationCount = true;
        }
        return effect;
    }
    StatusEffect(int id)
    {
        data = StatusEffectData.datas[id];
    }
}
