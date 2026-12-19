using System;
using TMPro;
using UnityEngine;

[Serializable]
public class TooltipSection
{
    public string key;              // "damage", "slot", "modifiers", ...
    public GameObject root;         // блок целиком, скрывается если пусто
    public TextMeshProUGUI header;  // необязательный заголовок блока
    public TextMeshProUGUI body;
    public float headerHeight = 20f;
    public float spacing = 4f;
}

public class TooltipContent
{
    public string header;
    public string body;
}