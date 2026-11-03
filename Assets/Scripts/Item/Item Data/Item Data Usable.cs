using UnityEngine;

public class ItemDataUsable : ItemData
{
    public string[] onUsage = new string[] { "ERROR OF LOADING" };
    public string soundInteract;
    public float soundInteractVolume = 0;
    public ItemActionInteract[] actionsInteract;
    public static new ItemDataUsable LoadFromJson(string text)
    {
        ItemDataUsable data = JsonUtility.FromJson<ItemDataUsable>(text);
        data.actionsInteract = ItemActionInteract.GetActionsFromContainer(data.actionsJson);
        return data;
    }
}
