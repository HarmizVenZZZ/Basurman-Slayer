using System.Collections.Generic;
using UnityEngine;

public class StatusEffectData
{
    public int id;
    public StatusEffectID effectID => (StatusEffectID)id;
    // Information Tooltip
    public string name;
    public string description;
    public string icon;
    public Sprite GetIcon()
        => RM.sprites[icon];
    public float timerMax;
    // Sounds
    public string soundAdd;
    public string soundRemove;
    // Actions
    public StatusActionContainer[] actionsAddJson;
    // TODO: actions during buff(dots-hots)
    // Data Base
    public static List<StatusEffectData> datas;
    public static void Init(TextAsset[] texts)
    {
        datas = new List<StatusEffectData>();
        datas.Add(null);
        int id = 1;
        foreach (TextAsset text in texts)
        {
            StatusEffectData data = LoadFromJson(text.text);
            data.id = id;
            id++;
            datas.Add(data);
        }
    }
    public static StatusEffectData LoadFromJson(string text)
    {
        StatusEffectData data = JsonUtility.FromJson<StatusEffectData>(text);
        return data;
    }
}
