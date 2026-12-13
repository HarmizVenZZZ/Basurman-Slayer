using System.Collections.Generic;
using UnityEngine;

public class StatusEffectData
{
    public string id;
    // Information Tooltip
    public string name;
    public string description;
    public string icon;
    public StatusEffectType effectType;
    public string prefix;   // used for remove
    public Sprite GetIcon()
        => RM.sprites[icon];
    public float duration;
    // Sounds
    public string soundAdd;
    public string soundRemove;
    // Actions
    public StatusActionContainer[] actionsApplyJson;
    public StatusActionContainer[] actionsTimedJson;
    public StatusActionContainer[] actionsInteractJson;
    public StatusActionApply[] actionsApply;
    public StatusActionTimed[] actionsTimed;
    public StatusActionInteract[] actionsInteract;
    // TODO: actions during buff(dots-hots)
    // Data Base
    public static Dictionary<string, StatusEffectData> datas;
    public static void Init(TextAsset[] texts)
    {
        datas = new Dictionary<string, StatusEffectData>();
        foreach (TextAsset text in texts)
        {
            StatusEffectData data = LoadFromJson(text.text);
            datas.Add(data.id, data);
        }
    }
    public static StatusEffectData LoadFromJson(string text)
    {
        StatusEffectData data = JsonUtility.FromJson<StatusEffectData>(text);
        data.actionsApply = StatusActionApply.GetActionsFromContainer(data.actionsApplyJson);
        data.actionsTimed = StatusActionTimed.GetActionsFromContainer(data.actionsTimedJson);
        data.actionsInteract = StatusActionInteract.GetActionsFromContainer(data.actionsInteractJson);
        return data;
    }
}
