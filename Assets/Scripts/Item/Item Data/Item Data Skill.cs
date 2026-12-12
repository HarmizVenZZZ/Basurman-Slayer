using UnityEngine;

public class ItemDataSkill : ItemDataEquip
{
    public float cooldown;  // in seconds;
    public int manaCost;
    public string soundInteract;
    public float soundInteractVolume = 0;
    public SkillAction skillActionJson;
    public SkillAction skillAction;
    public void Use()
    {
        skillAction.Action();
    }
    public static new ItemDataSkill LoadFromJson(string text)
    {
        ItemDataSkill data = JsonUtility.FromJson<ItemDataSkill>(text);
        data.actionsEquip = StatusActionApply.GetActionsFromContainer(data.actionsJson);
        data.skillAction = SkillAction.GetFromConstructor(data.skillActionJson);
        return data;
    }
}
