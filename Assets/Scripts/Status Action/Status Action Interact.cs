using UnityEngine;

public class StatusActionInteract : StatusAction
{
    // static
    static StatusActionInteract[] constructors = new StatusActionInteract[]
        {
            new StatusActions.RestoreHealth(),
            new StatusActions.RestoreMana(),
        };
    //
    public virtual void Interact() { }
    //
    public static StatusActionInteract[] GetActionsFromContainer(StatusActionContainer[] containers)
    {
        // Test for error
        if (containers == null || containers.Length == 0)
        {
            Debug.Log("No actions on interact !!!");
            return new StatusActionInteract[0];
        }
        //
        StatusActionInteract[] actions = new StatusActionInteract[containers.Length];
        for (int i = 0; i < actions.Length; i++)
        {
            StatusActionInteract action = null;
            StatusActionContainer container = containers[i];
            foreach (StatusActionInteract constructor in constructors)
            {
                action = constructor.TryToConstruct(container) as StatusActionInteract;
                if (action != null)
                {
                    break;
                }
            }
            if (action == null) Debug.Log("< StatusActionContainer >: Fail! Name: "+container.name);
            actions[i] = action;
        }
        return actions;
    }
}
