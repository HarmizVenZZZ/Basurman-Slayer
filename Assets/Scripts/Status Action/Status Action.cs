using UnityEngine;
/*
    При использовании предметов они должны что-то делать.
    
    Это действие может быть двух типов:
    - одноразовое (usable / consumable item-s);
    - отменяемое (equip item-s);

    Тоже самое и для баффов-дебаффов. Поэтому это называется Status Action
    
 */
public class StatusAction
{
    public StatusEffect host;
    public StatusEffectContainer effContainer => host != null ? host.host : null;
    public EntityStats target;
    public EntityStats stats => host != null ? host.host.host : target;
    public IPhysUnit physUnit => stats != null ? stats.host : null;
    public StatusAction TryToConstruct(StatusActionContainer container)
    {
        if (container.name == GetNameForContainer())
        {
            StatusAction action = Construct(); 
            action.ConfigureByContainer(container);
            return action;
        }

        return null;
    }
    // Must be in EVERY (!!!) action
    public virtual StatusAction Construct() => null;
    public virtual string GetDescription() => "";
    public virtual string GetNameForContainer() => string.Empty;
    public virtual void ConfigureByContainer(StatusActionContainer container) { }
}
