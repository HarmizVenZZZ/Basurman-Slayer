using UnityEngine;

public class ItemEquip : Item
{
    public ItemDataEquip dataEquip => data as ItemDataEquip;
    StatusActionApply[] actions;
    EntityStats appliedTo;
    public void PutOn(EntityStats owner)
    {
        if (actions == null) actions = StatusActionApply.GetActionsFromContainer(dataEquip.actionsJson);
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
}
