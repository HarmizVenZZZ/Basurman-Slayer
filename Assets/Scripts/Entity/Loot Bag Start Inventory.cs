using UnityEngine;

public class LootBagStartInventory : MonoBehaviour
{
    public ItemID[] items;
    public LootBag target;
    private void Start()
    {
        foreach (ItemID id in items)
        {
            target.inventory.AddItem(Item.Create(id));
        }
        Destroy(this);
    }
}
