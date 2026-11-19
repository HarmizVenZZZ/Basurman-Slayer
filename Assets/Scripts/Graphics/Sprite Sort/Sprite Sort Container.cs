 using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SpriteSortContainer : MonoBehaviour
{
    public static List<SpriteSortContainer> containers = new List<SpriteSortContainer>();
    // --- Color ---
    public List<Color> colors = new List<Color>();
    public SpriteRenderer[] spritesColor = new SpriteRenderer[0];
    public void AddColor(Color color)
    {
        colors.Add(color);
        UpdateColor();
    }
    public void RemoveColor(Color color)
    {
        if (colors.Remove(color))
        {
            UpdateColor();
        }
    }
    public void UpdateColor()
    {
        Color color = Color.white;
        if (colors.Count > 0)
        {
            color = colors[0];
        }
        foreach (SpriteRenderer sprite in spritesColor)
        {
            sprite.color = color;
        }
    }
    // ---
    public SortingGroup sortingGroup;
    public enum Mode
    {
        sortingSprites,
        sortingGroup,
        Off
    }
    public Mode sortingMode;
    public SpriteRenderer[] sprites;
    public int[] orders;

    [Header("Sorting Settings")]
    public float offsetZ = 0; 
    public bool isWall = false;
    //
    public float SortPosition => transform.position.z + offsetZ;
    public void Start()
    {
        containers.Add(this);
        if (sortingMode == Mode.sortingSprites)
        {
            orders = new int[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                orders[i] = sprites[i].sortingOrder;
            }
        }
    }
    public void OnDestroy()
    {
        containers.Remove(this);
    }
    public int SortOrder(int startValue)
    {
        int nextValue = startValue;
        switch (sortingMode)
        {
            case Mode.sortingGroup:
                sortingGroup.sortingOrder = nextValue;
                nextValue += 1;
                break;
            case Mode.sortingSprites:
                int maxLocalOffset = 0;
                for (int i = 0; i < sprites.Length; i++)
                {
                    sprites[i].sortingOrder = startValue + orders[i];
                    maxLocalOffset = Mathf.Max(maxLocalOffset, orders[i]);
                }
                nextValue += maxLocalOffset + 1;
                break;
            case Mode.Off:
                break;
        }
        return nextValue;
    }
    public static void SortOrders()
    {
        containers.Sort((a, b) =>
        {
            // 1. Основная сортировка по Z (глубине)
            int zCompare = b.SortPosition.CompareTo(a.SortPosition);
            if (zCompare != 0)
            {
                return zCompare;
            }
            // 2. Если Z одинаковый и оба объекта - стены, сортируем по X (слева направо)
            // Правая стена (больше X) должна быть в списке позже, чтобы получить больший sortingOrder
            if (a.isWall && b.isWall)
            {
                int xCompare = a.transform.position.x.CompareTo(b.transform.position.x);
                if (xCompare != 0)
                {
                    return xCompare;
                }
            }
            return zCompare;
        });

        int max = 0;
        foreach (SpriteSortContainer container in containers)
        {
            if (container != null)
            {
                max = container.SortOrder(max);
            }
        }
    }
}
