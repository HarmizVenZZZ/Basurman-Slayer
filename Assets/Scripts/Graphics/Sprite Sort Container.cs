using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class SpriteSortContainer : MonoBehaviour
{
    public static List<SpriteSortContainer> containers = new List<SpriteSortContainer>();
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
    public float offsetZ = 0; 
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
        containers.Sort((a, b) => b.SortPosition.CompareTo(a.SortPosition));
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
