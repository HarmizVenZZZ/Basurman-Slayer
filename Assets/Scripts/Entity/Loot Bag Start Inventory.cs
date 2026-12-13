using UnityEngine;

public class LootBagStartInventory : MonoBehaviour
{
    public string[] itemsId;
    public LootBag target;
    private void Start()
    {
        foreach (string id in itemsId)
        {
            target.inventory.AddItem(Item.Create(id));
        }
        Destroy(this);
    }
}
