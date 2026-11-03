using UnityEngine;

public class ItemDataConsumable : ItemDataUsable
{
    public static new ItemDataConsumable LoadFromJson(string text)
    {
        ItemDataConsumable data = JsonUtility.FromJson<ItemDataConsumable>(text);
        data.actionsInteract = ItemActionInteract.GetActionsFromContainer(data.actionsJson);
        return data;
    }
}
