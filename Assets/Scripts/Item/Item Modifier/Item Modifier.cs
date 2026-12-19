using UnityEngine;

[System.Serializable]
public class ItemModifier
{
    public string id;                        // ссылка на ModifierData
    public StatusActionContainer[] actions;  // уже с конкретными числами

    public ModifierData data => ModifierData.datas[id];

    public static ItemModifier Roll(ModifierData d)
    {
        ItemModifier m = new ItemModifier
        {
            id = d.id,
            actions = new StatusActionContainer[d.actions.Length]
        };
        for (int i = 0; i < d.actions.Length; i++)
        {
            ModifierActionRange r = d.actions[i];
            float[] args = new float[r.min.Length];
            for (int a = 0; a < args.Length; a++)
                args[a] = Mathf.Round(Random.Range(r.min[a], r.max[a]));

            m.actions[i] = new StatusActionContainer
            {
                name = r.name,
                arguments = args,
                texts = r.texts
            };
        }
        return m;
    }
}