using UnityEngine;
/*
 * Можно использовать для назначения баффа. К примеру, +стат. Также для эквипа.
 */

public class StatusActionApply : StatusAction
{
    // Interactions
    public virtual void Apply() { }
    public virtual void Cancel() { }
    // Constructors
    static StatusActionApply[] constructors = new StatusActionApply[]
        {
            // Stats
            new StatusActions.AddStatAttack(),
            new StatusActions.AddStatDefense(),
            new StatusActions.AddStatDexterity(),
            new StatusActions.AddStatSpeed(),
            new StatusActions.AddStatVitality(),
            new StatusActions.AddStatWisdom(),
            new StatusActions.AddStatHealthMax(),
            new StatusActions.AddStatManaMax(),
            //
            new StatusActions.DoColor(),
            new StatusActions.ChangeModifiedStat(),
            new StatusActions.AddAbsorbPoints(),
            new StatusActions.AddDamagePercent(),
            new StatusActions.AddDamageFlat(),
            new StatusActions.AddLifeSteal(),
            new StatusActions.AddManaCostReduction(),
            new StatusActions.AddCooldownReduction(),
            new StatusActions.AddWeaponProc(),
            new StatusActions.SummonLink()
        };
    // Construct
    public static StatusActionApply[] GetActionsFromContainer(StatusActionContainer[] containers)
    {
        // Test for Error
        if (containers == null || containers.Length == 0)
        {
            return new StatusActionApply[0];
        }
        //
        StatusActionApply[] actions = new StatusActionApply[containers.Length];
        for (int i = 0; i < actions.Length; i++)
        {
            StatusActionApply action = null;
            StatusActionContainer container = containers[i];
            foreach (StatusActionApply constructor in constructors)
            {
                action = constructor.TryToConstruct(container) as StatusActionApply;
                if (action != null)
                {
                    break;
                }
            }
            if (action == null) Debug.Log("< Status Action Apply >: Fail! Name: "+container.name);
            actions[i] = action;
        }
        return actions;
    }
    public virtual void OnHostDeath() { }
}
