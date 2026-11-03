using UnityEngine;

public class ItemConsumable : Item
{
    public ItemDataConsumable dataConsumable => data as ItemDataConsumable;
    public void Interact()
    {
        foreach (ItemActionInteract action in dataConsumable.actionsInteract)
        {
            action.Interact();
        }
        amount--;
    }
}
