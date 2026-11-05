using UnityEngine;

public class ItemEquip : Item
{
    public ItemDataEquip dataEquip => data as ItemDataEquip;
    public void PutOn()
    {
        foreach (StatusActionApply action in dataEquip.actionsEquip)
        {
            action.Apply();
        }
    }
    public void TakeOff()
    {
        foreach (StatusActionApply action in dataEquip.actionsEquip)
        {
            action.Cancel();
        }
    }
}
