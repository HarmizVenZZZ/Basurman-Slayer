using UnityEngine;

// Used for < dot-s > / < hots > and timed actions.
//
public class StatusActionTimed : StatusAction
{
    public float timeTick;
    public float time;
    // static
    static StatusActionTimed[] constructors = new StatusActionTimed[]
        {
            new StatusActions.DoT()
        };
    //
    public virtual void DoTickAction()
    { 
    
    }
    public bool IsTimed()
    {
        time += Time.deltaTime;
        if (time >= timeTick)
        {
            time -= timeTick;
            DoTickAction();
            return true;
        }
        return false;
    }
    public virtual void Interact() { }
    //
    public static StatusActionTimed[] GetActionsFromContainer(StatusActionContainer[] containers)
    {
        // Test for error
        if (containers == null || containers.Length == 0)
        {
            return new StatusActionTimed[0];
        }
        //
        StatusActionTimed[] actions = new StatusActionTimed[containers.Length];
        for (int i = 0; i < actions.Length; i++)
        {
            StatusActionTimed action = null;
            StatusActionContainer container = containers[i];
            foreach (StatusActionTimed constructor in constructors)
            {
                action = constructor.TryToConstruct(container) as StatusActionTimed;
                if (action != null)
                {
                    break;
                }
            }
            if (action == null) Debug.Log("< StatusActionContainer >: Fail! Name: " + container.name);
            actions[i] = action;
        }
        return actions;
    }
}
