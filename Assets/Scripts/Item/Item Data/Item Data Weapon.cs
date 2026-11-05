using UnityEngine;

public class ItemDataWeapon : ItemDataEquip
{
    public int damageMin;
    public int damageMax;
    public float rateOfFire;
    public float range;
    public static new ItemDataWeapon LoadFromJson(string text)
    {
        ItemDataWeapon data = JsonUtility.FromJson<ItemDataWeapon>(text);
        data.actionsEquip = StatusActionApply.GetActionsFromContainer(data.actionsJson);
        return data;
    }
}
