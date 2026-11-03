using UnityEngine;

public class ItemActionInteract : ItemAction
{
    public virtual void Interact()
    {
    }
    //
    static ItemActionInteract[] constructors = new ItemActionInteract[]
        {
            new ItemActions.RestoreHealth(),
            new ItemActions.RestoreMana()
        };
    public static ItemActionInteract[] GetActionsFromContainer(ItemActionContainer[] containers)
    {
        if (containers != null && containers.Length > 0)
        {
            ItemActionInteract[] actions = new ItemActionInteract[containers.Length];
            for (int i = 0; i < actions.Length; i++)
            {
                ItemActionInteract action = null;
                ItemActionContainer container = containers[i];
                foreach (ItemActionInteract constructor in constructors)
                {
                    action = constructor.TryToConstruct(container) as ItemActionInteract;
                    if (action != null)
                    {
                        break;
                    }
                }
                if (action == null) Debug.Log("Failed Get Action! Name: " + container.name);
                actions[i] = action;
            }
            return actions;
        }
        Debug.Log("No actions on interact!!!");
        return new ItemActionInteract[0];
    }
}
