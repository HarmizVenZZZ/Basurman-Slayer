using System.Collections.Generic;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using static Item;

public class TooltipItem : TooltipBase
{
    [Header("Header")]
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textTier;
    public Image icon;
    public float headerHeight = 60f;

    [Header("Sections")]
    public TooltipSection[] sections;
    public float padding = 25f;

    protected Item currentItem;
    public Item CurrentItem => currentItem;

    public void SetItem(Item item)
    {
        currentItem = item;
        Apply(item != null ? item.data : null,
              ItemTooltip.BuildContent(item),
              ItemTooltip.GetEffectiveRarity(item));
    }

    public virtual void SetItemData(ItemData data)
    {
        currentItem = null;
        Apply(data, ItemTooltip.BuildContent(data), Rarity.Normal);
    }

    void Apply(ItemData data, Dictionary<string, TooltipContent> content, Rarity rarity)
    {
        if (data == null)
        {
            foreach (TooltipSection s in sections)
                if (s != null && s.root != null) s.root.SetActive(false);
            return;
        }

        Color rarityColor = ItemTooltip.GetRarityColor(rarity);
        bool emphasised = rarity == Rarity.Rare || rarity == Rarity.Unique;

        if (textName != null)
        {
            textName.text = currentItem != null
                ? ItemTooltip.GetDisplayName(currentItem)
                : data.name;
            textName.color = rarityColor;
        }

        if (textTier != null)
        {
            textTier.text = data.tier;
            textTier.color = rarityColor;
            textTier.fontStyle = emphasised ? FontStyles.Bold : FontStyles.Normal;
        }

        if (icon != null) icon.sprite = data.GetIcon();

        float y = headerHeight;

        foreach (TooltipSection s in sections)
        {
            if (s == null || s.root == null || s.body == null) continue;

            TooltipContent c;
            bool has = content.TryGetValue(s.key, out c) && !string.IsNullOrEmpty(c.body);
            s.root.SetActive(has);
            if (!has) continue;

            RectTransform rootRect = s.root.transform as RectTransform;
            RectTransform bodyRect = s.body.rectTransform;

            bool hasHeader = s.header != null && !string.IsNullOrEmpty(c.header);
            float inner = 0f;

            if (s.header != null)
            {
                s.header.gameObject.SetActive(hasHeader);
                if (hasHeader)
                {
                    s.header.text = c.header;
                    RectTransform hr = s.header.rectTransform;
                    hr.anchoredPosition = new Vector2(0f, -inner);
                    hr.sizeDelta = new Vector2(hr.sizeDelta.x, s.headerHeight);
                    inner += s.headerHeight;
                }
            }

            s.body.text = c.body;
            s.body.ForceMeshUpdate();
            float bodyH = s.body.preferredHeight;
            bodyRect.anchoredPosition = new Vector2(0f, -inner);
            bodyRect.sizeDelta = new Vector2(bodyRect.sizeDelta.x, bodyH);
            inner += bodyH;

            rootRect.anchoredPosition = new Vector2(0f, -y);
            rootRect.sizeDelta = new Vector2(rootRect.sizeDelta.x, inner);

            y += inner + s.spacing;
        }

        rectTransform.sizeDelta = Utils.ChangeY(rectTransform.sizeDelta, y + padding);
    }
}