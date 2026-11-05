using UnityEngine;

public class ItemDataEquip : ItemData
{
    public string slotDescription;
    public string[] onEquip = new string[] { "ERROR OF LOADING !!!"};
    public ItemEquipType equipType;
    public StatusActionApply[] actionsEquip;
    public static new ItemDataEquip LoadFromJson(string text)
    {
        ItemDataEquip data = JsonUtility.FromJson<ItemDataEquip>(text);
        data.actionsEquip = StatusActionApply.GetActionsFromContainer(data.actionsJson);
        return data;
    }
}
