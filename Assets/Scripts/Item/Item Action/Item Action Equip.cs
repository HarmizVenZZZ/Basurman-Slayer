using UnityEngine;

public class ItemActionEquip : ItemAction
{
    // Interactions
    public virtual void PutOn() { }
    public virtual void TakeOff() { }
    // Construction
    // Equip Actions
    static ItemActionEquip[] constructors = new ItemActionEquip[]
        {
            new ItemActions.AddStatAttack(),
            new ItemActions.AddStatDefense(),
            new ItemActions.AddStatDexterity(),
            new ItemActions.AddStatSpeed(),
            new ItemActions.AddStatVitality(),
            new ItemActions.AddStatWisdom(),
            new ItemActions.AddStatHealthMax(),
            new ItemActions.AddStatManaMax()
        };
    public static ItemActionEquip[] GetActionsFromContainer(ItemActionContainer[] containers)
    {
        ItemActionEquip[] actions = new ItemActionEquip[containers.Length];
        for (int i = 0; i < actions.Length; i++)
        {
            ItemActionEquip action = null;
            ItemActionContainer container = containers[i];
            foreach (ItemActionEquip constructor in constructors)
            {
                action = constructor.TryToConstruct(container) as ItemActionEquip;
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
}
