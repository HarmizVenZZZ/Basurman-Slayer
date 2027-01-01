using UnityEngine;
using UnityEngine.Events;
public class StatusEffect
{
    public StatusEffectContainer host;
    // Data
    public StatusEffectData data;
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
        if (isDurationCounting)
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
    public bool isDurationCounting = false;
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
        if (data.duration > 0) duration = data.duration;
    }
    //
    public void OnAdd(StatusEffectContainer container)
    {
        host = container;
        // 1. <Status Action>-s: Apply
        foreach (StatusActionApply action in actionsApply)
        {
            action.Apply();
        }
        // 2. <Status Actions>-s: Interact
        foreach (StatusActionInteract action in data.actionsInteract)
        {
            if (action == null) continue;
            action.Interact();
        }
    }
    public void OnRemove(StatusEffectContainer container)
    {
        // 1. <Status Action>-s Apply
        foreach (StatusActionApply action in actionsApply)
        {
            action.Cancel();
        }
    }
    // Create
    static T[] Compact<T>(T[] src) where T : class
    {
        if (src == null) return new T[0];
        int n = 0;
        for (int i = 0; i < src.Length; i++) if (src[i] != null) n++;
        if (n == src.Length) return src;

        T[] dst = new T[n];
        int k = 0;
        for (int i = 0; i < src.Length; i++) if (src[i] != null) dst[k++] = src[i];
        return dst;
    }

    public static StatusEffect Create(string id)
    {
        StatusEffect effect = new StatusEffect(id);

        effect.actionsTimed = Compact(
            StatusActionTimed.GetActionsFromContainer(effect.data.actionsTimedJson));
        foreach (StatusActionTimed action in effect.actionsTimed)
            action.host = effect;

        effect.actionsApply = Compact(
            StatusActionApply.GetActionsFromContainer(effect.data.actionsApplyJson));
        foreach (StatusActionApply action in effect.actionsApply)
            action.host = effect;

        if (effect.data.duration > 0)
        {
            effect.isDurationCounting = true;
            effect.duration = effect.data.duration;
        }
        return effect;
    }
    StatusEffect(string id)
    {
        data = StatusEffectData.datas[id];
    }
    public void OnHostDeath()
    {
        if (actionsApply == null) return;
        foreach (StatusActionApply a in actionsApply)
            if (a != null) a.OnHostDeath();
    }
}
