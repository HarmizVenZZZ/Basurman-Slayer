using UnityEngine;

public class ItemEquip : Item
{
    public ItemDataEquip dataEquip => data as ItemDataEquip;
    public void PutOn()
    {
        foreach (ItemActionEquip action in dataEquip.actionsEquip)
        {
            action.PutOn();
        }
    }
    public void TakeOff()
    {
        foreach (ItemActionEquip action in dataEquip.actionsEquip)
        {
            action.TakeOff();
        }
    }
}
