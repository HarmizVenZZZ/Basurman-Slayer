using UnityEngine;
using UnityEngine.Events;

/*
 * Зачем нужен этот класс:
 * Хранит данные инвентаря игрока, экипировку и золото.
 * Оставлен как MonoBehaviour, так как в будущем здесь может быть логика 
 * обновления кулдаунов (Update) или сохранение/загрузка данных.
 */
public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory inst;
    private void Awake()
    {
        inst = this;
    }
    private void Start()
    {
        if (PlayerStats.Instance)
        {
            PlayerStats.Instance.weapon.AttachItemSlot(slotWeapon);
            PlayerStats.Instance.skill.AttachItemSlot(slotSkill);
        }
    }
    public Inventory inventory = new Inventory();
    public ItemSlot slotWeapon = new ItemSlot() { equip = true};
    public ItemSlot slotArmor = new ItemSlot() { equip = true };                                                                                                
    public ItemSlot slotSkill = new ItemSlot() { equip = true };
    public ItemSlot slotRing = new ItemSlot() { equip = true };
    // Gold
    public UnityEvent onGoldChange = new UnityEvent();
    public int gold
    {
        get => _gold;
        set
        {
            if (value != gold)
            {
                _gold = value;
                onGoldChange.Invoke();
            }
        }
    }
    int _gold;
}