using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ModifierData
{
    public string id;
    public string name;              // "Sharp", "of Haste"
    public ModifierKind kind;
    public string group = "";        // один аффикс из группы на предмет
    public int tier = 1;
    public int levelRequired = 1;
    public float weight = 100;
    public ItemEquipType[] allowedSlots;
    public ModifierActionRange[] actions;

    public static Dictionary<string, ModifierData> datas;

    public static void Init(TextAsset[] files)
    {
        datas = new Dictionary<string, ModifierData>();
        foreach (TextAsset file in files)
        {
            ModifierData data = JsonUtility.FromJson<ModifierData>(file.text);
            datas.Add(data.id, data);
        }
    }
}