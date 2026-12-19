using System.Collections.Generic;
using UnityEngine;

public class ItemEquip : Item
{
    public ItemDataEquip dataEquip => data as ItemDataEquip;
    StatusActionApply[] actions;
    EntityStats appliedTo;
    public void PutOn(EntityStats owner)
    {
        if (actions == null)
        {
            BuildActions();
        }
        appliedTo = owner;
        foreach (StatusActionApply action in actions)
        {
            if (action == null) continue;
            action.target = owner;
            action.Apply();
        }
    }
    public void TakeOff()
    {
        if (actions == null) return;
        foreach (StatusActionApply action in actions)
        {
            if (action == null) continue;
            action.target = appliedTo;
            action.Cancel();
        }
    }
    void BuildActions()
    {
        List<StatusActionContainer> containers = new List<StatusActionContainer>();
        if (dataEquip.actionsJson != null)
            containers.AddRange(dataEquip.actionsJson);
        foreach (ItemModifier m in modifiers)
            if (m.actions != null)
                containers.AddRange(m.actions);

        actions = StatusActionApply.GetActionsFromContainer(containers.ToArray());
    }
}
