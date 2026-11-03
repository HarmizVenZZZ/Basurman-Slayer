using UnityEngine;

/*
    ѕри использовании предметов они должны что-то делать.
    Ёто действие может быть двух типов:
    - одноразовое (usable / consumable item-s);
    - отмен€емое (equip item-s);
    
 */
public class ItemAction
{
    public ItemAction TryToConstruct(ItemActionContainer container)
    {
        if (
            string.Equals(container.name, GetNameForContainer())
            )
        {
            ItemAction action = Construct();
            action.ConfigureByContainer(container);
            return action;
        }
        return null;
    }
    // Must be in every action !!!
    public virtual ItemAction Construct() => null;
    public virtual string GetDescription() => "";
    public virtual string GetNameForContainer() => string.Empty;
    public virtual void ConfigureByContainer(ItemActionContainer container) { }
}
