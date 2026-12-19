#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

public static class TooltipItemBuilder
{
    struct Def
    {
        public string key;
        public bool hasHeader;
        public float fontSize;
        public Color color;
        public float spacing;

        public Def(string key, bool hasHeader, float fontSize, Color color, float spacing)
        {
            this.key = key;
            this.hasHeader = hasHeader;
            this.fontSize = fontSize;
            this.color = color;
            this.spacing = spacing;
        }
    }

    static readonly Color Bone = new Color(0.86f, 0.86f, 0.82f);
    static readonly Color Steel = new Color(0.66f, 0.69f, 0.76f);
    static readonly Color Muted = new Color(0.60f, 0.62f, 0.68f);
    static readonly Color Gold = new Color(1f, 0.84f, 0.28f);
    static readonly Color Arcane = new Color(0.62f, 0.74f, 1f);

    static readonly Def[] defs =
    {
        new Def("slot",        false, 14, Steel,  8f),
        new Def("damage",      false, 16, Bone,   2f),
        new Def("rof",         false, 16, Bone,   2f),
        new Def("range",       false, 16, Bone,   8f),
        new Def("cooldown",    false, 16, Bone,   2f),
        new Def("mana",        false, 16, Bone,   8f),
        new Def("use",         true,  16, Bone,   8f),
        new Def("equip",       true,  16, Bone,   8f),
        new Def("modifiers",   true,  16, Arcane, 8f),
        new Def("amount",      false, 15, Steel,  6f),
        new Def("description", false, 14, Muted,  8f),
        new Def("cost",        false, 14, Gold,   0f),
    };

    const float PadX = 12f;
    const float HeaderH = 20f;
    const float LineH = 22f;

    [MenuItem("CONTEXT/TooltipItem/Build Item Layout")]
    static void Build(MenuCommand command)
    {
        TooltipItem tooltip = (TooltipItem)command.context;
        Transform root = tooltip.transform;

        Undo.RegisterCompleteObjectUndo(tooltip, "Build Tooltip Layout");

        Transform old = root.Find("Sections");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        GameObject container = new GameObject("Sections", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(container, "Build Tooltip Layout");
        container.transform.SetParent(root, false);
        RectTransform cr = container.transform as RectTransform;
        cr.anchorMin = new Vector2(0f, 1f);
        cr.anchorMax = new Vector2(1f, 1f);
        cr.pivot = new Vector2(0.5f, 1f);
        cr.offsetMin = new Vector2(0f, -400f);
        cr.offsetMax = new Vector2(0f, -tooltip.headerHeight);

        TooltipSection[] sections = new TooltipSection[defs.Length];
        float y = 0f;

        for (int i = 0; i < defs.Length; i++)
        {
            Def d = defs[i];
            string title = char.ToUpper(d.key[0]) + d.key.Substring(1);

            GameObject go = new GameObject("Sec" + title, typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go, "Build Tooltip Layout");
            go.transform.SetParent(container.transform, false);
            RectTransform gr = go.transform as RectTransform;

            TextMeshProUGUI header = null;
            TextMeshProUGUI body;
            float inner = 0f;

            if (d.hasHeader)
            {
                header = MakeText(go.transform, "Header", 13, Steel, 0f, HeaderH);
                header.fontStyle = FontStyles.UpperCase;
                header.characterSpacing = 1.5f;
                inner += HeaderH;
            }

            body = MakeText(go.transform, "Body", d.fontSize, d.color, inner, LineH);
            inner += LineH;

            Stretch(gr, 0f, 0f, y, inner);

            sections[i] = new TooltipSection
            {
                key = d.key,
                root = go,
                header = header,
                body = body,
                headerHeight = HeaderH,
                spacing = d.spacing
            };

            y += inner + d.spacing;
        }

        tooltip.sections = sections;
        cr.offsetMin = new Vector2(0f, -y);

        EditorUtility.SetDirty(tooltip);
        Debug.Log($"Tooltip layout built: {sections.Length} sections. " +
                  "Назначь textName, textTier, icon из существующего заголовка.");
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, float size, Color color, float y, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(go, "Build Tooltip Layout");
        go.transform.SetParent(parent, false);

        RectTransform r = go.transform as RectTransform;
        Stretch(r, 0f, 0f, y, h);

        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.margin = Vector4.zero;
        t.text = "";
        return t;
    }

    static void Stretch(RectTransform r, float left, float right, float y, float height)
    {
        r.anchorMin = new Vector2(0f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.offsetMin = new Vector2(left, -y - height);
        r.offsetMax = new Vector2(-right, -y);
    }
}
#endif