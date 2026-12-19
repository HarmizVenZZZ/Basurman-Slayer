using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LootBag : MonoBehaviour
{
    public UnityEvent onDestroy = new UnityEvent();
    public Inventory inventory = new Inventory();
    public AudioSource dropSound;
    public void Start()
    {
    }
    private void Awake()
    {
        foreach (ItemSlot slot in inventory.slots)
        {
            slot.onChange.AddListener(OnSlotItemUpdate);
        }
    }
    private void OnDestroy()
    {
        onDestroy.Invoke();
        foreach (ItemSlot slot in inventory.slots)
        {
            slot.onChange.RemoveListener(OnSlotItemUpdate);
        }
    }
    void OnSlotItemUpdate()
    {
        foreach (ItemSlot slot in inventory.slots)
        {
            if (slot.item != null) return;
        }
        UI.LootController.RemoveBag(this);
        Destroy(gameObject);
    }
    static LootBag prefab;
    public static LootBag Create(Vector3 position)
    {
        if (!prefab) prefab = Resources.Load<LootBag>("Prefabs/Loot Bag");
        LootBag bag = Instantiate<LootBag>(prefab);
        RoomController.AttachToActiveRoom(bag.transform);
        bag.transform.position = position;
        return bag;
    }
    public static LootBag TryToCreateDrop(EnemyController enemy)
    {
        List<Item> items = new List<Item>();
        foreach (ItemDropChance chance in enemy.data.itemDropTable.items)
        {
            if (Random.value * 100f >= chance.dropChance) continue;
            ItemData data = ItemData.datas[chance.itemId];
            Item item = Item.Create(chance.itemId);
            if (data.IsEquipable())
            {
                AffixRoller.Roll(item, AffixRoller.RollRarity(), enemy.data.levelValue);

                Debug.Log($"Item: {item.data.name}; Rarity: {item.rarity}; Mod Count: {item.modifiers.Count};");
            }
            items.Add(item);
        }
        if (items.Count > 0)
        {
            LootBag bag = Create(enemy.GetPosition());
            foreach (Item item in items)
            {
                bag.inventory.AddItem(item);
            }
            return bag;
        }
        return null;
    }
}
